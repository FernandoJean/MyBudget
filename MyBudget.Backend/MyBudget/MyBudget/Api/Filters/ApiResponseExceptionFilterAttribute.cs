using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MyBudget.Application.UseCases.Auth.Exceptions;
using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Incomes.Exceptions;
using MyBudget.Application.UseCases.InstallmentPurchases.Exceptions;
using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Application.UseCases.Users.Exceptions;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Presentation.Api.Responses;
using System.Net;

namespace MyBudget.Presentation.Api.Filters
{
    /// <summary>
    /// Filter for exceptions into Http Responses
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ApiResponseExceptionFilterAttribute : ExceptionFilterAttribute
    {
        private static readonly Dictionary<Type, HttpStatusCode> ExceptionStatusCodes = new()
        {
            { typeof(CategoryAlreadyExistsException), HttpStatusCode.Conflict },
            { typeof(SubcategoryAlreadyExistsException), HttpStatusCode.Conflict },
            { typeof(CannotDeleteEntityWithRelationsException), HttpStatusCode.Conflict },
            { typeof(ForeignKeyConstraintException), HttpStatusCode.NotFound },
            { typeof(ExpenseIdNotFoundException), HttpStatusCode.NotFound },
            { typeof(IncomeIdNotFoundException), HttpStatusCode.NotFound },
            { typeof(CategoryIdNotFoundException), HttpStatusCode.NotFound },
            { typeof(SubcategoryIdNotFoundException), HttpStatusCode.NotFound },
            { typeof(DuplicateEntryException), HttpStatusCode.UnprocessableEntity },
            { typeof(InsufficientBalanceException), HttpStatusCode.UnprocessableEntity },
            { typeof(CashFlowIdNotFoundException), HttpStatusCode.NotFound },
            { typeof(UserAlreadyExistsException), HttpStatusCode.Conflict },
            { typeof(UserNotFoundException), HttpStatusCode.NotFound },
            { typeof(InvalidCredentialsException), HttpStatusCode.Unauthorized },
            { typeof(InvalidCurrentPasswordException), HttpStatusCode.BadRequest },
            { typeof(NewPasswordSameAsCurrentException), HttpStatusCode.BadRequest },
            { typeof(InstallmentPurchaseIdNotFoundException), HttpStatusCode.NotFound },
            { typeof(InvalidInstallmentPurchaseException), HttpStatusCode.BadRequest },
            { typeof(InstallmentExpenseDeletionException), HttpStatusCode.Conflict },
        };

        /// <summary>
        /// Called after exception
        /// </summary>
        /// <param name="context"></param>
        public override void OnException(ExceptionContext context)
        {
            var exception = context.Exception;

            var statusCode = ExceptionStatusCodes.TryGetValue(exception.GetType(), out var code)
                ? (int)code
                : (int)HttpStatusCode.InternalServerError;

            context.Result = CreateErrorResponse(exception, statusCode);
            base.OnException(context);
        }

        private static ObjectResult CreateErrorResponse(Exception exception, int statusCode)
        {
            return new ObjectResult(new ApiErrorResponse
            {
                Type = exception.GetType().Name,
                Message = exception.Message,
                StatusCode = statusCode
            })
            {
                StatusCode = statusCode
            };
        }
    }
}