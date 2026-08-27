using System.Linq;
using Microsoft.EntityFrameworkCore;
using RxMartBd.Core.Entities;

namespace RxMartBd.Data.Context
{
    public class RxMartDbContext : DbContext
    {
        public RxMartDbContext(DbContextOptions<RxMartDbContext> options) : base(options) { }

        // 1. Identity & Multi-Tenancy
        public DbSet<User> Users { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Vendor> Vendors { get; set; }

        // 2. Catalog (PIM)
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<ProductBenefit> ProductBenefits { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        // --- NEW: Walmart Layout Data Tables ---
        public DbSet<ProductFeature> ProductFeatures { get; set; }
        public DbSet<ProductSpecification> ProductSpecifications { get; set; }

        // 3. Dynamic Tags
        public DbSet<CatalogTag> CatalogTags { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }

        // 4. Shopping & Checkout
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // 5. Engagement & Support
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ReviewImage> ReviewImages { get; set; }

        // --- NEW: Product FAQs ---
        public DbSet<ProductFaq> ProductFaqs { get; set; }

        public DbSet<SupportMessage> SupportMessages { get; set; }
        public DbSet<MessageReply> MessageReplies { get; set; }

        // 6. Marketing & Financials
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<VendorPayout> VendorPayouts { get; set; }

        // 7. CMS & Global Configuration
        public DbSet<CmsContent> CmsContents { get; set; }
        public DbSet<StoreSetting> StoreSettings { get; set; }

        // --- NEW: 8. Flash Deals ---
        public DbSet<FlashDeal> FlashDeals { get; set; }
        public DbSet<FlashDealItem> FlashDealItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }

            // 1. Prevent Order -> Address cascade loop
            modelBuilder.Entity<Order>()
                .HasOne(o => o.ShippingAddress)
                .WithMany()
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Prevent OrderItem -> ProductVariant cascade loop
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.ProductVariant)
                .WithMany()
                .HasForeignKey(oi => oi.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. FIX: Prevent CartItem -> Product cascade loop
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. FIX: Prevent Review -> Product cascade loop
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- NEW: Cascade Delete for Review Images ---
            modelBuilder.Entity<ReviewImage>()
                .HasOne(ri => ri.Review)
                .WithMany(r => r.Images)
                .HasForeignKey(ri => ri.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. FIX: Configure Self-Referencing Category Hierarchy
            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // 6. FIX: Prevent ProductFaq -> Product cascade loop
            modelBuilder.Entity<ProductFaq>()
                .HasOne(pf => pf.Product)
                .WithMany()
                .HasForeignKey(pf => pf.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- NEW: 7. Prevent FlashDealItem -> Product cascade loop ---
            modelBuilder.Entity<FlashDealItem>()
                .HasOne(fdi => fdi.Product)
                .WithMany(p => p.FlashDealItems)
                .HasForeignKey(fdi => fdi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- NEW: 8. Cascade Delete for FlashDeal Items ---
            // If you delete the main Flash Deal, it should automatically delete all the discounted items attached to it.
            modelBuilder.Entity<FlashDealItem>()
                .HasOne(fdi => fdi.FlashDeal)
                .WithMany(fd => fd.FlashDealItems)
                .HasForeignKey(fdi => fdi.FlashDealId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}