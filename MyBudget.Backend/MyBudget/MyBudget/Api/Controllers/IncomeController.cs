using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Enums;
using MyBudget.Presentation.Api.Responses;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing incomes
    /// </summary>
    [ApiController]
    [Route("v1/incomes")]
    public class IncomeController(ICreateIncomeUseCase createIncomeUseCase, IGetAllIncomesUseCase getAllIncomesUseCase, IDeleteIncomeUseCase deleteIncomeUseCase, IUpdateIncomeUseCase updateIncomeUseCase) : ControllerBase
    {
        private readonly ICreateIncomeUseCase _createIncomeUseCase = createIncomeUseCase;
        private readonly IGetAllIncomesUseCase _getAllIncomesUseCase = getAllIncomesUseCase;
        private readonly IDeleteIncomeUseCase _deleteIncomeUseCase = deleteIncomeUseCase;
        private readonly IUpdateIncomeUseCase _updateIncomeUseCase = updateIncomeUseCase;

        /// <summary> Create a new income </summary>
        /// <param name="createIncomeDto"> DTO with income creation data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new income", Tags = ["Incomes"])]
        [ProducesResponseType(typeof(IncomeResponseDto), (int)HttpStatusCode.Created)]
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

        /// <summary> Get all incomes with filters </summary>
        /// <param name="periodType"> Period filter </param>
        /// <param name="startDate"> Start date </param>
        /// <param name="endDate"> End date </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all incomes with filters", Tags = ["Incomes"])]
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

        /// <summary> Delete income by Id </summary>
        /// <param name="id"> Income Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Deletes an income by Id", Tags = ["Incomes"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteIncomeUseCase.DeleteIncome(id, ctx);

            return NoContent();
        }

        /// <summary> Update income information </summary>
        /// <param name="id"> Income Id </param>
        /// <param name="updateIncomeDto"> Updated income data </param>
        /// <param name="ctx"> Cancelation token </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Updates income information", Tags = ["Incomes"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _updateIncomeUseCase.UpdateIncome(id, updateIncomeDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}