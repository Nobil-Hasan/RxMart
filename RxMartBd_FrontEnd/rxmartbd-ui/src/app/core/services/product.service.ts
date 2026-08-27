import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { Product, ProductDetail } from '../../shared/models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private http = inject(HttpClient);
  
  // Pointing directly to your .NET Products API
  private apiUrl = `${environment.apiUrl}/Products`; 

  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  getProductById(id: number): Observable<ProductDetail> {
    return this.http.get<ProductDetail>(`${this.apiUrl}/${id}`);
  }

  // --- NEW: Search products by query string! ---
  searchProducts(query: string): Observable<Product[]> {
    // Adjust the endpoint if your C# backend expects a different route (e.g., /Products?search=...)
    return this.http.get<Product[]>(`${this.apiUrl}/search?q=${query}`);
  }

  // --- NEW: Fetch up to 4 similar items in the same category ---
  getSimilarProducts(productId: number, categoryId: number): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.apiUrl}/${productId}/similar?categoryId=${categoryId}`);
  }

  // --- FIXED: Updated to handle FormData for image uploads! ---
  submitReview(productId: number, reviewData: { text: string, rating: number, images?: File[] }): Observable<any> {
    // 1. Create a new FormData object instead of a standard JSON object
    const formData = new FormData();
    
    // 2. Append standard text/number data (converting numbers to strings for FormData)
    formData.append('productId', productId.toString());
    formData.append('rating', reviewData.rating.toString());
    formData.append('comment', reviewData.text);

    // 3. --- NEW: Loop through any attached files and append them to the form ---
    // The key 'Images' must exactly match the property name in your C# ReviewCreateDto!
    if (reviewData.images && reviewData.images.length > 0) {
      reviewData.images.forEach(file => {
        formData.append('Images', file, file.name);
      });
    }

    // 4. Send the POST request to the Reviews controller. 
    // Angular's HttpClient automatically handles setting the complex 'multipart/form-data' boundary headers!
    return this.http.post(`${environment.apiUrl}/Reviews`, formData);
  }

  // --- NEW: Fetch all reviews for a specific product ---
  getReviewsByProductId(productId: number): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiUrl}/Reviews/product/${productId}`);
  }
}