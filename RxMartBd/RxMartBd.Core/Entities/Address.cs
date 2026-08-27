namespace RxMartBd.Core.Entities
{
    public class Address : BaseEntity
    {
        public int UserId { get; set; }
        public string AddressType { get; set; } = "Home"; // Home, Office
        public string Division { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Thana { get; set; } = string.Empty;
        public string DetailedAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsDefault { get; set; }

        // Navigation Property
        public User User { get; set; } = null!;
    }
}