import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
// --- NEW: Import RouterModule so routerLink works in the HTML ---
import { RouterModule } from '@angular/router'; 
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'app-cart-drawer',
  standalone: true,
  // --- NEW: Added RouterModule to the imports array ---
  imports: [CommonModule, RouterModule], 
  templateUrl: './cart-drawer.component.html',
  styleUrls: ['./cart-drawer.component.scss']
})
export class CartDrawerComponent {
  public cartService = inject(CartService);

  closeDrawer() {
    this.cartService.isCartOpen.set(false);
  }

  removeItem(cartItemId: number) {
    this.cartService.removeFromCart(cartItemId);
  }

  // --- ADDED: Increment Logic ---
  increaseQuantity(item: any) {
    this.cartService.updateQuantity(item.id, item.quantity + 1);
  }

  // --- ADDED: Decrement Logic ---
  decreaseQuantity(item: any) {
    if (item.quantity > 1) {
      this.cartService.updateQuantity(item.id, item.quantity - 1);
    } else {
      // If it drops below 1, remove the item entirely
      this.removeItem(item.id);
    }
  }
}