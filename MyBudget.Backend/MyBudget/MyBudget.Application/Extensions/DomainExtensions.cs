using Microsoft.Extensions.DependencyInjection;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Application.UseCases.Incomes;
using MyBudget.Application.UseCases.Incomes.Interfaces;

namespace MyBudget.Application.Extensions
{
    public static class DomainExtensions
    {
        public static IServiceCollection AddDomainUseCases(this IServiceCollection services)
        {
            services.AddScoped<ICreateExpenseUseCase, CreateExpenseUseCase>();
            services.AddScoped<IDeleteExpenseUseCase, DeleteExpenseUseCase>();
            services.AddScoped<IGetAllExpensesUseCase, GetAllExpensesUseCase>();
            services.AddScoped<IUpdateExpenseStatusUseCase, UpdateExpenseStatusUseCase>();
            services.AddScoped<IUpdateExpenseUseCase, UpdateExpenseUseCase>();
            services.AddScoped<ICreateIncomeUseCase, CreateIncomeUseCase>();
            services.AddScoped<IDeleteIncomeUseCase, DeleteIncomeUseCase>();
            services.AddScoped<IGetAllIncomesUseCase, GetAllIncomesUseCase>();
            services.AddScoped<IUpdateIncomeUseCase, UpdateIncomeUseCase>();

            return services;
        }
    }
}
