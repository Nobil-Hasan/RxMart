import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { ProductFaqService } from './product-faq.service';

describe('ProductFaqService', () => {
  let service: ProductFaqService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      // We must import this so the HttpClient doesn't throw an error in tests
      imports: [HttpClientTestingModule] 
    });
    service = TestBed.inject(ProductFaqService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});