namespace Domain.Entities.ProductModule
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }
        // 1-M ProductType
        public ProductType ProductType { get; set; } // Navigational property
        public int TypeId { get; set; } // Foreign key
        // 1-M ProductBrand
        public ProductBrand ProductBrand { get; set; } // Navigational property
        public int BrandId { get; set; } // Foreign key

    }
}
