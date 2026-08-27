import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { ProductDetailComponent } from './features/product/product-detail/product-detail.component';
import { DepartmentComponent } from './features/department/department.component';

// --- Import the Password Reset Components ---
import { ForgotPasswordComponent } from './features/auth/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './features/auth/reset-password/reset-password.component';

// --- Import the Brand Component ---
import { BrandComponent } from './features/brand/brand.component';

// --- Import the Search Result Component ---
import { SearchResultComponent } from './features/search-result/search-result.component';

// --- Import our Guest Guard ---
import { guestGuard } from './core/guards/guest-guard';

// --- NEW: Import the Checkout Component ---
import { CheckoutComponent } from './features/checkout/checkout.component';

export const routes: Routes = [
  { path: '', component: HomeComponent, pathMatch: 'full' }, 
  
  // --- Attached the guestGuard to all Auth routes ---
  { path: 'login', component: LoginComponent, canActivate: [guestGuard] },
  { path: 'register', component: RegisterComponent, canActivate: [guestGuard] },
  { path: 'forgot-password', component: ForgotPasswordComponent, canActivate: [guestGuard] },
  { path: 'reset-password', component: ResetPasswordComponent, canActivate: [guestGuard] },
  
  // Route for the Product Details Page
  { path: 'product/:id', component: ProductDetailComponent },
  
  // Active route that listens for the carousel clicks and loads the Department page!
  { path: 'category/:slug', component: DepartmentComponent }, 

  // Active route that listens for brand logo clicks!
  { path: 'brand/:slug', component: BrandComponent },

  // Route for the Search Results Page!
  { path: 'search', component: SearchResultComponent },

  // --- NEW: Route for the Checkout Page! ---
  { path: 'checkout', component: CheckoutComponent },

  { path: '**', redirectTo: '' }
];