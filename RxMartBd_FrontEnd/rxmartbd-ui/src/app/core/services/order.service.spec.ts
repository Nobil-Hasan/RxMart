import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing'; // --- NEW: Required to test services that use HttpClient ---

import { OrderService } from './order.service'; // --- FIXED: Imported OrderService instead of Order ---

describe('OrderService', () => {
  let service: OrderService; // --- FIXED: Typed as OrderService ---

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule] // --- NEW: Provided the testing module ---
    });
    service = TestBed.inject(OrderService); // --- FIXED: Injected OrderService ---
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});