using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared;
using Shared.DTOs.ProductModule;
using Shared.Enums;
using Shared.ErrorModels;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        // EndPoint ==> Get AllProducts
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

        [ProducesResponseType(typeof(ProductResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ErrorDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
        // EndPoint ==> Get Product By Id
        [HttpGet("{id:int}")] // BaseUrl/api/Products/{id} [GET]
        public async Task<ActionResult<ProductResultDto>> GetProductById(int id)
            => Ok(await _serviceManager.ProductService.GetProductByIdAsync(id));
    }
}
