import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment'; // Adjust path if needed

// DTOs matching your .NET Backend
export interface FaqResponse {
  id: number;
  userName: string;
  questionText: string;
  answerText: string | null;
  createdAt: string | Date;
}

export interface SubmitQuestionRequest {
  productId: number;
  questionText: string;
}

@Injectable({
  providedIn: 'root'
})
export class ProductFaqService {
  private http = inject(HttpClient);
  // Make sure this matches your .NET port, e.g., 'https://localhost:7198/api/faq'
  private apiUrl = `${environment.apiUrl}/faq`; 

  getFaqsByProduct(productId: number): Observable<FaqResponse[]> {
    return this.http.get<FaqResponse[]>(`${this.apiUrl}/product/${productId}`);
  }

  askQuestion(request: SubmitQuestionRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/ask`, request);
  }
}