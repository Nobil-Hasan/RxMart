import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { CheckoutPayload } from '../../shared/models/checkout.model';

@Injectable({
  providedIn: 'root'
})
export class CheckoutService {
  private http = inject(HttpClient);
  
  // Adjust this endpoint string to match your actual .NET controller route!
  private apiUrl = `${environment.apiUrl}/Order`; 

  placeOrder(orderData: CheckoutPayload): Observable<{ message: string; orderId: number }> {
    return this.http.post<{ message: string; orderId: number }>(`${this.apiUrl}/create`, orderData);
  }
}