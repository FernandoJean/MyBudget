namespace MyBudget.Presentation.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Application.UseCases.Subcategories.Interfaces;
    using MyBudget.Domain.Dtos.Subcategory;
    using MyBudget.Domain.Entities;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento de subcategorias de custos
    /// </summary>
    [ApiController]
    [Route("v1/subcategories")]
    public class SubCategoryController(ICreateSubcategoryUseCase createSubcategoryUseCase, IGetAllSubcategoriesUseCase getAllSubcategoriesUseCase, IUpdateSubcategoryUseCase updateSubcategoryUseCase, IDeleteSubcategoryUseCase deleteSubcategoryUseCase) : ControllerBase
    {
        private readonly ICreateSubcategoryUseCase _subCategoryUseCase = createSubcategoryUseCase;
        private readonly IGetAllSubcategoriesUseCase _getAllUseCase = getAllSubcategoriesUseCase;
        private readonly IUpdateSubcategoryUseCase _updateUseCase = updateSubcategoryUseCase;
        private readonly IDeleteSubcategoryUseCase _deleteUseCase = deleteSubcategoryUseCase;

        /// <summary> Inserir Subcategoria </summary>
        /// <param name="createSubcategoryDto"> DTO de criação de sub categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova subcategoria de despesa", Tags = ["Subcategorias"])]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Created)]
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

        /// <summary> Obter todas as Subcategorias </summary>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Lista todas as subcategorias de despesa", Tags = ["Subcategorias"])]
        [ProducesResponseType(typeof(IEnumerable<SubCategory>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll(CancellationToken ctx)
        {
            var result = await _getAllUseCase.GetAllSubcategories(ctx);

            return Ok(result);
        }

        /// <summary> Atualizar subcategoria </summary>
        /// <param name="id"> Id da subcategoria </param>
        /// <param name="updateSubcategoryDto"> Subategoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Atualiza informações da subcategoria", Tags = ["Subcategorias"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            await _updateUseCase.UpdateSubcategory(id, updateSubcategoryDto, ctx);

            return NoContent();
        }

        /// <summary> Excluir subcategoria </summary>
        /// <param name="id"> Id da subcategoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Exclui subcategoria por Id", Tags = ["Subcategorias"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteUseCase.DeleteSubcategory(id, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}