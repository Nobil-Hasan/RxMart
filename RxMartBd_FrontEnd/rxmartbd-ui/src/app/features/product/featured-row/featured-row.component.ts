import { Component, Input, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router'; 
import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service'; 
import { AuthService } from '../../../core/services/auth.service'; 
import { Product } from '../../../shared/models/product.model';

@Component({
  selector: 'app-featured-row',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './featured-row.component.html',
  styleUrls: ['./featured-row.component.scss']
})
export class FeaturedRowComponent implements OnInit {
  @Input() categoryName: string = ''; 
  products: Product[] = [];
  
  private productService = inject(ProductService);
  public cartService = inject(CartService); 
  public authService = inject(AuthService); 
  private router = inject(Router); 

  ngOnInit(): void {
    this.productService.getProducts().subscribe({
      next: (data) => {
        const allowedCategories = this.categoryName.split(',').map(id => Number(id.trim()));

        // 1. Try to get products from the requested category
        let featuredProducts = data.filter(p => allowedCategories.includes(p.categoryId));

        // 2. THE FIX: The UI needs exactly 3 items. If the requested category 
        // doesn't have enough inventory, backfill with other available products!
        if (featuredProducts.length < 3) {
          const fallbackProducts = data.filter(p => !allowedCategories.includes(p.categoryId));
          featuredProducts = [...featuredProducts, ...fallbackProducts];
        }

        // 3. Strictly lock the array to 3 items to preserve the hero grid layout
        this.products = featuredProducts.slice(0, 3);
      }
    });
  }

  addToCart(productId: number, event: Event) {
    event.stopPropagation();
    
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }
    
    this.cartService.addToCart(productId, 1);
  }
}