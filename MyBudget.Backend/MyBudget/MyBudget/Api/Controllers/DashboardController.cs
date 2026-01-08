using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Dashboards.Interfaces;
using MyBudget.Domain.Dtos.Dashboard;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing dashboards
    /// </summary>
    [ApiController]
    [Route("v1/dashboard")]
    public class DashboardController(IGetDashboardSummaryUseCase getDashboardSummaryUseCase) : ControllerBase
    {
        private readonly IGetDashboardSummaryUseCase _getDashboardSummaryUseCase = getDashboardSummaryUseCase;

        /// <summary> Get a summary data </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("summary")]
        [SwaggerOperation(Summary = "Get dashboard summary data", Tags = ["Dashboards"])]
        [ProducesResponseType(typeof(DashboardSummaryResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<DashboardSummaryResponseDto>> GetSummary(CancellationToken ctx)
        {
            var result = await _getDashboardSummaryUseCase.GetDashboardSummary(ctx);

            return Ok(result);
        }
    }
}