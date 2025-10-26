using AutoMapper;
using Domain.Entities.ProductModule;
using Microsoft.Extensions.Configuration;
using Shared.DTOs.ProductModule;

namespace Services.MappingProfiles
{
    internal class PictureUrlResolver(IConfiguration _configuration) : IValueResolver<Product, ProductResultDto, string>
    {
        public string Resolve(Product source, ProductResultDto destination, string destMember, ResolutionContext context)
        {
            // https://localhost:7193/{src.PictureUrl}
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;
            return $"{_configuration.GetSection("URLs")["BaseUrl"]}{source.PictureUrl}";
        }
    }
}
