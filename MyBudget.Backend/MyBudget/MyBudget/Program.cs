using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.OpenApi.Models;
using MyBudget.Application.Extensions;
using MyBudget.Domain;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Presentation.Api.Filters;
using MyBudget.Repositories.Mysql;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

IServiceCollection services = builder.Services;
IConfiguration configuration = builder.Configuration;

services.AddMemoryCache();

services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

services.AddEndpointsApiExplorer();

services.AddRouting(options => options.LowercaseUrls = true);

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

services.Configure<CookiePolicyOptions>(options =>
{
    options.HttpOnly = HttpOnlyPolicy.Always;
    options.Secure = CookieSecurePolicy.Always;
});

services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var mysqlConnectionString = configuration["ConnectionStrings:MYSQL_DATABASE"] ?? throw new MysqlConnectionStringException();
builder.Services.AddMysqlServer(mysqlConnectionString);

builder.Services.AddDomainUseCases();
builder.Services.AddRepositoriesMysql();
builder.Services.AddDomainUseCase();
builder.Services.AddDomainServices();

builder.Services.AddMvc(options => { options.Filters.Add<ApiResponseExceptionFilterAttribute>(); });

var app = builder.Build();

app.UseCookiePolicy();
app.UseHsts();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();