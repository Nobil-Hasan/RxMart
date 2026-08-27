import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-shipping-details',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './shipping-details.component.html',
  styleUrls: ['./shipping-details.component.scss']
})
export class ShippingDetailsComponent {
  private fb = inject(FormBuilder);

  shippingForm: FormGroup = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(3)]],
    phoneNumber: ['', [Validators.required, Validators.pattern('^[0-9]{11}$')]], // Validates an 11-digit number
    addressLine1: ['', Validators.required],
    addressLine2: [''],
    city: ['', Validators.required],
    zone: ['', Validators.required]
  });

  // Getter to easily access form controls in the HTML
  get f() {
    return this.shippingForm.controls;
  }
}