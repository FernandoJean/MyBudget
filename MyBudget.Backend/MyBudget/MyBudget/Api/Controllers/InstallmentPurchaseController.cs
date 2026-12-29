using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Domain.Dtos.InstallmentPurchase;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing installment purchases
    /// </summary>
    [ApiController]
    [Route("v1/installment-purchases")]
    public class InstallmentPurchaseController(ICreateInstallmentPurchaseUseCase createInstallmentPurchaseUseCase, IGetAllInstallmentPurchasesUseCase getAllInstallmentPurchasesUseCase, IGetInstallmentPurchaseByIdUseCase getInstallmentPurchaseByIdUseCase, IUpdateInstallmentPurchaseUseCase updateInstallmentPurchaseUseCase, IDeleteInstallmentPurchaseUseCase deleteInstallmentPurchaseUseCase) : ControllerBase
    {
        private readonly ICreateInstallmentPurchaseUseCase _createInstallmentPurchaseUseCase = createInstallmentPurchaseUseCase;
        private readonly IGetAllInstallmentPurchasesUseCase _getAllInstallmentPurchasesUseCase = getAllInstallmentPurchasesUseCase;
        private readonly IGetInstallmentPurchaseByIdUseCase _getInstallmentPurchaseByIdUseCase = getInstallmentPurchaseByIdUseCase;
        private readonly IUpdateInstallmentPurchaseUseCase _updateInstallmentPurchaseUseCase = updateInstallmentPurchaseUseCase;
        private readonly IDeleteInstallmentPurchaseUseCase _deleteInstallmentPurchaseUseCase = deleteInstallmentPurchaseUseCase;

        /// <summary> Create a new installment purchase </summary>
        /// <param name="createDto"> DTO with installment purchase details </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates an installment purchase and its installments", Tags = ["Installment Purchases"])]
        [ProducesResponseType(typeof(CreateInstallmentPurchaseResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<CreateInstallmentPurchaseResponseDto>> Create([FromBody, Required] CreateInstallmentPurchaseRequestDto createDto, CancellationToken ctx)
        {
            var result = await _createInstallmentPurchaseUseCase.CreateInstallmentPurchase(createDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Get all installment purchases </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all installment purchases with progress", Tags = ["Installment Purchases"])]
        [ProducesResponseType(typeof(IEnumerable<InstallmentPurchaseResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<IEnumerable<InstallmentPurchaseResponseDto>>> GetAll(CancellationToken ctx)
        {
            var result = await _getAllInstallmentPurchasesUseCase.GetAll(ctx);

            return Ok(result);
        }

        /// <summary> Get an installment purchase and its installments </summary>
        /// <param name="id"> Installment Purchase Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Retrieves a purchase and its installments", Tags = ["Installment Purchases"])]
        [ProducesResponseType(typeof(InstallmentPurchaseDetailResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<InstallmentPurchaseDetailResponseDto>> GetById([FromRoute] Guid id, CancellationToken ctx)
        {
            var result = await _getInstallmentPurchaseByIdUseCase.GetById(id, ctx);

            return Ok(result);
        }

        /// <summary> Updates an installment purchase </summary>
        /// <param name="id"> Installment Purchase Id </param>
        /// <param name="updateDto"> DTO with updated installment purchase details </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut("{id:guid}")]
        [SwaggerOperation(Summary = "Updates title, subcategory and observation", Tags = ["Installment Purchases"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody, Required] UpdateInstallmentPurchaseRequestDto updateDto, CancellationToken ctx)
        {
            await _updateInstallmentPurchaseUseCase.UpdateAsync(id, updateDto, ctx);
            return NoContent();
        }

        /// <summary> Deletes an installment purchase </summary>
        /// <param name="id"> Installment Purchase Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Deletes a purchase and its unpaid installments", Tags = ["Installment Purchases"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ctx)
        {
            await _deleteInstallmentPurchaseUseCase.DeleteInstallmentPurchase(id, ctx);
            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}