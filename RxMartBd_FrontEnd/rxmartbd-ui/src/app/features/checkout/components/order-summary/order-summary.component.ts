import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
// IMPORTANT: Adjust this import path if your CartService is in a different folder!
import { CartService } from '../../../../core/services/cart.service';

@Component({
  selector: 'app-order-summary',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-summary.component.html',
  styleUrls: ['./order-summary.component.scss']
})
export class OrderSummaryComponent {
  // Inject your awesome signals-based CartService
  cartService = inject(CartService);

  shippingFee = 60; // Default flat rate for testing

  // Calculate total dynamically by reading the cartTotal signal from the service
  get totalAmount(): number {
    return this.cartService.cartTotal() + this.shippingFee;
  }

  onPlaceOrder() {
    console.log('Place Order button clicked!');
    // We will emit this event to the parent wrapper component later!
  }
}