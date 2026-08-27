import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private http = inject(HttpClient);
  
  // Note: Adjust this URL to match the exact port your .NET API runs on!
  private apiUrl = 'https://localhost:7142/api/Order'; 

  createOrder(payload: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/create`, payload);
  }
}