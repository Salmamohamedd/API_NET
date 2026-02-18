using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Services.Abstraction.Contracts;
using System.Text;

namespace Presentation.Attributes
{
    internal class RedisCacheAttribute(int durationInSeconds = 120) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>().CacheService;
            // Data cached or not => key
            // Key => path url + query string
            //context.HttpContext.Request.Path // api/products
            //context.HttpContext.Request.Query // query string => key, value => pageSize, 10
            string key = GenerateKey(context.HttpContext.Request);
            var result = await cacheService.GetCachedValueAsync(key);
            if(result is not null)
            {
                context.Result = new ContentResult
                {
                    Content = result,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            var resultContext = await next.Invoke();
            if(resultContext.Result is OkObjectResult okObjectResult)
            {
                await cacheService.SetCachedValueAsync(key, okObjectResult, TimeSpan.FromSeconds(durationInSeconds));
            }
            //await cacheService.SetCachedValueAsync
        }

        private string GenerateKey(HttpRequest request)
        {
            // string variable => add path /api/products
            // variable => add query string values
            var key = new StringBuilder();
            key.Append(request.Path);
            foreach(var item in request.Query.OrderBy(x => x.Key))
            {
                key.Append($"{item.Key}-{item.Value}");
            } 
            return key.ToString();
        }
    }
}
