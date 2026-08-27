import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { CartDto, AddToCartDto } from '../../shared/models/cart.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private http = inject(HttpClient);
  
  // Update this to match your actual backend URL port!
  private apiUrl = `${environment.apiUrl || 'https://localhost:7000/api'}/cart`;

  cart = signal<CartDto | null>(null);
  isCartOpen = signal<boolean>(false);

  // --- FIXED: Looking for the correct 'rxmart_token' key! ---
  private getAuthHeaders() {
    const token = localStorage.getItem('rxmart_token') || '';
    return {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      })
    };
  }

  toggleCart() {
    this.isCartOpen.update(state => !state);
  }

  totalCartItems = computed(() => {
    const currentCart = this.cart();
    return currentCart ? currentCart.cartItems.reduce((total, item) => total + item.quantity, 0) : 0;
  });

  cartTotal = computed(() => {
    const currentCart = this.cart();
    return currentCart ? currentCart.totalPrice : 0;
  });

  // --- FIXED: Added headers to GET ---
  getCart() {
    this.http.get<CartDto>(this.apiUrl, this.getAuthHeaders()).subscribe({
      next: (data) => this.cart.set(data),
      error: (err) => console.error('Failed to load cart. Are you logged in?', err)
    });
  }

  // --- FIXED: Added headers to POST ---
  addToCart(productId: number, quantity: number = 1) {
    const payload: AddToCartDto = { productId, quantity };
    
    this.http.post<CartDto>(`${this.apiUrl}/add`, payload, this.getAuthHeaders()).subscribe({
      next: (updatedCart) => {
        this.cart.set(updatedCart); 
        console.log('Item added successfully!', updatedCart);
        this.isCartOpen.set(true); 
      },
      error: (err) => {
        console.error('Failed to add to cart. Check if your backend port matches or if token expired.', err);
      }
    });
  }

  // --- FIXED: Added headers to PUT ---
  updateQuantity(cartItemId: number, newQuantity: number) {
    const payload = { cartItemId, quantity: newQuantity };
    
    this.http.put<CartDto>(`${this.apiUrl}/update-quantity`, payload, this.getAuthHeaders()).subscribe({
      next: (updatedCart) => this.cart.set(updatedCart),
      error: (err) => console.error('Failed to update quantity', err)
    });
  }

  // --- FIXED: Added headers to DELETE ---
  removeFromCart(cartItemId: number) {
    this.http.delete<CartDto>(`${this.apiUrl}/remove/${cartItemId}`, this.getAuthHeaders()).subscribe({
      next: (updatedCart) => this.cart.set(updatedCart),
      error: (err) => console.error('Failed to remove item', err)
    });
  }
}