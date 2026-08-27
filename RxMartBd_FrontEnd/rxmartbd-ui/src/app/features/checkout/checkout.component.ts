import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

// Import your child components
import { ShippingDetailsComponent } from './components/shipping-details/shipping-details.component';
import { PaymentMethodComponent } from './components/payment-method/payment-method.component';
import { OrderSummaryComponent } from './components/order-summary/order-summary.component';

@Component({
  selector: 'app-checkout',
  standalone: true,
  // Add them to the imports array so the HTML template can use their tags
  imports: [
    CommonModule,
    ShippingDetailsComponent,
    PaymentMethodComponent,
    OrderSummaryComponent
  ],
  templateUrl: './checkout.component.html',
  styleUrls: ['./checkout.component.scss']
})
export class CheckoutComponent {
  // Master state for the checkout process will be wired up here next!
}