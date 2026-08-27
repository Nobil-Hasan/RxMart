export interface Product {
  id: number;
  name: string;
  slug: string;
  description: string;
  basePrice: number;

  // --- NEW: Global Flash Deal Properties ---
  specialPrice?: number;
  discountPercentage?: number;

  stockQuantity: number;
  thumbnailPath?: string; 
  isApproved: boolean;
  categoryId: number;
  vendorId: number;
  brandId: number;
  
  // --- FIXED: Moved up to match the C# ProductDto so the grid can read it! ---
  brandName: string; 
  averageRating: number;
  reviewCount: number;
}

// --- NEW: Matches the ProductDetailDto from the C# Backend ---
export interface ProductDetail extends Product {
  // brandName was removed from here because it's now inherited from the base Product!
  
  isFreeShipping: boolean;
  isPickupAvailable: boolean;
  
  // --- FIXED: Added the new review stat properties! ---
  recommendedPercentage: number;
  ratingCounts: { [key: number]: number }; // Maps the C# Dictionary mapping Star Rating to Count
  
  galleryImages: string[];
  keyFeatures: string[];
  specifications: { [key: string]: string }; 
}