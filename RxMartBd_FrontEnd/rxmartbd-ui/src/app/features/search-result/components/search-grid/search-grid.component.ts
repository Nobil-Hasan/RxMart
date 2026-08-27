import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router'; // NEW: Imported to enable click-throughs to the PDP
import { Product } from '../../../../shared/models/product.model';

@Component({
  selector: 'app-search-grid',
  standalone: true,
  imports: [CommonModule, RouterModule], // NEW: Added RouterModule here
  templateUrl: './search-grid.component.html',
  styleUrls: ['./search-grid.component.scss']
})
export class SearchGridComponent {
  // Receives the sliced/filtered array of products from the parent container
  @Input() products: Product[] = [];

  addToCart(product: Product) {
    // We will wire this up to your CartService later!
    console.log('Added to cart:', product.name);
  }
}