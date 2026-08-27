import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router'; 
import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service'; 
import { ProductDetail } from '../../../shared/models/product.model';

import { ProductGalleryComponent } from './components/product-gallery/product-gallery.component';
import { ProductInfoComponent } from './components/product-info/product-info.component';
import { ProductActionCardComponent } from './components/product-action-card/product-action-card.component';
import { ProductSpecificationsComponent } from './components/product-specifications/product-specifications.component'; 
import { ProductReviewsComponent } from './components/product-reviews/product-reviews.component';
import { ProductFaqComponent } from './components/product-faq/product-faq.component'; 
import { SimilarProductsComponent } from './components/similar-products/similar-products.component';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [
    CommonModule, 
    RouterModule, 
    ProductGalleryComponent, 
    ProductInfoComponent, 
    ProductActionCardComponent,
    ProductSpecificationsComponent,
    ProductReviewsComponent,
    ProductFaqComponent,
    SimilarProductsComponent
  ],
  templateUrl: './product-detail.component.html',
  styleUrls: ['./product-detail.component.scss']
})
export class ProductDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router); 
  private productService = inject(ProductService);
  private cartService = inject(CartService);
  private authService = inject(AuthService); 

  product = signal<ProductDetail | null>(null);
  isLoading = signal<boolean>(true);

  // State for the Toast Notification
  toastMessage = signal<string | null>(null);
  toastType = signal<'success' | 'error'>('success');

  reviewsList = signal<any[]>([]);

  ngOnInit(): void {
    // FIXED: Subscribe to paramMap so it listens for URL changes dynamically!
    this.route.paramMap.subscribe(params => {
      const productId = Number(params.get('id'));
      if (productId) {
        this.loadProductData(productId);
      }
    });
  }

  // FIXED: Passed productId directly into the function
  loadProductData(productId: number) {
    this.isLoading.set(true); // Always trigger the loading spinner when switching products
    
    this.productService.getProductById(productId).subscribe({
      next: (data) => {
        this.product.set(data);
        this.isLoading.set(false);
        // Bonus: Scroll to top of the page when clicking a new similar product
        window.scrollTo({ top: 0, behavior: 'smooth' });
      },
      error: (err) => {
        console.error('Failed to load product', err);
        this.isLoading.set(false);
      }
    });

    this.loadReviews(productId);
  }

  loadReviews(productId: number) {
    this.productService.getReviewsByProductId(productId).subscribe({
      next: (reviews) => {
        this.reviewsList.set(reviews);
      },
      error: (err) => {
        console.error('Failed to load reviews', err);
      }
    });
  }

  addToCart(quantity: number) {
    const currentProduct = this.product();
    if (currentProduct) {
      this.cartService.addToCart(currentProduct.id, quantity);
      this.cartService.isCartOpen.set(true); 
    }
  }

  showToast(message: string, type: 'success' | 'error' = 'success') {
    this.toastMessage.set(message);
    this.toastType.set(type);
    
    setTimeout(() => {
      this.toastMessage.set(null);
    }, 3000);
  }

  handleReviewSubmission(reviewPayload: { text: string, rating: number, images?: File[] }) {
    if (!this.authService.isLoggedIn()) {
      this.showToast('You have to login to give a review', 'error');
      
      setTimeout(() => {
        this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
      }, 1500);
      
      return; 
    }

    const currentProduct = this.product();
    if (!currentProduct) return;

    this.productService.submitReview(currentProduct.id, reviewPayload).subscribe({
      next: (response) => {
        console.log('Backend response:', response);
        this.showToast('Thank you! Your review has been submitted.', 'success');
        
        // Reload data using the current product ID
        this.loadProductData(currentProduct.id);
      },
      error: (error) => {
        console.error('Submission failed', error);
        this.showToast('Something went wrong submitting your review.', 'error');
      }
    });
  }
}