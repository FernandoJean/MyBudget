using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Enums;
using MyBudget.Presentation.Api.Responses;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing expenses
    /// </summary>
    [ApiController]
    [Route("v1/expenses")]
    public class ExpenseController(ICreateExpenseUseCase createExpenseUseCase, IDeleteExpenseUseCase deleteExpenseUseCase, IGetAllExpensesUseCase getAllExpensesUseCase, IUpdateExpenseStatusUseCase updateExpenseStatus, IUpdateExpenseUseCase updateExpenseUseCase, IGetUpComingBillsUseCase getUpComingBillsUseCase) : ControllerBase
    {
        private readonly ICreateExpenseUseCase _createExpenseUseCase = createExpenseUseCase;
        private readonly IDeleteExpenseUseCase _deleteExpenseUseCase = deleteExpenseUseCase;
        private readonly IGetAllExpensesUseCase _getAllExpensesUseCase = getAllExpensesUseCase;
        private readonly IUpdateExpenseStatusUseCase _updateExpenseStatus = updateExpenseStatus;
        private readonly IUpdateExpenseUseCase _updateExpenseUseCase = updateExpenseUseCase;
        private readonly IGetUpComingBillsUseCase _getUpComingBillsUseCase = getUpComingBillsUseCase;

        /// <summary> Create a new expense </summary>
        /// <param name="createExpenseDto"> DTO with expense creation data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new expense", Tags = ["Expenses"])]
        [ProducesResponseType(typeof(CreateExpenseResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Create([FromBody, Required] CreateExpenseRequestDto createExpenseDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _createExpenseUseCase.CreateExpense(createExpenseDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Get all expenses with filters </summary>
        /// <param name="periodType"> Period filter </param>
        /// <param name="startDate"> Start date </param>
        /// <param name="endDate"> End date </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all expenses with filters", Tags = ["Expenses"])]
        [ProducesResponseType(typeof(IEnumerable<ExpenseResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll(CancellationToken ctx, [FromQuery] FilterPeriodType periodType = FilterPeriodType.Last30Days, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var expenseFilterDto = new FilterDateDto
            {
                PeriodType = periodType,
                StartDate = startDate,
                EndDate = endDate
            };

            var result = await _getAllExpensesUseCase.GetAllExpenses(expenseFilterDto, ctx);

            return Ok(result);
        }

        /// <summary> Delete expense by Id </summary>
        /// <param name="id"> Expense Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Deletes an expense by Id", Tags = ["Expenses"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteExpenseUseCase.DeleteExpense(id, ctx);

            return NoContent();
        }

        /// <summary> Update expense payment status </summary>
        /// <param name="id"> Expense Id </param>
        /// <param name="updateStatusDto"> Expense status data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPatch]
        [Route("{id}/status")]
        [SwaggerOperation(Summary = "Updates the payment status of an expense", Tags = ["Expenses"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromRoute, Required] Guid id, [FromBody] UpdateStatusRequestDto updateStatusDto, CancellationToken ctx)
        {
            await _updateExpenseStatus.UpdateExpenseStatus(id, updateStatusDto, ctx);

            return NoContent();
        }

        /// <summary> Update expense information </summary>
        /// <param name="id"> Expense Id </param>
        /// <param name="updateExpenseDto"> Update expense data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Updates expense information", Tags = ["Expenses"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _updateExpenseUseCase.UpdateExpense(id, updateExpenseDto, ctx);

            return NoContent();
        }

        /// <summary> Get all up coming bills </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [Route("upcoming")]
        [SwaggerOperation(Summary = "Retrieves all up coming bills", Tags = ["Expenses"])]
        [ProducesResponseType(typeof(IEnumerable<GetUpComingBillsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetUpComingBills(CancellationToken ctx)
        {
            var result = await _getUpComingBillsUseCase.GetUpComingBills(ctx);

            return Ok(result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}