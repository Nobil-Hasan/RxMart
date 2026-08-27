import { Component, OnInit, ViewChild, ElementRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router'; 
import { ProductService } from '../../core/services/product.service';
import { CartService } from '../../core/services/cart.service'; 
import { AuthService } from '../../core/services/auth.service'; 
import { Product } from '../../shared/models/product.model';

@Component({
  selector: 'app-product-grid',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './product-grid.component.html',
  styleUrls: ['./product-grid.component.scss']
})
export class ProductGridComponent implements OnInit {
  products: Product[] = [];

  // Grabs the horizontal track to enable JS-powered smooth scrolling
  @ViewChild('scrollContainer') scrollContainer!: ElementRef;

  public cartService = inject(CartService); 
  public authService = inject(AuthService); 
  private router = inject(Router); 

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    this.productService.getProducts().subscribe({
      next: (data) => {
        // Grab enough items to make the horizontal scroll worthwhile
        this.products = data.filter(p => p.isApproved).slice(0, 12);
      },
      error: (err) => console.error('Failed to load products', err)
    });
  }

  // Smooth scrolling logic for the arrow buttons
  scroll(direction: 'left' | 'right') {
    if (this.scrollContainer) {
      const container = this.scrollContainer.nativeElement;
      const scrollAmount = 400; // Scrolls about 2 cards at a time
      
      if (direction === 'left') {
        container.scrollBy({ left: -scrollAmount, behavior: 'smooth' });
      } else {
        container.scrollBy({ left: scrollAmount, behavior: 'smooth' });
      }
    }
  }

  handleImageError(event: any) {
    event.target.src = 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?q=80&w=400&auto=format&fit=crop'; 
  }

  addToCart(productId: number, event: Event) {
    event.stopPropagation(); 
    
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }
    
    // Add 1 item to cart
    this.cartService.addToCart(productId, 1); 
    
    /* 
       FIXED: Completely removed the hardcoded `isCartOpen.set(true)`! 
       Now the drawer will ONLY open when the CartService receives a successful 
       response from your .NET backend with the fully populated data.
    */
  }
}