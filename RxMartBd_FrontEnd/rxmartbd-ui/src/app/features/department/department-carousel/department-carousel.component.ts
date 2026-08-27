import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

// 1. Import your service
import { CategoryService } from '../../../core/services/category.service';

// 2. Import the REAL model from your shared folder
import { Category } from '../../../shared/models/category.model';

@Component({
  selector: 'app-department-carousel',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './department-carousel.component.html',
  styleUrls: ['./department-carousel.component.scss']
})
export class DepartmentCarouselComponent implements OnInit {
  @ViewChild('track') track!: ElementRef;

  // Now this uses the exact same Category type that your service returns
  departments: Category[] = [];

  constructor(private categoryService: CategoryService) {}

  ngOnInit(): void {
    this.categoryService.getCategories().subscribe({
      next: (data: Category[]) => {
        // --- FIXED: Filter out the subcategories so only top-level departments show! ---
        this.departments = data.filter(c => c.parentId == null);
      },
      error: (error) => {
        console.error('Error fetching departments from .NET backend:', error);
      }
    });
  }

  scrollLeft(): void {
    if (this.track) {
      this.track.nativeElement.scrollBy({ left: -400, behavior: 'smooth' });
    }
  }

  scrollRight(): void {
    if (this.track) {
      this.track.nativeElement.scrollBy({ left: 400, behavior: 'smooth' });
    }
  }
}