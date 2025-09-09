using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Presentation.Api.Responses;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing expense categories
    /// </summary>
    [ApiController]
    [Route("v1/categories")]
    public class CategoryController(ICreateCategoryUseCase createCategoryUseCase, IDeleteCategoryUseCase deleteCategoryUseCase, IGetAllCategoriesUseCase getAllCategoriesUseCase, IUpdateCategoryUseCase updateCategoryUseCase) : ControllerBase
    {
        private readonly ICreateCategoryUseCase _createCategoryUseCase = createCategoryUseCase;
        private readonly IDeleteCategoryUseCase _deleteCategoryUseCase = deleteCategoryUseCase;
        private readonly IGetAllCategoriesUseCase _getAllCategoriesUseCase = getAllCategoriesUseCase;
        private readonly IUpdateCategoryUseCase _updateCategoryUseCase = updateCategoryUseCase;

        /// <summary> Create a new category </summary>
        /// <param name="createCategoryDto"> DTO with category creation data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new expense category", Tags = ["Categories"])]
        [ProducesResponseType(typeof(CategoryResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Create([FromBody, Required] CreateCategoryRequestDto createCategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _createCategoryUseCase.CreateCategory(createCategoryDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Get all categories </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all categories", Tags = ["Categories"])]
        [ProducesResponseType(typeof(IEnumerable<IncomeResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll(CancellationToken ctx)
        {
            var result = await _getAllCategoriesUseCase.GetAllCategories(ctx);

            return Ok(result);
        }

        /// <summary> Delete category by Id </summary>
        /// <param name="id"> Category Id </param>
        /// <param name="ctx"> Cancellation Token </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Deletes a category by Id", Tags = ["Categories"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteCategoryUseCase.DeleteCategory(id, ctx);

            return NoContent();
        }

        /// <summary> Update category information </summary>
        /// <param name="id"> Category Id </param>
        /// <param name="updateCategoryDto"> Updated category data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Updates category information", Tags = ["Categories"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _updateCategoryUseCase.UpdateCategory(id, updateCategoryDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}