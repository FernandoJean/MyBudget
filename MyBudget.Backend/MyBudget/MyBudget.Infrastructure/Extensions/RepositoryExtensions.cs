using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Infrastructure.Persistence.Repositories;

namespace MyBudget.Infrastructure.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.TryAddScoped<IExpenseRepository, ExpenseRepository>();
            services.TryAddScoped<ICategoryRepository, CategoryRepository>();
            services.TryAddScoped<ISubcategoryRepository, SubcategoryRepository>();
            services.TryAddScoped<IIncomeRepository, IncomeRepository>();
            services.TryAddScoped<ICashFlowRepository, CashFlowRepository>();
            services.TryAddScoped<IUserRepository, UserRepository>();
            services.TryAddScoped<IRecurringExpenseRepository, RecurringExpenseRepository>();
            services.TryAddScoped<IPaymentCardRepository, PaymentCardRepository>();
            services.TryAddScoped<IInstallmentPurchaseRepository, InstallmentPurchaseRepository>();

            return services;
        }
    }
}