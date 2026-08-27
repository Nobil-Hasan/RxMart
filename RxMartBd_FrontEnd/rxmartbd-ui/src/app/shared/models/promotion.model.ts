export interface Promotion {
  id: number;
  offerName: string;
  couponCode: string;
  discountType: string;
  discountValue: number;
  requiredQty: number;
  freeQty: number;
  isActive: boolean;
  
  // Hero Banner Visual Fields
  tagline: string;
  title: string;
  subtitle: string;
  ctaText: string;
  link: string;
  imageUrl: string;
  bgColor: string;

  // Bento Box Field
  sizeType: string; // Expected: 'Large', 'Tall', or 'Small'
}