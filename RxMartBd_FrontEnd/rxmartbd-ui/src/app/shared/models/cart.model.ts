export interface CartDto {
  id: number;
  userId: number;
  totalPrice: number;
  cartItems: CartItemDto[];
}

export interface CartItemDto {
  id: number;
  productId: number;
  productName: string;
  productThumbnail?: string;
  unitPrice: number;
  quantity: number;
  subTotal: number;
}

export interface AddToCartDto {
  productId: number;
  quantity: number;
}