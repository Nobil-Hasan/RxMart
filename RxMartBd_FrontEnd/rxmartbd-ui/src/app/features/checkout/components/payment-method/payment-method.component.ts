import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-payment-method',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './payment-method.component.html',
  styleUrls: ['./payment-method.component.scss']
})
export class PaymentMethodComponent {
  private fb = inject(FormBuilder);

  paymentForm: FormGroup = this.fb.group({
    method: ['cod', Validators.required] // 'cod' is selected by default
  });

  // Helper getter so we can dynamically style the selected option in HTML
  get selectedMethod() {
    return this.paymentForm.get('method')?.value;
  }
}