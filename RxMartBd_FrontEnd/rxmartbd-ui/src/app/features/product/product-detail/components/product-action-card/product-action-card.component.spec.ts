import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductActionCardComponent } from './product-action-card.component';

describe('ProductActionCardComponent', () => {
  let component: ProductActionCardComponent;
  let fixture: ComponentFixture<ProductActionCardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductActionCardComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ProductActionCardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});