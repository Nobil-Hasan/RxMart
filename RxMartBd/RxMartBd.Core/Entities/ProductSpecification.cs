namespace RxMartBd.Core.Entities
{
    public class ProductSpecification : BaseEntity
    {
        public int ProductId { get; set; }
        public string SpecName { get; set; } = string.Empty;
        public string SpecValue { get; set; } = string.Empty;
        public Product Product { get; set; } = null!;
    }
}