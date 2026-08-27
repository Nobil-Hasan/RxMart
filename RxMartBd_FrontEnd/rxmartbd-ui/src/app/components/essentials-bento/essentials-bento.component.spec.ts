import { ComponentFixture, TestBed } from '@angular/core/testing';

// FIX: Updated the import path and class name to match the actual component
import { EssentialsBentoComponent } from './essentials-bento.component';

describe('EssentialsBentoComponent', () => {
  let component: EssentialsBentoComponent;
  let fixture: ComponentFixture<EssentialsBentoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EssentialsBentoComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(EssentialsBentoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});