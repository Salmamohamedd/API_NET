using Domain.Entities.ProductModule;
using Shared;
using System.Linq.Expressions;

namespace Services.Specifications
{
    internal class ProductCountSpecifications : BaseSpecifications<Product, int>
    {
        public ProductCountSpecifications(ProductSpecificationParameters parameters)
            : base(p => (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId) &&
                        (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId) &&
                        (string.IsNullOrEmpty(parameters.Search) || p.Name.ToLower().ToLower().Contains(parameters.Search.ToLower())))
        {

        }

    }
}
