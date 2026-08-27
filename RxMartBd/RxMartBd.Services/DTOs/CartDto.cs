using System.Collections.Generic;

namespace RxMartBd.Services.DTOs
{
    // Sent to Angular to display the cart
    public class CartDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalPrice { get; set; } // We will calculate this
        public List<CartItemDto> CartItems { get; set; } = new();
    }

    // Details for each item in the cart
    public class CartItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductThumbnail { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; } // UnitPrice * Quantity
    }

    // Received from Angular when clicking "Add to Cart"
    public class AddToCartDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }

    // Received from Angular when clicking "+" or "-" in the cart drawer
    public class UpdateCartQuantityDto
    {
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}