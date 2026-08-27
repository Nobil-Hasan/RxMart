import { Component, OnInit, inject, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject, of, forkJoin } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, map } from 'rxjs/operators';

import { CategoryService } from '../../../core/services/category.service';
import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service'; 
import { ProductService } from '../../../core/services/product.service'; 
import { BrandService } from '../../../core/services/brand.service'; // <-- ADDED
import { Category } from '../../../shared/models/category.model';
import { Product } from '../../../shared/models/product.model'; 
import { Brand } from '../../../shared/models/brand.model'; // <-- ADDED

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss']
})
export class NavbarComponent implements OnInit {
  private categoryService = inject(CategoryService);
  private productService = inject(ProductService); 
  private brandService = inject(BrandService); // <-- ADDED
  public authService = inject(AuthService); 
  public cartService = inject(CartService); 
  private router = inject(Router);

  categories: Category[] = [];
  
  // --- UPDATED: Multi-Entity Dynamic Search State ---
  searchQuery: string = '';
  private searchSubject = new Subject<string>();
  
  // Now holding products, brands, and categories separately!
  searchResults = {
    products: [] as Product[],
    brands: [] as Brand[],
    categories: [] as Category[]
  };
  
  isSearchDropdownOpen: boolean = false;
  
  // Desktop Mega Menu State
  isMegaMenuOpen: boolean = false;
  activeCategory: Category | null = null;

  // Mobile Drawer State
  isMobileMenuOpen: boolean = false;
  selectedMobileCategory: Category | null = null;

  ngOnInit(): void {
    // 1. Load Categories into memory on init
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
      },
      error: (err) => console.error('Failed to load categories', err)
    });

    if (this.authService.isLoggedIn()) {
      this.cartService.getCart();
    }

    // 2. The Multi-Entity RxJS Stream
    this.searchSubject.pipe(
      debounceTime(300), 
      distinctUntilChanged(),
      switchMap(query => {
        if (!query.trim()) {
          this.isSearchDropdownOpen = false;
          return of({ products: [], brands: [], categories: [] }); 
        }
        
        const lowerQuery = query.toLowerCase();

        // forkJoin runs these observables in parallel and combines the results
        return forkJoin({
          // Filter Products (Max 4)
          products: this.productService.getProducts().pipe(
            map(products => products.filter(p => p.name.toLowerCase().includes(lowerQuery)).slice(0, 4))
          ),
          // Filter Brands (Max 2)
          brands: this.brandService.getBrands().pipe(
            map(brands => brands.filter(b => b.name.toLowerCase().includes(lowerQuery)).slice(0, 2))
          ),
          // Filter Categories from memory (Max 2)
          categories: of(this.categories.filter(c => c.name.toLowerCase().includes(lowerQuery)).slice(0, 2))
        });
      })
    ).subscribe(results => {
      this.searchResults = results;
      // Open dropdown if ANY of the three arrays have results
      this.isSearchDropdownOpen = results.products.length > 0 || results.brands.length > 0 || results.categories.length > 0;
    });
  }

  // --- Dynamic Search Methods ---
  onSearchInput(event: Event): void {
    const query = (event.target as HTMLInputElement).value;
    this.searchSubject.next(query);
  }

  onSearchSubmit(): void {
    if (this.searchQuery.trim()) {
      this.isSearchDropdownOpen = false;
      this.router.navigate(['/search'], { queryParams: { q: this.searchQuery } });
    }
  }

  // --- NEW: Routing methods for each specific entity type ---
  selectProduct(productId: number): void {
    this.closeAndClearSearch();
    this.router.navigate(['/product', productId]);
  }

  selectBrand(brandId: number): void {
    this.closeAndClearSearch();
    this.router.navigate(['/brand', brandId]);
  }

  selectCategory(slug: string): void {
    this.closeAndClearSearch();
    this.router.navigate(['/category', slug]);
  }

  private closeAndClearSearch(): void {
    this.isSearchDropdownOpen = false;
    this.searchQuery = '';
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (!target.closest('.search-container')) {
      this.isSearchDropdownOpen = false;
    }
  }

  // --- Desktop Mega Menu Methods ---
  toggleMegaMenu(): void {
    this.isMegaMenuOpen = !this.isMegaMenuOpen;
    if (this.isMegaMenuOpen && this.categories.length > 0 && !this.activeCategory) {
      this.activeCategory = this.categories[0];
    }
  }

  setActiveCategory(category: Category): void {
    this.activeCategory = category;
  }

  // --- Mobile Drawer Methods ---
  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
    if (!this.isMobileMenuOpen) {
      this.selectedMobileCategory = null;
    }
  }

  closeMobileMenu(): void {
    this.isMobileMenuOpen = false;
    this.selectedMobileCategory = null;
  }

  openMobileSubmenu(category: Category): void {
    this.selectedMobileCategory = category;
  }

  closeMobileSubmenu(): void {
    this.selectedMobileCategory = null;
  }

  // --- General Methods ---
  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}