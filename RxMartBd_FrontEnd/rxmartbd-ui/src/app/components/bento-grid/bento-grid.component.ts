import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PromotionService } from '../../core/services/promotion.service';
import { Promotion } from '../../shared/models/promotion.model';

@Component({
  selector: 'app-bento-grid',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './bento-grid.component.html',
  styleUrls: ['./bento-grid.component.scss']
})
export class BentoGridComponent implements OnInit {
  promotions: Promotion[] = [];
  private promotionService = inject(PromotionService);

  ngOnInit(): void {
    this.promotionService.getPromotions().subscribe({
      next: (data) => {
        const validSizes = ['Large', 'Wide', 'Small', 'Tall'];
        
        // Exclude the Daily Essentials
        this.promotions = data.filter(p => {
          const isCorrectSize = validSizes.includes(p.sizeType);
          const isNotDailyEssential = !p.offerName.includes('Fresh Grocery') && 
                                      !p.offerName.includes('Wellness Subscription') && 
                                      !p.offerName.includes('Quick Rx');
          
          return isCorrectSize && isNotDailyEssential;
        });
      },
      error: (err) => console.error('Failed to load promotions', err)
    });
  }
}