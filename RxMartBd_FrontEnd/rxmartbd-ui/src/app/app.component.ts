import { Component, signal, inject } from '@angular/core';
import { RouterOutlet, Router, RouterModule } from '@angular/router'; // --- ADDED: RouterModule for the logo link ---
import { NavbarComponent } from './features/layout/navbar/navbar.component';
import { FooterComponent } from './layout/footer/footer.component';
import { CartDrawerComponent } from './components/cart-drawer/cart-drawer.component'; 

@Component({
  selector: 'app-root',
  standalone: true,
  // --- ADDED: RouterModule here ---
  imports: [RouterOutlet, RouterModule, NavbarComponent, FooterComponent, CartDrawerComponent], 
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class App {
  protected readonly title = signal('rxmartbd-ui');
  public router = inject(Router); 

  // Safely checks the route by completely ignoring query parameters
  get isAuthRoute(): boolean {
    const basePath = this.router.url.split('?')[0]; 
    return basePath === '/login' || 
           basePath === '/register' || 
           basePath === '/forgot-password' || 
           basePath === '/reset-password';
  }

  // --- NEW: Safely checks if we are on the Checkout page ---
  get isCheckoutRoute(): boolean {
    const basePath = this.router.url.split('?')[0];
    return basePath === '/checkout';
  }
}