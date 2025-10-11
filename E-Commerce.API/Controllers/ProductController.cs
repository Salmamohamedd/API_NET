using E_Commerce.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("{id}")] // BaseUrl/api/Product [GET]
        public ActionResult<Product> GetProduct(int id)
        {
            return new Product() { Id = id };
        }
        [HttpGet("GetAllProducts")]
        public ActionResult<Product> GetAllProducts()
        {
            return new Product() { Id = 2025 };
        }
        [HttpPost("CreateProduct")]
        public ActionResult<Product> AddProduct(Product product)
        {
            return new Product() { Id = 2025 } ;
        }
        [HttpPut]
        public ActionResult<Product> UpdateProduct(Product product)
        {
            return new Product() { Id = 2025 };
        }
        [HttpDelete]
        public ActionResult<bool> DeleteProduct(int id)
        {
            return id > 20 ? true : false;
        }
    }
}
