namespace MyBudget.Presentation.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Dtos.Expense;
    using MyBudget.Core.Enums;
    using MyBudget.Core.Interfaces.UseCases;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento custos
    /// </summary>
    [ApiController]
    [Route("v1/expenses")]
    public class ExpenseController : ControllerBase
    {
        /// <summary>
        ///  Construtor do Controller Expense
        /// </summary>
        public ExpenseController()
        {
        }

        /// <summary> Inserir despesa </summary>
        /// <param name="expenseUseCase"> UseCase responsável por gerenciar as despesas </param>
        /// <param name="createExpenseDto"> DTO de criação de despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova despesa", Tags = ["Despesas"])]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Post([FromServices] IExpenseUseCase expenseUseCase, [FromBody, Required] CreateExpenseRequestDto createExpenseDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await expenseUseCase.Post(createExpenseDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Consulta todas as despesas </summary>
        /// <param name="expenseUseCase"> UseCase responsável por gerenciar as despesas </param>
        /// <param name="periodType"> Filtro de período </param>
        /// <param name="startDate"> Data de início </param>
        /// <param name="endDate"> Data de fim </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Consulta todas as despesas com filtro", Tags = ["Despesas"])]
        [ProducesResponseType(typeof(IEnumerable<ExpenseResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll([FromServices] IExpenseUseCase expenseUseCase, CancellationToken ctx, [FromQuery] FilterPeriodType periodType = FilterPeriodType.Last30Days, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var expenseFilterDto = new FilterDateDto
            {
                PeriodType = periodType,
                StartDate = startDate,
                EndDate = endDate
            };

            var result = await expenseUseCase.GetAll(expenseFilterDto, ctx);

            return Ok(result);
        }

        /// <summary> Excluir despesa </summary>
        /// <param name="expenseUseCase"> UseCase responsável por gerenciar as despesas </param>
        /// <param name="id"> Id da despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Exclui despesa por Id", Tags = ["Despesas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromServices] IExpenseUseCase expenseUseCase, [FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await expenseUseCase.Delete(id, ctx);

            return NoContent();
        }

        /// <summary> Atualizar status de pagamento da despesa </summary>
        /// <param name="expenseUseCase"> UseCase responsável por gerenciar as despesas </param>
        /// <param name="id"> Id da despesa </param>
        /// <param name="updateStatusDto"> Status da despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPatch]
        [Route("{id}/status")]
        [SwaggerOperation(Summary = "Atualiza status de pagamento da despesa", Tags = ["Despesas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Patch([FromServices] IExpenseUseCase expenseUseCase, [FromRoute, Required] Guid id, [FromBody] UpdateStatusDto updateStatusDto, CancellationToken ctx)
        {
            await expenseUseCase.Patch(id, updateStatusDto, ctx);

            return NoContent();
        }

        /// <summary> Atualizar despesa </summary>
        /// <param name="expenseUseCase"> UseCase responsável por gerenciar as despesas </param>
        /// <param name="id"> Id da despesa </param>
        /// <param name="updateExpenseDto"> Despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Atualiza status de pagamento da despesa", Tags = ["Despesas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Put([FromServices] IExpenseUseCase expenseUseCase, [FromRoute, Required] Guid id, [FromBody] UpdateExpenseDto updateExpenseDto, CancellationToken ctx)
        {
            await expenseUseCase.Put(id, updateExpenseDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}