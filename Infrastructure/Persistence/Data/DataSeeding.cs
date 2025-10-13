using Domain.Contracts;
using System.Text.Json;

namespace Persistence.Data
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {
        public void SeedData()
        {
            try
            {
                // Apply any pending migrations
                if (_dbContext.Database.GetPendingMigrations().Any())
                {
                    _dbContext.Database.Migrate();
                }
                // Seed initial data if necessary
                if (!_dbContext.ProductBrands.Any())
                {
                    var productBrandsData = File.ReadAllText("../Infrastructure/Persistence/Data/DataSeed/brands.json");
                    // json => c# object [Deserialization]
                    var productBrands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandsData);
                    if (productBrands is not null && productBrands.Any())
                    {
                        _dbContext.ProductBrands.AddRange(productBrands);
                    }
                }
                if (!_dbContext.ProductTypes.Any())
                {
                    var productTypesData = File.ReadAllText("../Infrastructure/Persistence/Data/DataSeed/types.json");
                    // json => c# object [Deserialization]
                    var productTypes = JsonSerializer.Deserialize<List<ProductType>>(productTypesData);
                    if (productTypes is not null && productTypes.Any())
                    {
                        _dbContext.ProductTypes.AddRange(productTypes);
                    }
                }
                if (!_dbContext.Products.Any())
                {
                    var productsData = File.ReadAllText("../Infrastructure/Persistence/Data/DataSeed/products.json");
                    // json => c# object [Deserialization]
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                    if (products is not null && products.Any())
                    {
                        _dbContext.Products.AddRange(products);
                    }
                }
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                // Handle exception
            }
        }
    }
}
