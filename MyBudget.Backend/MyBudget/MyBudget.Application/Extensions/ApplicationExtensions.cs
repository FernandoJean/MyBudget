using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MyBudget.Application.Services;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Auth;
using MyBudget.Application.UseCases.Auth.Interfaces;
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
using MyBudget.Application.UseCases.InstallmentPurchases;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Application.UseCases.PaymentCards;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Application.UseCases.RecurringExpenses;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Application.UseCases.Users;
using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.Extensions
{
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            services.TryAddScoped<ICreateExpenseUseCase, CreateExpenseUseCase>();
            services.TryAddScoped<IDeleteExpenseUseCase, DeleteExpenseUseCase>();
            services.TryAddScoped<IGetExpenseByIdUseCase, GetExpenseByIdUseCase>();
            services.TryAddScoped<IGetAllExpensesUseCase, GetAllExpensesUseCase>();
            services.TryAddScoped<IUpdateExpenseStatusUseCase, UpdateExpenseStatusUseCase>();
            services.TryAddScoped<IUpdateExpenseUseCase, UpdateExpenseUseCase>();
            services.TryAddScoped<ICreateIncomeUseCase, CreateIncomeUseCase>();
            services.TryAddScoped<IDeleteIncomeUseCase, DeleteIncomeUseCase>();
            services.TryAddScoped<IGetAllIncomesUseCase, GetAllIncomesUseCase>();
            services.TryAddScoped<IUpdateIncomeUseCase, UpdateIncomeUseCase>();
            services.TryAddScoped<ICreateCategoryUseCase, CreateCategoryUseCase>();
            services.TryAddScoped<IDeleteCategoryUseCase, DeleteCategoryUseCase>();
            services.TryAddScoped<IGetAllCategoriesUseCase, GetAllCategoriesUseCase>();
            services.TryAddScoped<IUpdateCategoryUseCase, UpdateCategoryUseCase>();
            services.TryAddScoped<ICreateSubcategoryUseCase, CreateSubcategoryUseCase>();
            services.TryAddScoped<IGetAllSubcategoriesUseCase, GetAllSubcategoriesUseCase>();
            services.TryAddScoped<IUpdateSubcategoryUseCase, UpdateSubcategoryUseCase>();
            services.TryAddScoped<IDeleteSubcategoryUseCase, DeleteSubcategoryUseCase>();
            services.TryAddScoped<ICreateCashFlowUseCase, CreateCashFlowUseCase>();
            services.TryAddScoped<IDeleteCashFlowUseCase, DeleteCashFlowUseCase>();
            services.TryAddScoped<IGetBalanceUseCase, GetBalanceUseCase>();
            services.TryAddScoped<IGetCashFlowByIdUseCase, GetCashFlowByIdUseCase>();
            services.TryAddScoped<IUpdateCashFlowUseCase, UpdateCashFlowUseCase>();
            services.TryAddScoped<IGetBurndownDataUseCase, GetBurndownDataUseCase>();
            services.TryAddScoped<IGetDashboardSummaryUseCase, GetDashboardSummaryUseCase>();
            services.TryAddScoped<IGetExpenseByCategoryUseCase, GetExpenseByCategoryUseCase>();
            services.TryAddScoped<IGetCategoryByIdUseCase, GetCategoryByIdUseCase>();
            services.TryAddScoped<IGetSubcategoryByCategoryUseCase, GetSubcategoryByCategoryUseCase>();
            services.TryAddScoped<IGetExpenseBySubcategoryUseCase, GetExpenseBySubcategoryUseCase>();
            services.TryAddScoped<IGetUpComingBillsUseCase, GetUpComingBillsUseCase>();
            services.TryAddScoped<ICreateUserUseCase, CreateUserUseCase>();
            services.TryAddScoped<IAuthenticateUserUseCase, AuthenticateUserUseCase>();
            services.TryAddScoped<IUpdateUserProfileUseCase, UpdateUserProfileUseCase>();
            services.TryAddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
            services.TryAddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
            services.TryAddScoped<IUploadAvatarUseCase, UploadAvatarUseCase>();
            services.TryAddScoped<IGetAvatarUseCase, GetAvatarUseCase>();
            services.TryAddScoped<ICreateRecurringExpenseUseCase, CreateRecurringExpenseUseCase>();
            services.TryAddScoped<IGetAllRecurringExpensesUseCase, GetAllRecurringExpensesUseCase>();
            services.TryAddScoped<IEnsureRecurringExpensesForMonthUseCase, EnsureRecurringExpensesForMonthUseCase>();
            services.TryAddScoped<IDeleteRecurringExpenseUseCase, DeleteRecurringExpenseUseCase>();
            services.TryAddScoped<IUpdateRecurringExpenseUseCase, UpdateRecurringExpenseUseCase>();
            services.TryAddScoped<ICreatePaymentCardUseCase, CreatePaymentCardUseCase>();
            services.TryAddScoped<IDeletePaymentCardUseCase, DeletePaymentCardUseCase>();
            services.TryAddScoped<IGetAllPaymentCardsUseCase, GetAllPaymentCardsUseCase>();
            services.TryAddScoped<IGetPaymentCardByIdUseCase, GetPaymentCardByIdUseCase>();
            services.TryAddScoped<IUpdatePaymentCardUseCase, UpdatePaymentCardUseCase>();
            services.TryAddScoped<ICreateInstallmentPurchaseUseCase, CreateInstallmentPurchaseUseCase>();
            services.TryAddScoped<IGetAllInstallmentPurchasesUseCase, GetAllInstallmentPurchasesUseCase>();
            services.TryAddScoped<IGetInstallmentPurchaseByIdUseCase, GetInstallmentPurchaseByIdUseCase>();
            services.TryAddScoped<IUpdateInstallmentPurchaseUseCase, UpdateInstallmentPurchaseUseCase>();
            services.TryAddScoped<IDeleteInstallmentPurchaseUseCase, DeleteInstallmentPurchaseUseCase>();
            services.TryAddScoped<IGetExpensesByInstallmentPurchaseIdUseCase, GetExpensesByInstallmentPurchaseIdUseCase>();

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.TryAddScoped<IBalanceService, BalanceService>();
            services.TryAddScoped<IPasswordHasher, PasswordHasher>();
            services.TryAddScoped<ITokenService, TokenService>();
            services.TryAddScoped<ICurrentUserService, CurrentUserService>();
            return services;
        }
    }
}