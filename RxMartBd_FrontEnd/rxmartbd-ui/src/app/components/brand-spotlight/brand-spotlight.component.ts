import { Component, OnInit, inject, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { BrandService } from '../../core/services/brand.service';
import { Brand } from '../../shared/models/brand.model';

@Component({
  selector: 'app-brand-spotlight',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './brand-spotlight.component.html',
  styleUrls: ['./brand-spotlight.component.scss']
})
export class BrandSpotlightComponent implements OnInit {
  brands: Brand[] = [];
  private brandService = inject(BrandService);

  // Grabs the HTML container so we can trigger smooth scrolling via JavaScript
  @ViewChild('scrollContainer') scrollContainer!: ElementRef;

  ngOnInit(): void {
    this.brandService.getBrands().subscribe({
      next: (data) => {
        this.brands = data;
      },
      error: (err) => console.error('Failed to load brands', err)
    });
  }

  // Handles moving the track smoothly back and forth when arrow buttons are clicked
  scroll(direction: 'left' | 'right'): void {
    if (this.scrollContainer) {
      const container = this.scrollContainer.nativeElement;
      const scrollAmount = 340; // Adjusts how far the track jumps per click
      
      if (direction === 'left') {
        container.scrollBy({ left: -scrollAmount, behavior: 'smooth' });
      } else {
        container.scrollBy({ left: scrollAmount, behavior: 'smooth' });
      }
    }
  }

  handleImageError(event: any, brandName: string) {
    const fallbackUrl = `https://placehold.co/200x200/f0f2f5/6b7280?text=${encodeURIComponent(brandName)}`;
    
    if (event.target.src !== fallbackUrl) {
      event.target.src = fallbackUrl;
    }
  }
}