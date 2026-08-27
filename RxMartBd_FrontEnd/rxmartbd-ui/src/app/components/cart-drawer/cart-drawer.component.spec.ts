import { ComponentFixture, TestBed } from '@angular/core/testing';

// FIXED: Added 'Component' to the import name
import { CartDrawerComponent } from './cart-drawer.component';

describe('CartDrawerComponent', () => {
  let component: CartDrawerComponent;
  let fixture: ComponentFixture<CartDrawerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      // FIXED: Added 'Component' here
      imports: [CartDrawerComponent] 
    })
    .compileComponents();
    
    // FIXED: Added 'Component' here
    fixture = TestBed.createComponent(CartDrawerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges(); // Usually good to have this in the beforeEach
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});