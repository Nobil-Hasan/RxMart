import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CategoryService } from '../../core/services/category.service';
import { Category } from '../../shared/models/category.model';

@Component({
  selector: 'app-category-row',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './category-row.component.html',
  styleUrls: ['./category-row.component.scss']
})
export class CategoryRowComponent implements OnInit {
  @ViewChild('scrollTrack') scrollTrack!: ElementRef; // Grabs the container
  
  topCategories: Category[] = [];

  constructor(private categoryService: CategoryService) {}

  ngOnInit(): void {
    this.categoryService.getCategories().subscribe({
      next: (categories) => {
        // We only want to show primary, top-level categories in this banner
        this.topCategories = categories.filter(c => c.parentId === null);
      },
      error: (err) => console.error('Failed to load categories', err)
    });
  }

  // Smart fallback if your SQL database has a local path that doesn't exist yet
  handleImageError(event: any) {
    event.target.src = 'https://images.unsplash.com/photo-1556740738-b6a63e27c4df?q=80&w=200&auto=format&fit=crop'; 
  }

  // Smooth scroll logic for the buttons
  scroll(direction: number): void {
    if (this.scrollTrack) {
      const scrollAmount = 300; // Adjust this number to scroll more or less per click
      this.scrollTrack.nativeElement.scrollBy({ 
        left: direction * scrollAmount, 
        behavior: 'smooth' 
      });
    }
  }
}