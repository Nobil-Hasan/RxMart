import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HeroCarouselComponent } from './hero-carousel.component'; // FIX: Corrected the import name

describe('HeroCarouselComponent', () => {
  let component: HeroCarouselComponent; // FIX: Corrected the type
  let fixture: ComponentFixture<HeroCarouselComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HeroCarouselComponent] // FIX: Corrected the import
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(HeroCarouselComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});