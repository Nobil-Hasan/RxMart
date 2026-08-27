import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PromotionService } from '../../core/services/promotion.service';
import { Promotion } from '../../shared/models/promotion.model';

@Component({
  selector: 'app-hero-carousel',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './hero-carousel.component.html',
  styleUrls: ['./hero-carousel.component.scss']
})
export class HeroCarouselComponent implements OnInit, OnDestroy {
  slides: Promotion[] = [];
  
  currentIndex = 0;
  isAutoPlaying = false; 
  private autoPlayInterval: any;

  constructor(private promotionService: PromotionService) {}

  ngOnInit(): void {
    this.loadPromotions();
  }

  ngOnDestroy(): void {
    this.stopAutoPlay();
  }

  loadPromotions(): void {
    this.promotionService.getPromotions().subscribe({
      next: (data) => {
        this.slides = data.filter(promo => promo.isActive);
        
        if (this.slides.length > 0) {
          this.startAutoPlay();
        }
      },
      error: (err) => {
        console.error('Failed to fetch promotions from backend', err);
      }
    });
  }

  startAutoPlay(): void {
    this.isAutoPlaying = true;
    this.autoPlayInterval = setInterval(() => {
      this.nextSlide();
    }, 5000); 
  }

  stopAutoPlay(): void {
    this.isAutoPlaying = false;
    if (this.autoPlayInterval) {
      clearInterval(this.autoPlayInterval);
    }
  }

  togglePlayPause(): void {
    if (this.isAutoPlaying) {
      this.stopAutoPlay();
    } else {
      this.startAutoPlay();
    }
  }

  nextSlide(): void {
    if (this.slides.length > 0) {
      this.currentIndex = (this.currentIndex + 1) % this.slides.length;
    }
  }

  prevSlide(): void {
    if (this.slides.length > 0) {
      this.currentIndex = (this.currentIndex - 1 + this.slides.length) % this.slides.length;
    }
  }

  goToSlide(index: number): void {
    this.currentIndex = index;
    if (this.isAutoPlaying) {
      this.stopAutoPlay();
      this.startAutoPlay();
    }
  }

  // FIX: Added ' | undefined' to the parameter type to satisfy strict TypeScript checking!
  isLightBg(color: string | undefined): boolean {
    if (!color) return false;
    let hex = color.replace('#', '');
    
    if (hex.length === 3) hex = hex.split('').map(c => c + c).join('');
    if (hex.length !== 6) return false;
    
    const r = parseInt(hex.substring(0, 2), 16);
    const g = parseInt(hex.substring(2, 4), 16);
    const b = parseInt(hex.substring(4, 6), 16);
    const brightness = (r * 299 + g * 587 + b * 114) / 1000;
    
    return brightness > 155; 
  }
}