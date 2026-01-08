using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Presentation.Api.Responses;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing expense subcategories
    /// </summary>
    [ApiController]
    [Route("v1/subcategories")]
    public class SubCategoryController(ICreateSubcategoryUseCase createSubcategoryUseCase, IGetAllSubcategoriesUseCase getAllSubcategoriesUseCase, IUpdateSubcategoryUseCase updateSubcategoryUseCase, IDeleteSubcategoryUseCase deleteSubcategoryUseCase, IGetSubcategoryByCategoryUseCase getSubcategoryByCategoryUseCase) : ControllerBase
    {
        private readonly ICreateSubcategoryUseCase _subCategoryUseCase = createSubcategoryUseCase;
        private readonly IGetAllSubcategoriesUseCase _getAllUseCase = getAllSubcategoriesUseCase;
        private readonly IUpdateSubcategoryUseCase _updateUseCase = updateSubcategoryUseCase;
        private readonly IDeleteSubcategoryUseCase _deleteUseCase = deleteSubcategoryUseCase;
        private readonly IGetSubcategoryByCategoryUseCase _getSubcategoryByCategoryUseCase = getSubcategoryByCategoryUseCase;

        /// <summary> Create a new subcategory </summary>
        /// <param name="createSubcategoryDto"> DTO for creating a new subcategory </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new expense subcategory", Tags = ["Subcategories"])]
        [ProducesResponseType(typeof(SubcategoryResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<SubcategoryResponseDto>> Create([FromBody, Required] CreateSubCategoryRequestDto createSubcategoryDto, CancellationToken ctx)
        {
            var result = await _subCategoryUseCase.CreateSubcategory(createSubcategoryDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Get all subcategories </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Retrieves all expense subcategories", Tags = ["Subcategories"])]
        [ProducesResponseType(typeof(IEnumerable<SubcategoryResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<IEnumerable<SubcategoryResponseDto>>> GetAll(CancellationToken ctx)
        {
            var result = await _getAllUseCase.GetAllSubcategories(ctx);

            return Ok(result);
        }

        /// <summary> Update a subcategory </summary>
        /// <param name="id"> Subcategory Id </param>
        /// <param name="updateSubcategoryDto"> Subcategory data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut("{id:guid}")]
        [SwaggerOperation(Summary = "Updates subcategory information", Tags = ["Subcategories"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            await _updateUseCase.UpdateSubcategory(id, updateSubcategoryDto, ctx);

            return NoContent();
        }

        /// <summary> Delete a subcategory </summary>
        /// <param name="id"> Subcategory Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Deletes a subcategory by Id", Tags = ["Subcategories"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteUseCase.DeleteSubcategory(id, ctx);

            return NoContent();
        }

        /// <summary> Get subcategories by category </summary>
        /// <param name="categoryId"> Category Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("/v1/categories/{categoryId:guid}/subcategories")]
        [SwaggerOperation(Summary = "Retrieves all subcategories by category", Tags = ["Subcategories"])]
        [ProducesResponseType(typeof(IEnumerable<SubcategoryResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<IEnumerable<SubcategoryResponseDto>>> GetSubcategoriesByCategoryId(Guid categoryId, CancellationToken ctx)
        {
            var result = await _getSubcategoryByCategoryUseCase.GetSubcategoriesByCategoryId(categoryId, ctx);

            return Ok(result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}