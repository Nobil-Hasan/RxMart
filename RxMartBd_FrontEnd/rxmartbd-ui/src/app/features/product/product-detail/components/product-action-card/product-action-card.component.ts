import { Component, Input, Output, EventEmitter, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProductDetail } from '../../../../../shared/models/product.model';

@Component({
  selector: 'app-product-action-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './product-action-card.component.html',
  styleUrls: ['./product-action-card.component.scss']
})
export class ProductActionCardComponent {
  @Input({ required: true }) product!: ProductDetail;
  @Output() onAddToCart = new EventEmitter<number>();

  quantity = signal<number>(1);

  increaseQty() {
    if (this.quantity() < this.product.stockQuantity) {
      this.quantity.update(q => q + 1);
    }
  }

  decreaseQty() {
    if (this.quantity() > 1) {
      this.quantity.update(q => q - 1);
    }
  }

  submitCart() {
    this.onAddToCart.emit(this.quantity());
  }
}