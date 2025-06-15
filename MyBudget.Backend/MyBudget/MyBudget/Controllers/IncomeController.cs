namespace MyBudget.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Core.Dtos.Income;
    using MyBudget.Core.Interfaces.UseCases;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento de receita
    /// </summary>
    [ApiController]
    [Route("v1/income")]
    public class IncomeController : ControllerBase
    {
        /// <summary>
        ///  Construtor do Controller Income
        /// </summary>
        public IncomeController()
        {
        }

        /// <summary> Inserir Receita </summary>
        /// <param name="incomeUseCase"> UseCase responsável por gerenciar as receitas </param>
        /// <param name="createIncomeDto"> DTO de criação de receita </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Adicionar receita", Tags = ["Receitas"])]
        [ProducesResponseType(typeof(string), 201)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Post([FromServices] IIncomeUseCase incomeUseCase, [FromBody, Required] CreateIncomeRequestDto createIncomeDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await incomeUseCase.Post(createIncomeDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}
