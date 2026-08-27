import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';

// Fix #1: Correctly import the component with its full name
import { BrandSpotlightComponent } from './brand-spotlight.component';

describe('BrandSpotlightComponent', () => {
  let component: BrandSpotlightComponent;
  let fixture: ComponentFixture<BrandSpotlightComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      // Fix #2: Added HttpClientTestingModule so your BrandService doesn't crash the test runner
      imports: [BrandSpotlightComponent, HttpClientTestingModule]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BrandSpotlightComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});