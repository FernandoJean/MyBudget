using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Enums;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller para o gerênciamento custos
    /// </summary>
    [ApiController]
    [Route("v1/expenses")]
    public class ExpenseController(ICreateExpenseUseCase createExpenseUseCase, IDeleteExpenseUseCase deleteExpenseUseCase, IGetAllExpensesUseCase getAllExpensesUseCase, IUpdateExpenseStatusUseCase updateExpenseStatus, IUpdateExpenseUseCase updateExpenseUseCase) : ControllerBase
    {
        private readonly ICreateExpenseUseCase _createExpenseUseCase = createExpenseUseCase;
        private readonly IDeleteExpenseUseCase _deleteExpenseUseCase = deleteExpenseUseCase;
        private readonly IGetAllExpensesUseCase _getAllExpensesUseCase = getAllExpensesUseCase;
        private readonly IUpdateExpenseStatusUseCase _updateExpenseStatus = updateExpenseStatus;
        private readonly IUpdateExpenseUseCase _updateExpenseUseCase = updateExpenseUseCase;

        /// <summary> Inserir despesa </summary>
        /// <param name="createExpenseDto"> DTO de criação de despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova despesa", Tags = ["Despesas"])]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Created)]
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

        /// <summary> Consulta todas as despesas </summary>
        /// <param name="periodType"> Filtro de período </param>
        /// <param name="startDate"> Data de início </param>
        /// <param name="endDate"> Data de fim </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Consulta todas as despesas com filtro", Tags = ["Despesas"])]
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

        /// <summary> Excluir despesa </summary>
        /// <param name="id"> Id da despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Exclui despesa por Id", Tags = ["Despesas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteExpenseUseCase.DeleteExpense(id, ctx);

            return NoContent();
        }

        /// <summary> Atualizar status de pagamento da despesa </summary>
        /// <param name="id"> Id da despesa </param>
        /// <param name="updateStatusDto"> Status da despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPatch]
        [Route("{id}/status")]
        [SwaggerOperation(Summary = "Atualiza status de pagamento da despesa", Tags = ["Despesas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromRoute, Required] Guid id, [FromBody] UpdateStatusDto updateStatusDto, CancellationToken ctx)
        {
            await _updateExpenseStatus.UpdateExpenseStatus(id, updateStatusDto, ctx);

            return NoContent();
        }

        /// <summary> Atualizar despesa </summary>
        /// <param name="id"> Id da despesa </param>
        /// <param name="updateExpenseDto"> Despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Atualiza status de pagamento da despesa", Tags = ["Despesas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateExpenseDto updateExpenseDto, CancellationToken ctx)
        {
            await _updateExpenseUseCase.UpdateExpense(id, updateExpenseDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}