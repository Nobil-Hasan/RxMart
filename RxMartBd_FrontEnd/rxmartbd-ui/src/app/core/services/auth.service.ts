import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable, tap } from 'rxjs';
import { LoginRequest, AuthResponse, RegisterRequest, ResetPasswordRequest } from '../../shared/models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Auth`; 

  login(credentials: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, credentials).pipe(
      tap(response => {
        // When .NET sends the token back, we save it to the browser!
        if (response.token) {
          localStorage.setItem('rxmart_token', response.token);
        }
      })
    );
  }

  // REVERTED: Removed tap() to prevent automatic login during registration
  register(userData: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, userData);
  }

  // --- NEW: Forgot Password API Call ---
  forgotPassword(email: string): Observable<{ message: string }> {
    // Wrapping the email in an object to match the backend ForgotPasswordDto
    return this.http.post<{ message: string }>(`${this.apiUrl}/forgot-password`, { email });
  }

  // --- NEW: Reset Password API Call ---
  resetPassword(data: ResetPasswordRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/reset-password`, data);
  }

  logout(): void {
    localStorage.removeItem('rxmart_token');
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('rxmart_token');
  }
}