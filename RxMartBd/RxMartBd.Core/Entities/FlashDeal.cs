using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RxMartBd.Core.Entities
{
    public class FlashDeal : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty; // e.g., "Midnight Tech Blowout"

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property: A deal contains many items
        public ICollection<FlashDealItem> FlashDealItems { get; set; } = new List<FlashDealItem>();
    }
}