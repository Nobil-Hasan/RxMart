using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using RxMartBd.Core.Entities;
using RxMartBd.Data.Context;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Services
{
    public class CartService : ICartService
    {
        private readonly RxMartDbContext _context;
        private readonly IMapper _mapper;

        public CartService(RxMartDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CartDto> GetCartByUserIdAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return new CartDto { UserId = userId };

            var cartDto = _mapper.Map<CartDto>(cart);

            // --- GLOBAL CART PRICE SYNC ---
            // Fetch any currently active flash deals
            var activeDeal = await _context.FlashDeals
                .Include(f => f.FlashDealItems)
                .FirstOrDefaultAsync(f => f.EndTime > DateTime.UtcNow);

            var flashPrices = activeDeal != null 
                ? activeDeal.FlashDealItems.ToDictionary(x => x.ProductId, x => x.SpecialPrice) 
                : new Dictionary<int, decimal>();

            // Loop through the user's cart items and recalculate based on active sales
            foreach (var item in cartDto.CartItems)
            {
                if (flashPrices.TryGetValue(item.ProductId, out var specialPrice))
                {
                    // If your CartItemDto has a 'Price' or 'UnitPrice' property, uncomment this line:
                    // item.Price = specialPrice; 
                    
                    // Override the SubTotal based on the flash deal price
                    item.SubTotal = specialPrice * item.Quantity;
                }
            }

            // Finally, tally up the grand total using the newly secured SubTotals
            cartDto.TotalPrice = cartDto.CartItems.Sum(item => item.SubTotal);
            return cartDto;
        }

        public async Task<CartDto> AddItemToCartAsync(int userId, AddToCartDto dto)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }

            await _context.SaveChangesAsync();
            return await GetCartByUserIdAsync(userId); 
        }

        public async Task<CartDto> RemoveItemFromCartAsync(int userId, int cartItemId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null)
            {
                var itemToRemove = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
                if (itemToRemove != null)
                {
                    _context.CartItems.Remove(itemToRemove);
                    await _context.SaveChangesAsync();
                }
            }

            return await GetCartByUserIdAsync(userId);
        }

        public async Task<CartDto> UpdateItemQuantityAsync(int userId, UpdateCartQuantityDto dto)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null)
            {
                var itemToUpdate = cart.CartItems.FirstOrDefault(ci => ci.Id == dto.CartItemId);

                if (itemToUpdate != null)
                {
                    itemToUpdate.Quantity = dto.Quantity;
                    await _context.SaveChangesAsync();
                }
            }

            return await GetCartByUserIdAsync(userId);
        }
    }
}