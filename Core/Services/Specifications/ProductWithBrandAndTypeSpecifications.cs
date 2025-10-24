using Domain.Entities.ProductModule;
using Shared;
using Shared.Enums;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        // Get All Products with ProductBrand and ProductType [Include]
        public ProductWithBrandAndTypeSpecifications(ProductSpecificationParameters parameters)
            : base(p => (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId) &&
                        (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId) &&
                        (string.IsNullOrEmpty(parameters.Search) || p.Name.ToLower().ToLower().Contains(parameters.Search.ToLower())))
        // where(p => p.BrandId == brandId && p.TypeId == typeId)
        {
            AddIncludes(p => p.ProductType);
            AddIncludes(p => p.ProductBrand);
            // Switch 4 [NameAsc, NameDesc, PriceAsc, PriceDesc]
            switch(parameters.Sort)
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

            ApplyPagination(parameters.PageSize, parameters.PageIndex);
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductType);
            AddIncludes(p => p.ProductBrand);
        }
    }
}
