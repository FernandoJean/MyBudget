using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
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
    public class SubCategoryController(ICreateSubcategoryUseCase createSubcategoryUseCase, IGetAllSubcategoriesUseCase getAllSubcategoriesUseCase, IUpdateSubcategoryUseCase updateSubcategoryUseCase, IDeleteSubcategoryUseCase deleteSubcategoryUseCase) : ControllerBase
    {
        private readonly ICreateSubcategoryUseCase _subCategoryUseCase = createSubcategoryUseCase;
        private readonly IGetAllSubcategoriesUseCase _getAllUseCase = getAllSubcategoriesUseCase;
        private readonly IUpdateSubcategoryUseCase _updateUseCase = updateSubcategoryUseCase;
        private readonly IDeleteSubcategoryUseCase _deleteUseCase = deleteSubcategoryUseCase;

        /// <summary> Create a new subcategory </summary>
        /// <param name="createSubcategoryDto"> DTO for creating a new subcategory </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new expense subcategory", Tags = ["Subcategories"])]
        [ProducesResponseType(typeof(SubcategoryResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Create([FromBody, Required] CreateSubCategoryRequestDto createSubcategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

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
        public async Task<IActionResult> GetAll(CancellationToken ctx)
        {
            var result = await _getAllUseCase.GetAllSubcategories(ctx);

            return Ok(result);
        }

        /// <summary> Update a subcategory </summary>
        /// <param name="id"> Subcategory Id </param>
        /// <param name="updateSubcategoryDto"> Subcategory data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Updates subcategory information", Tags = ["Subcategories"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _updateUseCase.UpdateSubcategory(id, updateSubcategoryDto, ctx);

            return NoContent();
        }

        /// <summary> Delete a subcategory </summary>
        /// <param name="id"> Subcategory Id </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Deletes a subcategory by Id", Tags = ["Subcategories"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteUseCase.DeleteSubcategory(id, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}