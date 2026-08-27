import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-brand-header',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './brand-header.component.html',
  styleUrls: ['./brand-header.component.scss']
})
export class BrandHeaderComponent {
  @Input() brandName: string = '';
  // --- NEW: Added input to receive the brand's logo URL ---
  @Input() brandLogo: string | null = null; 
}