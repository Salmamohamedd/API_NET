using Domain.Entities.ProductModule;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        // Get All Products with ProductBrand and ProductType [Include]
        public ProductWithBrandAndTypeSpecifications(int? typeId, int? brandId)
            : base(p => (!typeId.HasValue || p.TypeId == typeId) &&
                        (!brandId.HasValue || p.BrandId == brandId))
        // where(p => p.BrandId == brandId && p.TypeId == typeId)
        {
            AddIncludes(p => p.ProductType);
            AddIncludes(p => p.ProductBrand);
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductType);
            AddIncludes(p => p.ProductBrand);
        }
    }
}
