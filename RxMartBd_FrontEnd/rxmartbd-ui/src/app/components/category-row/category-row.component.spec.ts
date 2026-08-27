import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing'; // Added to prevent HttpClient errors!
import { RouterModule } from '@angular/router';

// FIX: Changed from CategoryRow to CategoryRowComponent
import { CategoryRowComponent } from './category-row.component'; 

describe('CategoryRowComponent', () => {
  let component: CategoryRowComponent;
  let fixture: ComponentFixture<CategoryRowComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      // FIX: Using the correct component name and adding required testing modules
      imports: [
        CategoryRowComponent, 
        HttpClientTestingModule, 
        RouterModule.forRoot([]) // Needed because the component has [routerLink]
      ] 
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CategoryRowComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});