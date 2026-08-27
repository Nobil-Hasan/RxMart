import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

// NEW: We moved the interfaces here so the Service can guarantee type safety directly from the HTTP call!
export interface FlashDealItem {
  productId: number;
  productName: string;
  productSlug: string;
  thumbnailPath: string;
  originalPrice: number;
  specialPrice: number;
  discountPercentage: number;
  availableQuantity: number;
  initialQuantity: number; 
  averageRating: number;
  reviewCount: number;
}

export interface FlashDeal {
  id: number;
  title: string;
  startTime: string;
  endTime: string;
  items: FlashDealItem[];
}

@Injectable({
  providedIn: 'root'
})
export class FlashDealService {
  private http = inject(HttpClient);
  
  // FIXED: Port is now set to 7177 to perfectly match your backend's HTTPS profile!
  private baseUrl = 'https://localhost:7177/api/flashdeals'; 

  /**
   * Fetches the currently active flash deal along with its discounted items.
   * Returns 204 No Content (null in RxJS) if no deals are active.
   */
  // FIXED: Replaced <any> with our strict <FlashDeal> interface!
  getActiveFlashDeal(): Observable<FlashDeal | null> {
    return this.http.get<FlashDeal>(`${this.baseUrl}/active`);
  }
}