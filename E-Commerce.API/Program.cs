
namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            #region DI Container
            // Web API Services
            builder.Services.AddWebApiServices(builder.Configuration);

            // Infrastructure Services
            builder.Services.AddInfrastructureServices(builder.Configuration);

            // Core Services
            builder.Services.AddCoreServices(builder.Configuration);
            #endregion

            #region Pipelines - Middlewares
            var app = builder.Build();

            // Seed Database
            await app.SeedDatabaseAsync();

            // Middleware for Global Exception Handling
            app.UseGlobalExceptionHandlingMiddlewares();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddlewares();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("CorsPolicy");
            app.UseAuthentication(); // step 1
            app.UseAuthorization(); // step 2


            app.MapControllers();

            app.Run(); 
            #endregion
        }
    }
}
