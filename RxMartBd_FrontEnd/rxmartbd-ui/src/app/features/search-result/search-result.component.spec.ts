import { ComponentFixture, TestBed } from '@angular/core/testing';

// FIXED: Updated the import path and class name to match the actual component
import { SearchResultComponent } from './search-result.component';

// FIXED: Updated the describe block name for clarity
describe('SearchResultComponent', () => {
  // FIXED: Replaced SearchResult with SearchResultComponent
  let component: SearchResultComponent;
  let fixture: ComponentFixture<SearchResultComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      // FIXED: Imported the correct standalone component class
      imports: [SearchResultComponent]
    })
    .compileComponents();

    // FIXED: Created the component using the correct class
    fixture = TestBed.createComponent(SearchResultComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});