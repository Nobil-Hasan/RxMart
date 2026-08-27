using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class Brand : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? LogoPath { get; set; }
        public string? BrandStory { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
