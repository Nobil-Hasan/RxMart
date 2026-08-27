import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DepartmentComponent } from './department.component';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import { CategoryService } from '../../core/services/category.service';

describe('DepartmentComponent', () => {
  let component: DepartmentComponent;
  let fixture: ComponentFixture<DepartmentComponent>;

  // Mocking the CategoryService for the child Carousel component
  const mockCategoryService = {
    getCategories: () => of([])
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DepartmentComponent],
      providers: [
        // Mocking the ActivatedRoute so the page can fake a URL slug
        {
          provide: ActivatedRoute,
          useValue: {
            paramMap: of({ get: (key: string) => 'electronics' })
          }
        },
        { provide: CategoryService, useValue: mockCategoryService }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DepartmentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});