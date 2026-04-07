using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using MyBudget.Presentation.Api.Filters;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Presentation.Extensions
{
    /// <summary>
    /// Extensions to configure custom controllers in the application
    /// </summary>
    public static class ControllerExtensions
    {
        /// <summary>
        /// Adds custom controllers to the IServiceCollection, configuring filters and JSON options
        /// </summary>
        public static IServiceCollection AddCustomControllers(this IServiceCollection services)
        {
            services.AddRouting(options => options.LowercaseUrls = true);

            services
                .AddControllers(options =>
                {
                    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
                    options.Filters.Add(new AuthorizeFilter(policy));

                    options.Filters.Add<ApiResponseExceptionFilterAttribute>();
                })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            return services;
        }
    }
}