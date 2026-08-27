import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule, Router } from '@angular/router';
import { DepartmentCarouselComponent } from './department-carousel/department-carousel.component';
import { DynamicFilterComponent } from './dynamic-filter/dynamic-filter.component'; 
import { ProductService } from '../../core/services/product.service';
import { CategoryService } from '../../core/services/category.service';
import { CartService } from '../../core/services/cart.service';
import { AuthService } from '../../core/services/auth.service';
import { Product } from '../../shared/models/product.model';
import { Category } from '../../shared/models/category.model';

@Component({
  selector: 'app-department',
  standalone: true,
  imports: [CommonModule, RouterModule, DepartmentCarouselComponent, DynamicFilterComponent], 
  templateUrl: './department.component.html',
  styleUrls: ['./department.component.scss']
})
export class DepartmentComponent implements OnInit {
  currentSlug: string | null = null;
  
  // Data arrays
  allProducts: Product[] = [];
  categories: Category[] = [];
  departmentProducts: Product[] = [];
  filteredProducts: Product[] = []; 

  // Data to feed into the dynamic filter & sorting
  availableBrands: { id: number, name: string, count: number }[] = [];
  availableSubcategories: { id: number, name: string, count: number }[] = []; // --- NEW
  bestSellingCount: number = 0;
  currentSort: string = 'default';

  // State for Mobile Filter Drawer
  isMobileFilterOpen: boolean = false;

  // Injecting your exact services
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  public cartService = inject(CartService);
  public authService = inject(AuthService);

  ngOnInit(): void {
    // 1. Fetch all categories to map slugs to IDs
    this.categoryService.getCategories().subscribe({
      next: (cats) => {
        this.categories = cats;
        this.filterProducts();
      }
    });

    // 2. Fetch all products 
    this.productService.getProducts().subscribe({
      next: (prods) => {
        this.allProducts = prods.filter(p => p.isApproved);
        this.filterProducts();
      }
    });

    // 3. Listen to the URL changes when a user clicks the carousel
    this.route.paramMap.subscribe(params => {
      this.currentSlug = params.get('slug');
      this.filterProducts();
    });
  }

  filterProducts(): void {
    if (!this.currentSlug || this.categories.length === 0 || this.allProducts.length === 0) {
      return;
    }

    const targetCategory = this.categories.find(c => c.slug === this.currentSlug);

    if (targetCategory) {
      const validCategoryIds = [targetCategory.id];
      const childCategories = this.categories.filter(c => c.parentId === targetCategory.id);
      
      childCategories.forEach(child => validCategoryIds.push(child.id));

      this.departmentProducts = this.allProducts.filter(p => validCategoryIds.includes(p.categoryId));
      this.filteredProducts = [...this.departmentProducts]; 

      // --- UPDATED: Pass the targetCategory to generate the subcategory data
      this.generateFilterData(targetCategory);
    } else {
      this.departmentProducts = [];
      this.filteredProducts = [];
    }
  }

  generateFilterData(targetCategory: Category): void {
    // 1. Best Selling
    this.bestSellingCount = this.departmentProducts.filter(p => p.averageRating >= 4.5).length;

    // --- 2. NEW: Subcategories mapping and counting ---
    const childCategories = this.categories.filter(c => c.parentId === targetCategory.id);
    this.availableSubcategories = childCategories.map(child => {
      const count = this.departmentProducts.filter(p => p.categoryId === child.id).length;
      return { id: child.id, name: child.name, count: count };
    }).filter(sub => sub.count > 0); // Hide subcategories that have 0 products

    // 3. Brands
    const brandMap = new Map<number, { id: number, name: string, count: number }>();
    this.departmentProducts.forEach(p => {
      const bId = p.brandId;
      const bName = (p as any).brandName || `Brand ${bId}`; 
      
      if (brandMap.has(bId)) {
        brandMap.get(bId)!.count++;
      } else {
        brandMap.set(bId, { id: bId, name: bName, count: 1 });
      }
    });
    this.availableBrands = Array.from(brandMap.values());
  }

  applyFilters(filters: any) {
    let tempProducts = [...this.departmentProducts];

    // 1. Filter by Max Price Slider
    if (filters.maxPrice !== undefined) {
      tempProducts = tempProducts.filter(p => p.basePrice <= filters.maxPrice);
    }

    // --- 2. NEW: Filter by Selected Subcategories ---
    if (filters.subCategoryIds && filters.subCategoryIds.length > 0) {
      tempProducts = tempProducts.filter(p => filters.subCategoryIds.includes(p.categoryId));
    }

    // 3. Filter by Selected Brands
    if (filters.brandIds && filters.brandIds.length > 0) {
      tempProducts = tempProducts.filter(p => filters.brandIds.includes(p.brandId));
    }

    // 4. Filter by Product Flag
    if (filters.bestSellingOnly) {
      tempProducts = tempProducts.filter(p => p.averageRating >= 4.5);
    }

    this.filteredProducts = tempProducts;
    
    // Always re-apply current sorting when filters change
    this.sortProducts(); 
  }

  onSortChange(event: Event) {
    const selectElement = event.target as HTMLSelectElement;
    this.currentSort = selectElement.value;
    this.sortProducts();
  }

  sortProducts() {
    if (this.currentSort === 'priceAsc') {
      this.filteredProducts.sort((a, b) => a.basePrice - b.basePrice);
    } else if (this.currentSort === 'priceDesc') {
      this.filteredProducts.sort((a, b) => b.basePrice - a.basePrice);
    }
  }

  handleImageError(event: any) {
    event.target.src = 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?q=80&w=400&auto=format&fit=crop'; 
  }

  addToCart(productId: number, event: Event) {
    event.stopPropagation();
    
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }
    
    this.cartService.addToCart(productId, 1); 
    this.cartService.isCartOpen.set(true); 
  }

  openMobileFilter() {
    this.isMobileFilterOpen = true;
    document.body.style.overflow = 'hidden'; 
  }

  closeMobileFilter() {
    this.isMobileFilterOpen = false;
    document.body.style.overflow = 'auto'; 
  }
}