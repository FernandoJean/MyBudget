using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Domain.Dtos.PaymentCard;
using MyBudget.Presentation.Api.Responses;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing payment cards
    /// </summary>
    [ApiController]
    [Route("v1/payment-cards")]
    public class PaymentCardsController(ICreatePaymentCardUseCase createPaymentCardUseCase, IGetAllPaymentCardsUseCase getAllPaymentCardsUseCase, IGetPaymentCardByIdUseCase getPaymentCardByIdUseCase, IUpdatePaymentCardUseCase updatePaymentCardUseCase, IDeletePaymentCardUseCase deletePaymentCardUseCase) : ControllerBase
    {
        private readonly ICreatePaymentCardUseCase _createPaymentCardUseCase = createPaymentCardUseCase;
        private readonly IGetAllPaymentCardsUseCase _getAllPaymentCardsUseCase = getAllPaymentCardsUseCase;
        private readonly IGetPaymentCardByIdUseCase _getPaymentCardByIdUseCase = getPaymentCardByIdUseCase;
        private readonly IUpdatePaymentCardUseCase _updatePaymentCardUseCase = updatePaymentCardUseCase;
        private readonly IDeletePaymentCardUseCase _deletePaymentCardUseCase = deletePaymentCardUseCase;

        /// <summary> Create a new payment card </summary>
        /// <param name="createPaymentCardDto"> DTO with payment card creation data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new payment card", Tags = ["Payment Cards"])]
        [ProducesResponseType(typeof(CreatePaymentCardResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<CreatePaymentCardResponseDto>> Create([FromBody, Required] CreatePaymentCardRequestDto createPaymentCardDto, CancellationToken ctx)
        {
            var result = await _createPaymentCardUseCase.CreatePaymentCard(createPaymentCardDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1/payment-cards");

            return Created(uri, result);
        }

        /// <summary> Retrieves all payment cards </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all payment cards", Tags = ["Payment Cards"])]
        [ProducesResponseType(typeof(IEnumerable<PaymentCardResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<IEnumerable<PaymentCardResponseDto>>> GetAll(CancellationToken ctx)
        {
            var result = await _getAllPaymentCardsUseCase.GetAllPaymentCardsAsync(ctx);

            return Ok(result);
        }

        /// <summary> Retrieves a payment card by Id </summary>
        /// <param name="id"> Payment Card Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Retrieves a payment card by Id", Tags = ["Payment Cards"])]
        [ProducesResponseType(typeof(PaymentCardResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<PaymentCardResponseDto>> GetById([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            var result = await _getPaymentCardByIdUseCase.GetPaymentCardById(id, ctx);

            return Ok(result);
        }

        /// <summary> Updates payment card information </summary>
        /// <param name="id"> Payment Card Id </param>
        /// <param name="updatePaymentCardDto"> Update payment card data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut("{id:guid}")]
        [SwaggerOperation(Summary = "Updates payment card information", Tags = ["Payment Cards"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody, Required] UpdatePaymentCardRequestDto updatePaymentCardDto, CancellationToken ctx)
        {
            await _updatePaymentCardUseCase.UpdatePaymentCard(id, updatePaymentCardDto, ctx);

            return NoContent();
        }

        /// <summary> Deletes a payment card by Id </summary>
        /// <param name="id"> Payment Card Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Deletes a payment card by Id", Tags = ["Payment Cards"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deletePaymentCardUseCase.DeletePaymentCard(id, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}