using Microsoft.OpenApi.Models;

namespace MyBudget.Presentation.Extensions
{
    /// <summary>
    /// Extensions to configure Swagger in the application, including documentation and UI
    /// </summary>
    public static class SwaggerExtensions
    {
        /// <summary>
        /// Adds custom Swagger services to the service collection, configuring documentation and UI
        /// </summary>
        public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
        {
            services
                .AddSwaggerGen(swagger =>
                {
                    swagger.EnableAnnotations();
                    swagger.OrderActionsBy((orderApi) => orderApi.RelativePath);

                    swagger.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Title = "MyBudget",
                        Description = "Cost management system",
                        Version = "v1",
                    });

                    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Description = "JWT Authorization header using the Bearer scheme.",
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey
                    });

                    swagger.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "MyBudget.Api.xml"));
                }
            );

            services.AddEndpointsApiExplorer();

            return services;
        }

        /// <summary>
        /// Adds the Swagger middleware to the application pipeline, enabling the UI in the development environment
        /// </summary>
        public static WebApplication UseCustomSwagger(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(c =>
                {
                    c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
                });
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyBudget API V1");
                });
            }

            return app;
        }
    }
}
