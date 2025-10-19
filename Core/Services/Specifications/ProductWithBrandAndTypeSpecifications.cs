using Domain.Entities.ProductModule;
using Shared.Enums;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        // Get All Products with ProductBrand and ProductType [Include]
        public ProductWithBrandAndTypeSpecifications(int? typeId, int? brandId, ProductSortingOptions sort)
            : base(p => (!typeId.HasValue || p.TypeId == typeId) &&
                        (!brandId.HasValue || p.BrandId == brandId))
        // where(p => p.BrandId == brandId && p.TypeId == typeId)
        {
            AddIncludes(p => p.ProductType);
            AddIncludes(p => p.ProductBrand);
            // Switch 4 [NameAsc, NameDesc, PriceAsc, PriceDesc]
            switch(sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductType);
            AddIncludes(p => p.ProductBrand);
        }
    }
}
