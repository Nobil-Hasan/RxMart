import { Component, inject, OnInit } from '@angular/core'; // --- FIXED: Imported OnInit
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router'; // --- FIXED: Imported ActivatedRoute
import { AuthService } from '../../../core/services/auth.service';
import { LoginRequest } from '../../../shared/models/auth.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule], 
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  private authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute); // --- NEW: Injected ActivatedRoute

  credentials: LoginRequest = { phoneOrEmail: '', password: '' };
  errorMessage: string = '';
  hidePassword = true;

  // --- NEW: Variable to hold the return destination ---
  returnUrl: string = '/'; 

  ngOnInit(): void {
    // Check if there is a 'returnUrl' in the query params. If not, default to the homepage.
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  onSubmit(): void {
    this.authService.login(this.credentials).subscribe({
      next: (res) => {
        console.log('Login successful!', res);
        
        // --- FIXED: Redirect to the captured URL instead of hardcoding '/' ---
        this.router.navigateByUrl(this.returnUrl); 
      },
      error: (err) => {
        console.error('Login failed', err);
        if (err.error && typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.message) {
          this.errorMessage = err.error.message;
        } else {
          this.errorMessage = 'Invalid email or password. Please try again.';
        }
      }
    });
  }
}