namespace RxMartBd.Core.Entities
{
    public class Vendor : BaseEntity
    {
        public int UserId { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? TradeLicense { get; set; }
        public string? NIDNumber { get; set; }
        public decimal CommissionPercentage { get; set; } = 10.00m;
        public string VerificationStatus { get; set; } = "Pending";

        // Navigation Properties
        public User User { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>(); 
    }
}