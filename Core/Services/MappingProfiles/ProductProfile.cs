using AutoMapper;
using Domain.Entities.ProductModule;
using Shared.DTOs.ProductModule;

namespace Services.MappingProfiles
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // ProductBrand -> BrandResultDto
            CreateMap<ProductBrand, BrandResultDto>();
            // ProductType -> TypeResultDto
            CreateMap<ProductType, TypeResultDto>();
            // Product -> ProductResultDto
            CreateMap<Product, ProductResultDto>()
                .ForMember(dest => dest.BrandName, options => options.MapFrom(src => src.ProductBrand.Name))
                .ForMember(dest => dest.TypeName, options => options.MapFrom(src => src.ProductType.Name))
                .ForMember(dest => dest.PictureUrl, options => options.MapFrom<PictureUrlResolver>());

        }
    }
}
