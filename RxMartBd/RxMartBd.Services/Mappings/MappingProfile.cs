using AutoMapper;
using RxMartBd.Core.Entities;
using RxMartBd.Services.DTOs;
using System.Linq; // <-- NEW: Required for the .Average() and .Count() calculations!

namespace RxMartBd.Services.Mappings
{
    // Must inherit from AutoMapper's 'Profile' class
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category Mappings
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryUpdateDto, Category>();

            // Brand Mappings
            CreateMap<Brand, BrandDto>().ReverseMap();
            CreateMap<BrandCreateDto, Brand>();
            CreateMap<BrandUpdateDto, Brand>();

            // Vendor Mappings
            CreateMap<Vendor, VendorDto>().ReverseMap();
            CreateMap<VendorCreateDto, Vendor>();
            CreateMap<VendorUpdateDto, Vendor>();

            // User Mappings
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserCreateDto, User>();
            CreateMap<UserUpdateDto, User>();

            // Product Mappings
            CreateMap<Product, ProductDto>()
                // --- FIXED: Explicitly pull the Brand Name and calculate Ratings! ---
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src =>
                    src.Reviews != null && src.Reviews.Any() ? src.Reviews.Average(r => r.Rating) : 0))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src =>
                    src.Reviews != null ? src.Reviews.Count : 0));

            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();

            // --- NEW: Map the ProductDetailDto for your massive PDP ---
            CreateMap<Product, ProductDetailDto>()
                .IncludeBase<Product, ProductDto>() // Inherits the base mappings (like AverageRating)
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand != null ? src.Brand.Name : string.Empty))
                .ForMember(dest => dest.RecommendedPercentage, opt => opt.MapFrom(src =>
                    src.Reviews != null && src.Reviews.Any()
                    ? (double)src.Reviews.Count(r => r.Rating >= 4) / src.Reviews.Count * 100
                    : 0));

            // Map from DTO to Entity when registering a user
            // We ignore PasswordHash here because we will manually hash it with BCrypt later
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => "Customer")) // Default role
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            // Map from Entity back to DTO for safe responses
            CreateMap<User, AuthResponseDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Token, opt => opt.Ignore()); // Token is generated separately

            // CMS Content Mappings
            CreateMap<CmsContent, CmsContentDto>().ReverseMap();
            CreateMap<CmsContentCreateDto, CmsContent>();
            CreateMap<CmsContentUpdateDto, CmsContent>();

            // Promotion Mappings
            CreateMap<Promotion, PromotionDto>().ReverseMap();
            CreateMap<PromotionCreateDto, Promotion>();
            CreateMap<PromotionUpdateDto, Promotion>();

            // Map Cart Entity to Cart DTO
            CreateMap<Cart, CartDto>();

            // Flatten Product details into the CartItem DTO
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductThumbnail, opt => opt.MapFrom(src => src.Product.ThumbnailPath))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.Product.BasePrice))
                .ForMember(dest => dest.SubTotal, opt => opt.MapFrom(src => src.Product.BasePrice * src.Quantity));
        }
    }
}