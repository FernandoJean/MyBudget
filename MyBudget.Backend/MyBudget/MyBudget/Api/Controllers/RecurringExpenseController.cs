using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Domain.Dtos.RecurringExpense;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing recurring expenses
    /// </summary>
    [ApiController]
    [Route("v1/recurring-expenses")]
    public class RecurringExpenseController(ICreateRecurringExpenseUseCase createRecurringExpenseUseCase, IGetAllRecurringExpensesUseCase getAllRecurringExpensesUseCase, IEnsureRecurringExpensesForMonthUseCase ensureRecurringExpensesForMonthUseCase, IDeleteRecurringExpenseUseCase deleteRecurringExpenseUseCase, IUpdateRecurringExpenseUseCase updateRecurringExpenseUseCase) : ControllerBase
    {
        private readonly ICreateRecurringExpenseUseCase _createRecurringExpenseUseCase = createRecurringExpenseUseCase;
        private readonly IGetAllRecurringExpensesUseCase _getAllRecurringExpensesUseCase = getAllRecurringExpensesUseCase;
        private readonly IEnsureRecurringExpensesForMonthUseCase _ensureRecurringExpensesForMonthUseCase = ensureRecurringExpensesForMonthUseCase;
        private readonly IDeleteRecurringExpenseUseCase _deleteRecurringExpenseUseCase = deleteRecurringExpenseUseCase;
        private readonly IUpdateRecurringExpenseUseCase _updateRecurringExpenseUseCase = updateRecurringExpenseUseCase;

        /// <summary> Create a new recurring expense rule </summary>
        /// <param name="createRecurringExpenseDto"> DTO with recurring expense creation data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new recurring expense rule", Tags = ["Recurring Expenses"])]
        [ProducesResponseType(typeof(CreateRecurringExpenseResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<CreateRecurringExpenseResponseDto>> Create([FromBody, Required] CreateRecurringExpenseRequestDto createRecurringExpenseDto, CancellationToken ctx)
        {
            var result = await _createRecurringExpenseUseCase.CreateRecurringExpense(createRecurringExpenseDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Get all recurring expense rules </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all recurring expense rules", Tags = ["Recurring Expenses"])]
        [ProducesResponseType(typeof(IEnumerable<RecurringExpenseResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<IEnumerable<RecurringExpenseResponseDto>>> GetAll(CancellationToken ctx)
        {
            var result = await _getAllRecurringExpensesUseCase.GetAll(ctx);

            return Ok(result);
        }

        /// <summary> Materializes recurring expenses for a given month/year </summary>
        /// <param name="year"> Year (e.g. 2026) </param>
        /// <param name="month"> Month (1 to 12) </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost("materialize")]
        [SwaggerOperation(Summary = "Ensures recurring expenses are generated for a specific month", Tags = ["Recurring Expenses"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Materialize([FromQuery] int year, [FromQuery] int month, CancellationToken ctx)
        {
            await _ensureRecurringExpensesForMonthUseCase.EnsureForMonthAsync(year, month, ctx);
            return NoContent();
        }

        /// <summary> Deletes a recurring expense rule </summary>
        /// <param name="id"> Recurring expense identifier </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Deletes a recurring expense rule without affecting historical generated expenses", Tags = ["Recurring Expenses"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ctx)
        {
            await _deleteRecurringExpenseUseCase.DeleteRecurringExpense(id, ctx);
            return NoContent();
        }

        /// <summary> Updates a recurring expense rule </summary>
        /// <param name="id"> Recurring expense identifier </param>
        /// <param name="updateDto"> DTO with updated recurring expense data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut("{id:guid}")]
        [SwaggerOperation(Summary = "Updates a recurring expense rule without affecting historical generated expenses", Tags = ["Recurring Expenses"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody, Required] UpdateRecurringExpenseRequestDto updateDto, CancellationToken ctx)
        {
            await _updateRecurringExpenseUseCase.UpdateAsync(id, updateDto, ctx);
            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}