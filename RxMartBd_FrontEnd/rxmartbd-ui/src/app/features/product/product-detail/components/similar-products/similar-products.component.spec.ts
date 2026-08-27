import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { SimilarProductsComponent } from './similar-products.component';

describe('SimilarProductsComponent', () => {
  let component: SimilarProductsComponent;
  let fixture: ComponentFixture<SimilarProductsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        SimilarProductsComponent, 
        HttpClientTestingModule, // Prevents HttpClient injection errors
        RouterTestingModule      // Prevents routerLink errors in the HTML
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SimilarProductsComponent);
    component = fixture.componentInstance;
    
    // We must supply the required inputs before detecting changes
    component.productId = 1;
    component.categoryId = 1;
    
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});