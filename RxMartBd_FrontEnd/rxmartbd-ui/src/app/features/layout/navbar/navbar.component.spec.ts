import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { CategoryService } from '../../../core/services/category.service';
import { AuthService } from '../../../core/services/auth.service';
import { Category } from '../../../shared/models/category.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss']
})
export class NavbarComponent implements OnInit {
  private categoryService = inject(CategoryService);
  public authService = inject(AuthService); 
  private router = inject(Router);

  categories: Category[] = [];
  searchQuery: string = '';
  
  // NEW: State for the Mega Menu
  isMegaMenuOpen: boolean = false;
  activeCategory: Category | null = null;

  ngOnInit(): void {
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
      },
      error: (err) => {
        console.error('Failed to load categories', err);
      }
    });
  }

  toggleMegaMenu(): void {
    this.isMegaMenuOpen = !this.isMegaMenuOpen;
  }

  setActiveCategory(category: Category): void {
    this.activeCategory = category;
  }

  onSearch(): void {
    if (this.searchQuery.trim()) {
      console.log('Searching for:', this.searchQuery);
      // Future feature: route to search results page
      // this.router.navigate(['/search'], { queryParams: { q: this.searchQuery } });
    }
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}