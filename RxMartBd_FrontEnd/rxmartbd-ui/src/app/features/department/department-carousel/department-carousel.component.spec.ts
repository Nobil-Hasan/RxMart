import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DepartmentCarouselComponent } from './department-carousel.component';
import { CategoryService } from '../../../core/services/category.service';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';

describe('DepartmentCarouselComponent', () => {
  let component: DepartmentCarouselComponent;
  let fixture: ComponentFixture<DepartmentCarouselComponent>;

  // FIX: We use a simple function returning the observable instead of jasmine.createSpy
  const mockCategoryService = {
    getCategories: () => of([])
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DepartmentCarouselComponent],
      providers: [
        { provide: CategoryService, useValue: mockCategoryService },
        { provide: ActivatedRoute, useValue: {} } 
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DepartmentCarouselComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});