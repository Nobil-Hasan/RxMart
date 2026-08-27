import { ComponentFixture, TestBed } from '@angular/core/testing';

// FIXED: Corrected the import path and class name
import { ProductSpecificationsComponent } from './product-specifications.component';

describe('ProductSpecificationsComponent', () => {
  let component: ProductSpecificationsComponent;
  let fixture: ComponentFixture<ProductSpecificationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductSpecificationsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProductSpecificationsComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});