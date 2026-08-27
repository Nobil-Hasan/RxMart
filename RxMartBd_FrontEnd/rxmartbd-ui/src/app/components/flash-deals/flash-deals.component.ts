import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router'; 
import { FlashDealService, FlashDeal, FlashDealItem } from '../../core/services/flash-deal.service';
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'app-flash-deals',
  standalone: true,
  imports: [CommonModule, RouterModule], 
  templateUrl: './flash-deals.component.html',
  styleUrls: ['./flash-deals.component.scss']
})
export class FlashDealsComponent implements OnInit, OnDestroy {
  private flashDealService = inject(FlashDealService);
  private cartService = inject(CartService); 

  activeDeal: FlashDeal | null = null;
  targetTime: number = 0;
  
  // FIXED: Added 'days' to your initial state
  timeLeft = { days: 0, hours: 0, minutes: 0, seconds: 0 };
  private timerInterval: any;

  ngOnInit(): void {
    this.flashDealService.getActiveFlashDeal().subscribe({
      next: (deal: FlashDeal | null) => {
        if (deal) {
          this.activeDeal = deal;
          this.targetTime = new Date(deal.endTime).getTime();
          
          this.updateTimer();
          this.timerInterval = setInterval(() => this.updateTimer(), 1000);
        }
      },
      error: (err) => console.error('Error fetching flash deal', err)
    });
  }

  updateTimer() {
    if (!this.targetTime) return;

    const now = new Date().getTime();
    const diff = this.targetTime - now;

    if (diff <= 0) {
      clearInterval(this.timerInterval);
      this.activeDeal = null; 
      return;
    }

    // FIXED: Added days calculation and retained the modulo for hours!
    this.timeLeft = {
      days: Math.floor(diff / (1000 * 60 * 60 * 24)),
      hours: Math.floor((diff % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60)),
      minutes: Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60)),
      seconds: Math.floor((diff % (1000 * 60)) / 1000)
    };
  }

  addToCart(event: Event, item: FlashDealItem) {
    event.stopPropagation(); 
    event.preventDefault(); 
    
    console.log('Added to cart directly from Flash Deals:', item.productName);
    
    this.cartService.addToCart(item.productId, 1);
  }

  ngOnDestroy() {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
    }
  }
}