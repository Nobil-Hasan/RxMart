export interface OrderItem {
  productId: number;
  productName: string;
  quantity: number;
  price: number;
}

export interface ShippingDetails {
  fullName: string;
  phoneNumber: string;
  addressLine1: string;
  addressLine2?: string;
  city: string;
  zone: string; 
}

export interface CheckoutPayload {
  items: OrderItem[];
  shippingDetails: ShippingDetails;
  paymentMethod: string; // e.g., 'COD', 'Card', 'Bkash'
  subTotal: number;
  shippingFee: number;
  totalAmount: number;
}