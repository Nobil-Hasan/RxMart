import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-product-specifications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './product-specifications.component.html',
  styleUrls: ['./product-specifications.component.scss']
})
export class ProductSpecificationsComponent {
  // Receives the dictionary exactly as before
  @Input() specifications: { [key: string]: string } = {};

  // Check if we have data to display
  hasSpecs(): boolean {
    return this.specifications && Object.keys(this.specifications).length > 0;
  }
}