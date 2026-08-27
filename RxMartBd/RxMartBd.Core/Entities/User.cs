namespace RxMartBd.Core.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty; // BD OTP Login
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer"; // Admin, Vendor, Customer

        public string? OtpCode { get; set; }
        public DateTime? OtpExpiresAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public Vendor? VendorProfile { get; set; }
        public ICollection<Cart> Carts { get; set; } = new List<Cart>(); 
    }
}