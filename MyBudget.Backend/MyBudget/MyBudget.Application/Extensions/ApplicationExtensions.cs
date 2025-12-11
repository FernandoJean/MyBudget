using Microsoft.Extensions.DependencyInjection;
using MyBudget.Application.Services;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Categories;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Application.UseCases.Charts;
using MyBudget.Application.UseCases.Charts.Interfaces;
using MyBudget.Application.UseCases.Dashboards;
using MyBudget.Application.UseCases.Dashboards.Interfaces;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Application.UseCases.Incomes;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Application.UseCases.Subcategories.Interfaces;

namespace MyBudget.Application.Extensions
{
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            services.AddScoped<ICreateExpenseUseCase, CreateExpenseUseCase>();
            services.AddScoped<IDeleteExpenseUseCase, DeleteExpenseUseCase>();
            services.AddScoped<IGetExpenseByIdUseCase, GetExpenseByIdUseCase>();
            services.AddScoped<IGetAllExpensesUseCase, GetAllExpensesUseCase>();
            services.AddScoped<IUpdateExpenseStatusUseCase, UpdateExpenseStatusUseCase>();
            services.AddScoped<IUpdateExpenseUseCase, UpdateExpenseUseCase>();
            services.AddScoped<ICreateIncomeUseCase, CreateIncomeUseCase>();
            services.AddScoped<IDeleteIncomeUseCase, DeleteIncomeUseCase>();
            services.AddScoped<IGetAllIncomesUseCase, GetAllIncomesUseCase>();
            services.AddScoped<IUpdateIncomeUseCase, UpdateIncomeUseCase>();
            services.AddScoped<ICreateCategoryUseCase, CreateCategoryUseCase>();
            services.AddScoped<IDeleteCategoryUseCase, DeleteCategoryUseCase>();
            services.AddScoped<IGetAllCategoriesUseCase, GetAllCategoriesUseCase>();
            services.AddScoped<IUpdateCategoryUseCase, UpdateCategoryUseCase>();
            services.AddScoped<ICreateSubcategoryUseCase, CreateSubcategoryUseCase>();
            services.AddScoped<IGetAllSubcategoriesUseCase, GetAllSubcategoriesUseCase>();
            services.AddScoped<IUpdateSubcategoryUseCase, UpdateSubcategoryUseCase>();
            services.AddScoped<IDeleteSubcategoryUseCase, DeleteSubcategoryUseCase>();
            services.AddScoped<ICreateCashFlowUseCase, CreateCashFlowUseCase>();
            services.AddScoped<IDeleteCashFlowUseCase, DeleteCashFlowUseCase>();
            services.AddScoped<IGetBalanceUseCase, GetBalanceUseCase>();
            services.AddScoped<IGetCashFlowByIdUseCase, GetCashFlowByIdUseCase>();
            services.AddScoped<IUpdateCashFlowUseCase, UpdateCashFlowUseCase>();
            services.AddScoped<IGetBurndownDataUseCase, GetBurndownDataUseCase>();
            services.AddScoped<IGetDashboardSummaryUseCase, GetDashboardSummaryUseCase>();
            services.AddScoped<IGetExpenseByCategoryUseCase, GetExpenseByCategoryUseCase>();
            services.AddScoped<IGetCategoryByIdUseCase, GetCategoryByIdUseCase>();
            services.AddScoped<IGetSubcategoryByCategoryUseCase, GetSubcategoryByCategoryUseCase>();
            services.AddScoped<IGetExpenseBySubcategoryUseCase, GetExpenseBySubcategoryUseCase>();
            services.AddScoped<IGetUpComingBillsUseCase, GetUpComingBillsUseCase>();

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IBalanceService, BalanceService>();

            return services;
        }
    }
}