import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { BentoGridComponent } from './bento-grid.component';

describe('BentoGridComponent', () => {
  let component: BentoGridComponent;
  let fixture: ComponentFixture<BentoGridComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        BentoGridComponent, 
        HttpClientTestingModule, // Mocks the HTTP calls for PromotionService
        RouterTestingModule      // Mocks the routing for your 'Shop now' links
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BentoGridComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});