using MyBudget.Application.Extensions;
using MyBudget.Domain;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Infrastructure.Extensions;
using MyBudget.Infrastructure.Persistence;
using MyBudget.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);
IServiceCollection services = builder.Services;

services.AddCustomControllers();

services.AddMemoryCache();

services.AddCustomSecurity();

var connectionString = ((IConfiguration)builder.Configuration)["ConnectionStrings:MYSQL_DATABASE"] ?? throw new MysqlConnectionStringException();
services.AddSingleton(sp => new DatabaseConnection(connectionString));

builder.Services.AddRepositories();

services.AddCustomSwagger();

builder.Services.AddUseCases();
builder.Services.AddServices();

builder.Services.AddDomainServices();

var app = builder.Build();

app.UseCustomSecurity();

app.UseCustomSwagger();

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();