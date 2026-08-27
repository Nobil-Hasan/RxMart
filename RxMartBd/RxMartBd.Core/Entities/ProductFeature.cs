namespace RxMartBd.Core.Entities
{
    public class ProductFeature : BaseEntity
    {
        public int ProductId { get; set; }
        public string FeatureText { get; set; } = string.Empty;
        public Product Product { get; set; } = null!;
    }
}