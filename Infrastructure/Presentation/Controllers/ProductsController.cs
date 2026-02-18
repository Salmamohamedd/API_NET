using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using Services.Abstraction.Contracts;
using Shared;
using Shared.DTOs.ProductModule;
using Shared.Enums;
using Shared.ErrorModels;

namespace Presentation.Controllers
{
    public class ProductsController(IServiceManager _serviceManager) : ApiController
    {
        // EndPoint ==> Get AllProducts
        [RedisCache]
        [HttpGet] // BaseUrl/api/Products [GET]
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProductsAsync([FromQuery] ProductSpecificationParameters parameters)
        => Ok(await _serviceManager.ProductService.GetAllProductsAsync(parameters));

        // EndPoint ==> Get AllBrands
        [HttpGet("Brands")] // BaseUrl/api/Products/Brands [GET]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrandsAsync()
            => Ok(await _serviceManager.ProductService.GetAllBrandsAsync());

        // EndPoint ==> Get AllTypes
        [HttpGet("Types")] // BaseUrl/api/Products/Types [GET]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypesAsync()
            => Ok(await _serviceManager.ProductService.GetAllTypesAsync());

        // EndPoint ==> Get Product By Id
        [HttpGet("{id:int}")] // BaseUrl/api/Products/{id} [GET]
        [ProducesResponseType(typeof(ProductResultDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ProductResultDto>> GetProductById(int id)
            => Ok(await _serviceManager.ProductService.GetProductByIdAsync(id));
    }
}
