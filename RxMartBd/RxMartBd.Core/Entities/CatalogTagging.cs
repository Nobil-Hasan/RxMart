using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class CatalogTag : BaseEntity
    {
        // e.g., TagType: "Component", Name: "RTX 4060"
        public string TagType { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? DescriptionHtml { get; set; }

        public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    }

    public class ProductTag : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int CatalogTagId { get; set; }
        public CatalogTag CatalogTag { get; set; } = null!;
    }
}
