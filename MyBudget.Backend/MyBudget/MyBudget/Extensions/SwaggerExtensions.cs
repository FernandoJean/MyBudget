using Microsoft.OpenApi.Models;

namespace MyBudget.Presentation.Extensions
{
    /// <summary>
    /// Extensões para configurar Swagger na aplicação, incluindo documentação e UI.
    /// </summary>
    public static class SwaggerExtensions
    {
        /// <summary>
        /// Adiciona serviços de Swagger personalizados à coleção de serviços, configurando documentação e UI.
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
                        Description = "Sistema de gerênciamento de custos",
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
        /// Adiciona o middleware de Swagger à pipeline da aplicação, habilitando a UI no ambiente de desenvolvimento.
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
