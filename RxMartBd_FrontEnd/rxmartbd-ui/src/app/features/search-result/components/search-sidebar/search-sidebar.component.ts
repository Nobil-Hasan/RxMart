import { Component, Input, Output, EventEmitter, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search-sidebar',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './search-sidebar.component.html',
  styleUrls: ['./search-sidebar.component.scss']
})
export class SearchSidebarComponent implements OnChanges {
  @Input() categories: any[] = [];
  @Input() brands: any[] = [];
  @Input() minPrice: number = 0;
  @Input() maxPrice: number = 0;

  // --- NEW: Event Emitter to shout filter changes up to the parent! ---
  @Output() filterChanged = new EventEmitter<any>();

  selectedMinPrice: number = 0;
  selectedMaxPrice: number = 0;

  isPriceOpen: boolean = true;
  isCategoryOpen: boolean = true;
  isBrandOpen: boolean = true; 

  ngOnChanges(): void {
    this.selectedMinPrice = this.minPrice;
    this.selectedMaxPrice = this.maxPrice;
  }

  toggleSection(section: 'price' | 'category' | 'brand'): void {
    if (section === 'price') this.isPriceOpen = !this.isPriceOpen;
    if (section === 'category') this.isCategoryOpen = !this.isCategoryOpen;
    if (section === 'brand') this.isBrandOpen = !this.isBrandOpen;
  }

  // --- NEW: Gathers the current state and emits it whenever a user interacts ---
  onFilterChange(): void {
    // Extract only the IDs of the categories and brands that are currently checked
    const selectedCategoryIds = this.categories.filter(c => c.selected).map(c => Number(c.id));
    const selectedBrandIds = this.brands.filter(b => b.selected).map(b => Number(b.id));

    this.filterChanged.emit({
      minPrice: this.selectedMinPrice,
      maxPrice: this.selectedMaxPrice,
      categories: selectedCategoryIds,
      brands: selectedBrandIds
    });
  }
}