import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule, Router } from '@angular/router';

// Reused Sidebar
import { DynamicFilterComponent } from '../department/dynamic-filter/dynamic-filter.component'; 
// NEW: Child Components
import { BrandHeaderComponent } from './brand-header/brand-header.component';
import { BrandGridComponent } from './brand-grid/brand-grid.component';

import { ProductService } from '../../core/services/product.service';
import { CategoryService } from '../../core/services/category.service';
import { BrandService } from '../../core/services/brand.service';
import { Product } from '../../shared/models/product.model';
import { Category } from '../../shared/models/category.model';

@Component({
  selector: 'app-brand',
  standalone: true,
  imports: [
    CommonModule, 
    RouterModule, 
    DynamicFilterComponent, 
    BrandHeaderComponent, 
    BrandGridComponent
  ], 
  templateUrl: './brand.component.html',
  styleUrls: ['./brand.component.scss']
})
export class BrandComponent implements OnInit {
  currentBrandId: number | null = null;
  currentBrandName: string = '';
  currentBrandLogo: string | null = null;
  
  // Data arrays
  allProducts: Product[] = [];
  categories: Category[] = [];
  brandProducts: Product[] = [];
  filteredProducts: Product[] = []; 

  // Data to feed into the dynamic filter
  availableBrands: { id: number, name: string, count: number }[] = [];
  availableSubcategories: { id: number, name: string, count: number }[] = []; 
  bestSellingCount: number = 0;
  currentSort: string = 'default';

  isMobileFilterOpen: boolean = false;

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private brandService = inject(BrandService);

  ngOnInit(): void {
    // 1. Fetch all categories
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

    // 3. Listen to the URL changes
    this.route.paramMap.subscribe(params => {
      const param = params.get('slug');
      this.currentBrandId = param ? Number(param) : null;
      
      if (this.currentBrandId) {
        this.brandService.getBrandById(this.currentBrandId).subscribe({
          next: (brand: any) => {
            this.currentBrandName = brand.name;
            // --- FIXED: Using the exact property from your model! ---
            this.currentBrandLogo = brand.logoPath || null;
          },
          error: () => {
            this.currentBrandName = `Brand ${this.currentBrandId}`;
          }
        });
      }
      
      this.filterProducts();
    });
  }

  filterProducts(): void {
    if (!this.currentBrandId || this.allProducts.length === 0) {
      return;
    }

    this.brandProducts = this.allProducts.filter(p => p.brandId === this.currentBrandId);
    this.filteredProducts = [...this.brandProducts]; 
    this.generateFilterData();
  }

  generateFilterData(): void {
    this.bestSellingCount = this.brandProducts.filter(p => p.averageRating >= 4.5).length;

    const categoryMap = new Map<number, { id: number, name: string, count: number }>();
    this.brandProducts.forEach(p => {
      const cat = this.categories.find(c => c.id === p.categoryId);
      if (cat) {
        if (categoryMap.has(cat.id)) {
          categoryMap.get(cat.id)!.count++;
        } else {
          categoryMap.set(cat.id, { id: cat.id, name: cat.name, count: 1 });
        }
      }
    });
    this.availableSubcategories = Array.from(categoryMap.values());

    const brandMap = new Map<number, { id: number, name: string, count: number }>();
    this.brandProducts.forEach(p => {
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
    let tempProducts = [...this.brandProducts];

    if (filters.maxPrice !== undefined) {
      tempProducts = tempProducts.filter(p => p.basePrice <= filters.maxPrice);
    }
    if (filters.subCategoryIds && filters.subCategoryIds.length > 0) {
      tempProducts = tempProducts.filter(p => filters.subCategoryIds.includes(p.categoryId));
    }
    if (filters.brandIds && filters.brandIds.length > 0) {
      tempProducts = tempProducts.filter(p => filters.brandIds.includes(p.brandId));
    }
    if (filters.bestSellingOnly) {
      tempProducts = tempProducts.filter(p => p.averageRating >= 4.5);
    }

    this.filteredProducts = tempProducts;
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

  openMobileFilter() {
    this.isMobileFilterOpen = true;
    document.body.style.overflow = 'hidden'; 
  }

  closeMobileFilter() {
    this.isMobileFilterOpen = false;
    document.body.style.overflow = ''; 
  }
}