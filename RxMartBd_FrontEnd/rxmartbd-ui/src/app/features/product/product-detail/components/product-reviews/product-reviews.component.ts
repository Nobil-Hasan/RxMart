import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; 
import { environment } from '../../../../../../environments/environment';

@Component({
  selector: 'app-product-reviews',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './product-reviews.component.html',
  styleUrls: ['./product-reviews.component.scss']
})
export class ProductReviewsComponent implements OnChanges, OnDestroy {
  @Input() averageRating: number = 0;
  @Input() totalReviews: number = 0;
  @Input() recommendedPercentage: number = 0;
  @Input() ratingCounts: { [key: number]: number } = {};
  @Input() reviewsList: any[] = []; 

  @Output() onReviewSubmit = new EventEmitter<{ text: string, rating: number, images: File[] }>();

  starFills: number[] = [0, 0, 0, 0, 0]; 
  recommendCount: number = 0;
  formError: string | null = null;

  ratingBreakdown = [
    { stars: 5, percentage: 0 },
    { stars: 4, percentage: 0 },
    { stars: 3, percentage: 0 },
    { stars: 2, percentage: 0 },
    { stars: 1, percentage: 0 },
  ];

  newReview = {
    text: '',
    rating: null as number | null
  };

  selectedFiles: File[] = [];
  imagePreviews: string[] = [];

  // --- State for Numeric Pagination ---
  displayedReviews: any[] = [];
  currentPage: number = 1;
  itemsPerPage: number = 3;
  totalPages: number = 0;
  pages: number[] = [];

  // --- NEW: State for Image Lightbox Modal ---
  isModalOpen: boolean = false;
  selectedModalImage: string | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['averageRating'] || changes['totalReviews'] || changes['recommendedPercentage'] || changes['ratingCounts']) {
      this.calculateDynamicStats();
    }
    
    // --- Recalculate pagination when reviews list updates ---
    if (changes['reviewsList'] && this.reviewsList) {
      this.currentPage = 1; // Always start on page 1 for new data
      this.calculatePagination();
      this.updateDisplayedReviews();
    }
  }

  // --- NEW: Image Modal Navigation Methods (SAFE VERSION) ---
  openImageModal(imageUrl: string) {
    this.selectedModalImage = imageUrl;
    this.isModalOpen = true;
    document.body.style.overflow = 'hidden'; // Prevents background scrolling
  }

  closeImageModal() {
    this.isModalOpen = false;
    this.selectedModalImage = null;
    document.body.style.overflow = ''; // SAFE FIX: Reset to empty string so sticky layout doesn't break
  }

  // --- NEW: Safety catch if user navigates away while modal is open ---
  ngOnDestroy() {
    document.body.style.overflow = '';
  }

  // --- Generate the array of page numbers ---
  calculatePagination() {
    if (this.reviewsList) {
      this.totalPages = Math.ceil(this.reviewsList.length / this.itemsPerPage);
      // Creates an array like [1, 2, 3] depending on totalPages
      this.pages = Array.from({ length: this.totalPages }, (_, i) => i + 1);
    }
  }

  // --- Slices the array for the exact current page ---
  updateDisplayedReviews() {
    if (this.reviewsList) {
      const startIndex = (this.currentPage - 1) * this.itemsPerPage;
      const endIndex = startIndex + this.itemsPerPage;
      this.displayedReviews = this.reviewsList.slice(startIndex, endIndex);
    }
  }

  // --- Navigation Methods ---
  goToPage(page: number) {
    if (page >= 1 && page <= this.totalPages && page !== this.currentPage) {
      this.currentPage = page;
      this.updateDisplayedReviews();
    }
  }

  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.updateDisplayedReviews();
    }
  }

  calculateDynamicStats() {
    this.starFills = [];
    let currentRating = this.averageRating || 0;
    
    for (let i = 1; i <= 5; i++) {
      if (currentRating >= 1) {
        this.starFills.push(100); 
        currentRating -= 1;
      } else if (currentRating > 0) {
        this.starFills.push(Math.round(currentRating * 100)); 
        currentRating = 0;
      } else {
        this.starFills.push(0); 
      }
    }

    this.recommendCount = Math.round(((this.recommendedPercentage || 0) / 100) * this.totalReviews);

    if (this.totalReviews > 0 && this.ratingCounts) {
      this.ratingBreakdown = this.ratingBreakdown.map(item => {
        const count = this.ratingCounts[item.stars] || 0;
        const pct = Math.round((count / this.totalReviews) * 100);
        return { ...item, percentage: pct };
      });
    } else {
      this.ratingBreakdown = this.ratingBreakdown.map(item => ({ ...item, percentage: 0 }));
    }
  }

  onFileSelected(event: any) {
    const files: FileList = event.target.files;
    if (files) {
      for (let i = 0; i < files.length; i++) {
        const file = files[i];
        if (file.type.match(/image\/*/) && this.selectedFiles.length < 5) {
          this.selectedFiles.push(file);
          const reader = new FileReader();
          reader.onload = (e: any) => {
            this.imagePreviews.push(e.target.result);
          };
          reader.readAsDataURL(file);
        }
      }
    }
    event.target.value = '';
  }

  removeImage(index: number) {
    this.selectedFiles.splice(index, 1);
    this.imagePreviews.splice(index, 1);
  }

  getFullImageUrl(path: string): string {
    const baseDomain = environment.apiUrl.replace('/api', '');
    return `${baseDomain}${path}`;
  }

  submitReview() {
    if (!this.newReview.rating || !this.newReview.text.trim()) {
      this.formError = 'Please provide both a rating and a written review.';
      return;
    }

    this.formError = null;

    this.onReviewSubmit.emit({
      text: this.newReview.text,
      rating: Number(this.newReview.rating),
      images: this.selectedFiles
    });

    this.newReview = { text: '', rating: null };
    this.selectedFiles = [];
    this.imagePreviews = [];
  }
}