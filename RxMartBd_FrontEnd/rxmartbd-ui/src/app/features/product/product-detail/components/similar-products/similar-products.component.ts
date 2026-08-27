import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ProductService } from '../../../../../core/services/product.service';
import { CartService } from '../../../../../core/services/cart.service'; // <-- NEW: Imported CartService
import { Product } from '../../../../../shared/models/product.model';

@Component({
  selector: 'app-similar-products',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './similar-products.component.html',
  styleUrls: ['./similar-products.component.scss']
})
export class SimilarProductsComponent implements OnInit {
  // Inputs passed down from the parent ProductDetailComponent
  @Input({ required: true }) productId!: number;
  @Input({ required: true }) categoryId!: number;

  private productService = inject(ProductService);
  private cartService = inject(CartService); // <-- NEW: Injected CartService

  // Using signals to manage state efficiently
  similarProducts = signal<Product[]>([]);
  isLoading = signal<boolean>(true);

  ngOnInit(): void {
    this.loadSimilarProducts();
  }

  loadSimilarProducts(): void {
    this.productService.getSimilarProducts(this.productId, this.categoryId).subscribe({
      next: (products) => {
        this.similarProducts.set(products);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Failed to load similar products', err);
        this.isLoading.set(false);
      }
    });
  }

  // --- NEW: Handle the + Add button click ---
  addToCart(product: Product): void {
    // Adds 1 unit of the product to the cart and opens the cart sidebar
    this.cartService.addToCart(product.id, 1);
    this.cartService.isCartOpen.set(true); 
  }
}