using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Domain.Exceptions.NotFoundExceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.DTOs.ProductModule;
using Shared.Enums;

namespace Services.Implementations
{
    public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            var brandsRepo = _unitOfWork.GetRepository<ProductBrand, int>();
            // 1] UnitOfWork -> Generic repo -> BrandRepository -> GetAllAsync => returns IEnumerable<ProductBrand>
            var brands = await brandsRepo.GetAllAsync();
            // 2] Map IEnumerable<ProductBrand> to IEnumerable<BrandResultDto> [AutoMapper]
            var brandsResult = _mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return brandsResult;
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters)
        {
            var productsRepo = _unitOfWork.GetRepository<Product, int>();
            var specifications = new ProductWithBrandAndTypeSpecifications(parameters);
            var products = await productsRepo.GetAllAsync(specifications);
            var productsResult = _mapper.Map<IEnumerable<ProductResultDto>>(products);
            var pageSize = productsResult.Count();
            var countSpecifications = new ProductCountSpecifications(parameters);
            var totalCount = await productsRepo.CountAsync(countSpecifications);
            return new PaginatedResult<ProductResultDto>(parameters.PageIndex, pageSize, totalCount, productsResult); 
        }

        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var typesResult = _mapper.Map<IEnumerable<TypeResultDto>>(types);
            return typesResult;
        }

        public async Task<ProductResultDto> GetProductByIdAsync(int id)
        {
            var specifications = new ProductWithBrandAndTypeSpecifications(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(specifications);
            //var productResult = _mapper.Map<ProductResultDto>(product);
            //return productResult;
            return product is null ? throw new ProductNotFoundException(id) 
                : _mapper.Map<ProductResultDto>(product);
        }
    }
}
