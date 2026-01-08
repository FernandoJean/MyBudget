using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Charts.Interfaces;
using MyBudget.Domain.Dtos.Charts;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing charts
    /// </summary>
    [ApiController]
    [Route("v1/charts")]
    public class ChartController(IGetBurndownDataUseCase getBurndownDataUseCase, IGetExpenseByCategoryUseCase getExpenseByCategoryUseCase, IGetExpenseBySubcategoryUseCase getExpenseBySubcategoryUseCase) : ControllerBase
    {
        private readonly IGetBurndownDataUseCase _burndownDataUseCase = getBurndownDataUseCase;
        private readonly IGetExpenseByCategoryUseCase _expensesByCategoryUseCase = getExpenseByCategoryUseCase;
        private readonly IGetExpenseBySubcategoryUseCase _expensesBySubcategoryUseCase = getExpenseBySubcategoryUseCase;

        /// <summary> Get a burndown data </summary>
        /// <param name="startDate"> Start date </param>
        /// <param name="endDate"> End date </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("burndown")]
        [SwaggerOperation(Summary = "Get burndown chart data", Tags = ["Charts"])]
        [ProducesResponseType(typeof(BurndownChartResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<BurndownChartResponseDto>> GetBurndownData([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, CancellationToken ctx)
        {
            var result = await _burndownDataUseCase.GetBurndownData(startDate, endDate, ctx);

            return Ok(result);
        }

        /// <summary>Get expenses grouped by category</summary>
        /// <param name="startDate"> Start date </param>
        /// <param name="endDate"> End date </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("expenses-by-category")]
        [SwaggerOperation(Summary = "Get expenses grouped by category", Tags = ["Charts"])]
        [ProducesResponseType(typeof(ExpensesByCategoryResponseDto), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ExpensesByCategoryResponseDto>> GetExpensesByCategory([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, CancellationToken ctx)
        {
            var result = await _expensesByCategoryUseCase.GetExpensesByCategory(startDate, endDate, ctx);

            return Ok(result);
        }

        /// <summary>Get expenses grouped by subcategory</summary>
        /// <param name="startDate"> Start date </param>
        /// <param name="endDate"> End date </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("expenses-by-subcategory")]
        [SwaggerOperation(Summary = "Get expenses grouped by subcategory", Tags = ["Charts"])]
        [ProducesResponseType(typeof(ExpensesBySubcategoryResponseDto), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ExpensesBySubcategoryResponseDto>> GetExpensesBySubcategory([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, CancellationToken ctx)
        {
            var result = await _expensesBySubcategoryUseCase.GetExpensesBySubcategory(startDate, endDate, ctx);

            return Ok(result);
        }
    }
}