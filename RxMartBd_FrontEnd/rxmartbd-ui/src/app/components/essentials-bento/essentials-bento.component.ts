import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PromotionService } from '../../core/services/promotion.service';
import { Promotion } from '../../shared/models/promotion.model';

@Component({
  selector: 'app-essentials-bento',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './essentials-bento.component.html',
  styleUrls: ['./essentials-bento.component.scss']
})
export class EssentialsBentoComponent implements OnInit {
  groceryPromo: Promotion | undefined;
  subscribePromo: Promotion | undefined;
  pharmacyPromo: Promotion | undefined;

  constructor(private promotionService: PromotionService) {}

  ngOnInit(): void {
    this.promotionService.getPromotions().subscribe({
      next: (data) => {
        // Filter for active promos
        const activePromos = data.filter(p => p.isActive);
        
        // Target the specific rows we just inserted into SQL
        this.groceryPromo = activePromos.find(p => p.offerName.includes('Fresh Grocery'));
        this.subscribePromo = activePromos.find(p => p.offerName.includes('Wellness Subscription'));
        this.pharmacyPromo = activePromos.find(p => p.offerName.includes('Quick Rx'));
      },
      error: (err) => {
        console.error('Failed to fetch essentials promotions', err);
      }
    });
  }
}