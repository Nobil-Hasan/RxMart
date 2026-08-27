import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-dynamic-filter',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './dynamic-filter.component.html',
  styleUrls: ['./dynamic-filter.component.scss']
})
export class DynamicFilterComponent {
  @Output() filterChange = new EventEmitter<any>();

  @Input() brands: { id: number, name: string, count: number }[] = [];
  // --- NEW: Input for subcategories ---
  @Input() subcategories: { id: number, name: string, count: number }[] = [];
  @Input() bestSellingCount: number = 0;
  
  isPriceOpen: boolean = true;
  isBrandsOpen: boolean = true;
  isFlagOpen: boolean = true;
  // --- NEW: Accordion state ---
  isSubcategoriesOpen: boolean = true;

  minPrice: number = 0;
  maxPrice: number = 250000; 
  selectedBrandIds: number[] = [];
  // --- NEW: Tracking selected subcategories ---
  selectedSubCategoryIds: number[] = [];
  bestSellingOnly: boolean = false;

  // --- UPDATED: Toggle function supports subcategories ---
  toggleSection(section: 'price' | 'brands' | 'flag' | 'subcategories') {
    if (section === 'price') this.isPriceOpen = !this.isPriceOpen;
    if (section === 'brands') this.isBrandsOpen = !this.isBrandsOpen;
    if (section === 'flag') this.isFlagOpen = !this.isFlagOpen;
    if (section === 'subcategories') this.isSubcategoriesOpen = !this.isSubcategoriesOpen;
  }

  // --- NEW: Logic to manage selected subcategories ---
  onSubCategoryToggle(subCategoryId: number, event: any) {
    if (event.target.checked) {
      this.selectedSubCategoryIds.push(subCategoryId);
    } else {
      this.selectedSubCategoryIds = this.selectedSubCategoryIds.filter(id => id !== subCategoryId);
    }
    this.onFilterUpdate();
  }

  onBrandToggle(brandId: number, event: any) {
    if (event.target.checked) {
      this.selectedBrandIds.push(brandId);
    } else {
      this.selectedBrandIds = this.selectedBrandIds.filter(id => id !== brandId);
    }
    this.onFilterUpdate();
  }

  onFilterUpdate() {
    this.filterChange.emit({
      minPrice: this.minPrice,
      maxPrice: this.maxPrice,
      brandIds: this.selectedBrandIds,
      // --- NEW: Emit selected subcategories ---
      subCategoryIds: this.selectedSubCategoryIds,
      bestSellingOnly: this.bestSellingOnly
    });
  }
}