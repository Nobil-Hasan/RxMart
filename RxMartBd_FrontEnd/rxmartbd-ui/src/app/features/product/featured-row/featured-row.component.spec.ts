import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { FeaturedRowComponent } from './featured-row.component';

describe('FeaturedRowComponent', () => {
  let component: FeaturedRowComponent;
  let fixture: ComponentFixture<FeaturedRowComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      // We import HttpClientTestingModule because your service needs it to function!
      imports: [FeaturedRowComponent, HttpClientTestingModule]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FeaturedRowComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});