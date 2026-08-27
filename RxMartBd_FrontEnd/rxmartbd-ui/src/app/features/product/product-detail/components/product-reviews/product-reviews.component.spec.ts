import { ComponentFixture, TestBed } from '@angular/core/testing';

// FIXED: Corrected the class name to ProductReviewsComponent
import { ProductReviewsComponent } from './product-reviews.component';

describe('ProductReviewsComponent', () => {
  let component: ProductReviewsComponent;
  let fixture: ComponentFixture<ProductReviewsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      // FIXED: Corrected the import in the testing module
      imports: [ProductReviewsComponent]
    })
    .compileComponents();

    // FIXED: Updated the component instance creation
    fixture = TestBed.createComponent(ProductReviewsComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});