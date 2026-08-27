import { Component, Input, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ProductFaqService, FaqResponse } from '../../../../../core/services/product-faq.service';
import { AuthService } from '../../../../../core/services/auth.service'; // Adjust path

@Component({
  selector: 'app-product-faq',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './product-faq.component.html',
  styleUrls: ['./product-faq.component.scss']
})
export class ProductFaqComponent implements OnInit {
  // Pass the product ID from the parent ProductDetailComponent
  @Input({ required: true }) productId!: number; 
  
  private faqService = inject(ProductFaqService);
  private authService = inject(AuthService);
  private router = inject(Router);

  faqs: FaqResponse[] = [];
  newQuestion: string = '';
  formError: string | null = null;
  isSubmitting = false;
  
  // Signal to handle which accordion tab is open
  expandedFaqId = signal<number | null>(null);

  ngOnInit(): void {
    this.loadFaqs();
  }

  loadFaqs(): void {
    this.faqService.getFaqsByProduct(this.productId).subscribe({
      next: (data) => {
        this.faqs = data;
      },
      error: (err) => console.error('Error loading FAQs', err)
    });
  }

  toggleAccordion(id: number): void {
    if (this.expandedFaqId() === id) {
      this.expandedFaqId.set(null);
    } else {
      this.expandedFaqId.set(id);
    }
  }

  submitQuestion(): void {
    // 1. Check Authentication
    if (!this.authService.isLoggedIn()) {
      // If not logged in, redirect to login and pass the current URL so they come back!
      this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
      return;
    }

    // 2. Validate Input
    if (!this.newQuestion.trim()) {
      this.formError = 'Please type a question before submitting.';
      return;
    }

    // 3. Submit to API
    this.formError = null;
    this.isSubmitting = true;

    this.faqService.askQuestion({ productId: this.productId, questionText: this.newQuestion })
      .subscribe({
        next: (res) => {
          this.newQuestion = ''; // Clear the form
          this.isSubmitting = false;
          this.loadFaqs(); // Refresh the list so their question appears immediately!
        },
        error: (err) => {
          this.formError = 'Failed to submit question. Please try again.';
          this.isSubmitting = false;
          console.error('Submit FAQ error', err);
        }
      });
  }
}