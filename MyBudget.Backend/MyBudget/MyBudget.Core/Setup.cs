namespace MyBudget.Core
{
    using Microsoft.Extensions.DependencyInjection;
    using MyBudget.Core.Interfaces.UseCases;
    using MyBudget.Core.UseCases;

    public static class Setup
    {
        public static IServiceCollection AddDomainUseCase(this IServiceCollection services)
        {
            services.AddScoped<IExpenseUseCase, ExpenseUseCase>();

            return services;
        }
    }
}
