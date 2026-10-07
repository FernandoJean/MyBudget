using MyBudget.Application.Extensions;
using MyBudget.Domain;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Infrastructure.Extensions;
using MyBudget.Infrastructure.Persistence;
using MyBudget.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddCustomControllers();

services.AddMemoryCache();

services.AddCustomSecurity(builder.Configuration);

var connectionString = builder.Configuration.GetConnectionString("MYSQL_DATABASE") ?? throw new MysqlConnectionStringException();
services.AddSingleton(sp => new DatabaseConnection(connectionString));

builder.Services.AddRepositories();

services.AddCustomSwagger();

builder.Services.AddHttpContextAccessor();
builder.Services.AddUseCases();
builder.Services.AddServices();
builder.Services.AddStorages();

builder.Services.AddDomainServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
}

app.UseCustomSwagger();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.UseCustomSecurity();

app.MapControllers();

await app.RunAsync();