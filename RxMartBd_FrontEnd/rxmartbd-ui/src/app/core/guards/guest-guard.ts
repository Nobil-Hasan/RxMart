import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const guestGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // If the user IS logged in, bounce them back to the home page
  if (authService.isLoggedIn()) {
    router.navigate(['/']);
    return false; // Deny access to the login/register route
  }

  // If they are a guest (not logged in), let them proceed
  return true; 
};