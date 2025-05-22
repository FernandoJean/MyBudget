namespace MyBudget.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Interfaces.UseCases;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento custos
    /// </summary>
    [ApiController]
    [Route("v1/expense")]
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
        public async Task<IActionResult> Post([FromServices] IExpenseUseCase expenseUseCase, [FromBody, Required] CreateExpenseDto createExpenseDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await expenseUseCase.Post(createExpenseDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}
