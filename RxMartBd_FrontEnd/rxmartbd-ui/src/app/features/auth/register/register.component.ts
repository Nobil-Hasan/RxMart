import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router'; 
import { AuthService } from '../../../core/services/auth.service';
import { RegisterRequest } from '../../../shared/models/auth.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule], 
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit {
  private authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute); 

  registerData: RegisterRequest = { fullName: '', phone: '', email: '', password: '' };
  confirmPassword = '';
  errorMessage = '';
  isLoading = false;

  hidePassword = true;
  hideConfirmPassword = true;

  returnUrl: string | null = null; 

  ngOnInit(): void {
    // Catch the returnUrl from the URL if it exists
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || null;
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  toggleConfirmVisibility(): void {
    this.hideConfirmPassword = !this.hideConfirmPassword;
  }

  get passwordCriteria() {
    const p = this.registerData.password;
    return {
      minLength: p.length >= 8,
      hasUpper: /[A-Z]/.test(p),
      hasNumber: /\d/.test(p),
      hasSpecial: /[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]+/.test(p)
    };
  }

  get isPasswordValid(): boolean {
    const c = this.passwordCriteria;
    return c.minLength && c.hasUpper && c.hasNumber && c.hasSpecial;
  }

  get passwordsMatch(): boolean {
    return this.registerData.password === this.confirmPassword;
  }

  onSubmit(): void {
    if (!this.passwordsMatch) {
      this.errorMessage = 'Passwords do not match!';
      return;
    }

    if (!this.isPasswordValid) {
      this.errorMessage = 'Please ensure your password meets all requirements.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.authService.register(this.registerData).subscribe({
      next: (res) => {
        console.log('Registration successful! Redirecting to login...');
        
        // --- REVERTED: Send them strictly to the login page ---
        if (this.returnUrl) {
          this.router.navigate(['/login'], { queryParams: { returnUrl: this.returnUrl } }); 
        } else {
          this.router.navigate(['/login']); 
        }
      },
      error: (err) => {
        console.error('Registration failed', err);
        if (err.error && typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.message) {
          this.errorMessage = err.error.message;
        } else {
          this.errorMessage = 'Registration failed. Please check your details and try again.';
        }
        this.isLoading = false;
      }
    });
  }
}