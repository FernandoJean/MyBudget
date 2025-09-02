using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.UseCases;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller para o gerênciamento de receita
    /// </summary>
    [ApiController]
    [Route("v1/incomes")]
    public class IncomeController(ICreateIncomeUseCase createIncomeUseCase, IGetAllIncomesUseCase getAllIncomesUseCase, IDeleteIncomeUseCase deleteIncomeUseCase, IUpdateIncomeUseCase updateIncomeUseCase) : ControllerBase
    {
        private readonly ICreateIncomeUseCase _createIncomeUseCase = createIncomeUseCase;
        private readonly IGetAllIncomesUseCase _getAllIncomesUseCase = getAllIncomesUseCase;
        private readonly IDeleteIncomeUseCase _deleteIncomeUseCase = deleteIncomeUseCase;
        private readonly IUpdateIncomeUseCase _updateIncomeUseCase = updateIncomeUseCase;

        /// <summary> Inserir Receita </summary>
        /// <param name="createIncomeDto"> DTO de criação de receita </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Adicionar receita", Tags = ["Receitas"])]
        [ProducesResponseType(typeof(string), 201)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Create([FromBody, Required] CreateIncomeRequestDto createIncomeDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _createIncomeUseCase.CreateIncome(createIncomeDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Consulta todas as receitas </summary>
        /// <param name="periodType"> Filtro de período </param>
        /// <param name="startDate"> Data de início </param>
        /// <param name="endDate"> Data de fim </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Consulta todas as receitas com filtro", Tags = ["Receitas"])]
        [ProducesResponseType(typeof(IEnumerable<IncomeResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll(CancellationToken ctx, [FromQuery] FilterPeriodType periodType = FilterPeriodType.Last30Days, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var incomeFilterDto = new FilterDateDto
            {
                PeriodType = periodType,
                StartDate = startDate,
                EndDate = endDate
            };

            var result = await _getAllIncomesUseCase.GetAllIncomes(incomeFilterDto, ctx);

            return Ok(result);
        }

        /// <summary> Excluir receita </summary>
        /// <param name="id"> Id da receita </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Exclui receita por Id", Tags = ["Receitas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteIncomeUseCase.DeleteIncome(id, ctx);

            return NoContent();
        }

        /// <summary> Atualizar receita </summary>
        /// <param name="id"> Id da despesa </param>
        /// <param name="updateIncomeDto"> Despesa </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Atualiza status de pagamento da receita", Tags = ["Receitas"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateIncomeDto updateIncomeDto, CancellationToken ctx)
        {
            await _updateIncomeUseCase.UpdateIncome(id, updateIncomeDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}