using Shared;
using Shared.DTOs.ProductModule;
using Shared.Enums;

namespace Services.Abstraction.Contracts
{
    public interface IProductService
    {
        // GetAllProducts
        Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters);
        // GetAllBrands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
        // GetAllTypes
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        // GetProductById
        Task<ProductResultDto> GetProductByIdAsync(int id);
    }
}
