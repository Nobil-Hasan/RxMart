import { TestBed } from '@angular/core/testing';

// FIXED: Added 'Service' to the imported class name
import { FlashDealService } from './flash-deal.service';

// FIXED: Updated the describe block name for clarity
describe('FlashDealService', () => {
  // FIXED: Updated the variable type
  let service: FlashDealService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    // FIXED: Injected the correct class name
    service = TestBed.inject(FlashDealService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});