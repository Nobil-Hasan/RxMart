import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';

// Importing our newly created child components
import { SearchSidebarComponent } from './components/search-sidebar/search-sidebar.component';
import { SearchToolbarComponent } from './components/search-toolbar/search-toolbar.component';
import { SearchGridComponent } from './components/search-grid/search-grid.component';

// IMPORTANT: Import your actual API service here! 
import { ProductService } from '../../core/services/product.service'; 

@Component({
  selector: 'app-search-result',
  standalone: true,
  imports: [
    CommonModule,
    SearchSidebarComponent,
    SearchToolbarComponent,
    SearchGridComponent
  ],
  templateUrl: './search-result.component.html',
  styleUrls: ['./search-result.component.scss']
})
export class SearchResultComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);
  
  // This holds the search term typed in the navbar
  searchQuery: string = '';

  // NEW: We need a master list of products so we don't lose them when filtering
  rawProducts: any[] = [];
  
  // The list that actually gets displayed in the grid
  searchResults: any[] = [];
  
  totalCount: number = 0;
  isLoading: boolean = true;
  
  // NEW: Holding the calculated frontend filters
  dynamicCategories: any[] = [];
  dynamicBrands: any[] = [];
  minPrice: number = 0;
  maxPrice: number = 0;

  ngOnInit(): void {
    // Subscribe to the URL query parameters
    this.route.queryParams.subscribe(params => {
      this.searchQuery = params['q'] || '';
      console.log('Searching for:', this.searchQuery);
      
      if (this.searchQuery) {
        this.fetchRealData(this.searchQuery);
      } else {
        this.isLoading = false;
      }
    });
  }

  fetchRealData(query: string) {
    this.isLoading = true;
    
    // Triggering the actual HTTP call to your backend
    this.productService.searchProducts(query).subscribe({
      next: (response: any[]) => { 
        // 1. Catch the raw array from the clean API
        this.rawProducts = response || []; 
        
        // 2. Set the initial grid to show everything
        this.searchResults = [...this.rawProducts]; 
        this.totalCount = this.rawProducts.length;
        
        // 3. Extract the dynamic filters from the array
        this.calculateDynamicFilters();

        this.isLoading = false;
      },
      error: (err: any) => {
        console.error('Error fetching data from RxMart backend:', err);
        this.isLoading = false;
      }
    });
  }

  // --- NEW: Catch the filter event from the Sidebar and filter the array instantly! ---
  applyFilters(filters: any) {
    console.log('Applying filters:', filters);

    // Always start with the pristine master list so we don't permanently lose products
    let filtered = [...this.rawProducts];

    // 1. Filter by Price
    if (filters.minPrice !== undefined && filters.maxPrice !== undefined) {
      filtered = filtered.filter(p => p.basePrice >= filters.minPrice && p.basePrice <= filters.maxPrice);
    }

    // 2. Filter by Category Checkboxes (If any are checked)
    if (filters.categories && filters.categories.length > 0) {
      filtered = filtered.filter(p => filters.categories.includes(p.categoryId));
    }

    // 3. Filter by Brand Checkboxes (If any are checked)
    if (filters.brands && filters.brands.length > 0) {
      filtered = filtered.filter(p => filters.brands.includes(p.brandId));
    }

    // Reassign the main array to trigger Angular's change detection and update the grid
    this.searchResults = filtered;
    
    // Update the toolbar counter so it accurately says "Showing X products..."
    this.totalCount = filtered.length;
  }

  // --- Catch the sort event from the Toolbar and sort the array instantly! ---
  onSortChange(sortOption: string) {
    console.log('Sorting grid by:', sortOption);
    
    // Create a copy of the current results so we don't mutate during the sort process unexpectedly
    let sortedArray = [...this.searchResults];

    switch (sortOption) {
      case 'price-asc':
        sortedArray.sort((a, b) => a.basePrice - b.basePrice);
        break;
      case 'price-desc':
        sortedArray.sort((a, b) => b.basePrice - a.basePrice);
        break;
      case 'rating':
        sortedArray.sort((a, b) => (b.averageRating || 0) - (a.averageRating || 0));
        break;
      case 'newest':
        // Assuming a higher ID means the product was added more recently
        sortedArray.sort((a, b) => b.id - a.id);
        break;
      case 'featured':
      default:
        // For 'featured', we revert to sorting by ID ascending (or you could sort by review count!)
        sortedArray.sort((a, b) => a.id - b.id);
        break;
    }

    // Reassign to trigger Angular's change detection to update the grid
    this.searchResults = sortedArray;
  }

  // The heavy lifting is now on the frontend!
  calculateDynamicFilters() {
    if (this.rawProducts.length === 0) {
      this.dynamicCategories = [];
      this.dynamicBrands = [];
      this.minPrice = 0;
      this.maxPrice = 0;
      return;
    }

    // Using Maps to ensure we only get unique IDs
    const categoryMap = new Map<number, string>();
    const brandMap = new Map<number, string>();
    
    // Initialize min/max with the first product's price
    let currentMin = this.rawProducts[0].basePrice;
    let currentMax = this.rawProducts[0].basePrice;

    // Loop through the raw products once
    this.rawProducts.forEach(p => {
      // Add unique categories
      if (p.categoryId && !categoryMap.has(p.categoryId)) {
        // FIXED: Looks for categoryName, falls back to ID if the backend hasn't been updated yet
        categoryMap.set(p.categoryId, p.categoryName || `Category ${p.categoryId}`); 
      }
      
      // Add unique brands
      if (p.brandId && !brandMap.has(p.brandId)) {
        brandMap.set(p.brandId, p.brandName || 'Unknown Brand');
      }

      // Check min/max prices
      if (p.basePrice < currentMin) currentMin = p.basePrice;
      if (p.basePrice > currentMax) currentMax = p.basePrice;
    });

    // Convert the unique Maps into the array structure the sidebar needs
    this.dynamicCategories = Array.from(categoryMap.entries()).map(([id, label]) => ({ 
      id: id.toString(), 
      label: label, 
      selected: false 
    }));
    
    this.dynamicBrands = Array.from(brandMap.entries()).map(([id, label]) => ({ 
      id: id.toString(), 
      label: label, 
      selected: false 
    }));
    
    // Set the slider boundaries
    this.minPrice = currentMin;
    this.maxPrice = currentMax;
  }
}