import { Component, Input, Output, EventEmitter, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';
import { Product } from '../../../shared/models/product.model';

@Component({
  selector: 'app-brand-grid',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './brand-grid.component.html',
  styleUrls: ['./brand-grid.component.scss']
})
export class BrandGridComponent {
  @Input() products: Product[] = [];
  @Input() currentSort: string = 'default';
  
  @Output() onSortChanged = new EventEmitter<Event>();
  @Output() onMobileFilterOpened = new EventEmitter<void>();

  private router = inject(Router);
  public cartService = inject(CartService);
  public authService = inject(AuthService);

  handleImageError(event: any) {
    event.target.src = 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?q=80&w=400&auto=format&fit=crop'; 
  }

  addToCart(productId: number, event: Event) {
    event.stopPropagation();
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }
    this.cartService.addToCart(productId, 1); 
    this.cartService.isCartOpen.set(true); 
  }
}