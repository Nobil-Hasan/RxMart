import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Promotion } from '../../shared/models/promotion.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PromotionService {
  // Assuming your environment.ts has apiUrl set to your .NET backend (e.g., 'https://localhost:5001/api')
  private apiUrl = `${environment.apiUrl}/Promotions`;

  constructor(private http: HttpClient) { }

  // Fetches all promotions from the .NET backend
  getPromotions(): Observable<Promotion[]> {
    return this.http.get<Promotion[]>(this.apiUrl);
  }
}