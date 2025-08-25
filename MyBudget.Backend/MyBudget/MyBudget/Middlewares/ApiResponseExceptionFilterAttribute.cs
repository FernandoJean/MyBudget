namespace MyBudget.Api.Middlewares
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using MyBudget.Core.Exceptions.Category;
    using MyBudget.Core.Exceptions.Expense;
    using MyBudget.Core.Exceptions.Income;
    using MyBudget.Core.Exceptions.Repositories;
    using MyBudget.Core.Exceptions.SubCategory;
    using System.Net;

    /// <summary>
    /// Filter for exceptions into Http Responses
    /// </summary>
    public sealed class ApiResponseExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// Called after exception
        /// </summary>
        /// <param name="context"></param>
        public override void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            ObjectResult result;

            var conflictExceptions = new HashSet<Type>
            {
                typeof(CategoryAlreadyExistsException),
                typeof(SubCategoryAlreadyExistsException),
                typeof(CannotDeleteEntityWithRelationsException),
            };

            var notFoundExceptions = new HashSet<Type>
            {
                typeof(ForeignKeyConstraintException),
                typeof(ExpenseIdNotFoundException),
                typeof(IncomeIdNotFoundException),
                typeof(CategoryIdNotFoundException),
                typeof(SubcategoryIdNotFoundException),
            };

            var UnprocessableEntity = new HashSet<Type>
            {
                typeof(DuplicateEntryException),
            };

            if (conflictExceptions.Contains(exception.GetType()))
            {
                result = CreateErrorResponse(exception, (int)HttpStatusCode.Conflict);
            }
            else if (notFoundExceptions.Contains(exception.GetType()))
            {
                result = CreateErrorResponse(exception, (int)HttpStatusCode.NotFound);
            }
            else if (UnprocessableEntity.Contains(exception.GetType()))
            {
                result = CreateErrorResponse(exception, (int)HttpStatusCode.UnprocessableEntity);
            }
            else
            {
                result = CreateErrorResponse(exception, (int)HttpStatusCode.InternalServerError);
            }

            context.Result = result;
            base.OnException(context);
        }

        private static ObjectResult CreateErrorResponse(Exception exception, int statusCode)
        {
            return new ObjectResult(new
            {
                type = exception.GetType().Name,
                message = exception.Message,
                StatusCode = statusCode
            })
            {
                StatusCode = statusCode
            };
        }
    }
}
