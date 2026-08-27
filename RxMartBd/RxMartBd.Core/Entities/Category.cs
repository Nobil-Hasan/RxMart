namespace RxMartBd.Core.Entities
{
    public class Category : BaseEntity
    {
        public int? ParentId { get; set; } // Nullable because top-level categories have no parent
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;

        public Category? ParentCategory { get; set; }
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}