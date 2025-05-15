namespace MyBudget.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Interfaces.UseCases;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento de subcategorias de custos
    /// </summary>
    [ApiController]
    [Route("v1/sub-category")]
    public class SubCategoryController : ControllerBase
    {
        /// <summary>
        ///  Construtor do Controller SubCategory
        /// </summary>
        public SubCategoryController()
        {
        }

        /// <summary> Inserir Sub Categoria </summary>
        /// <param name="subCategoryUseCase"> UseCase responsável por gerenciar as subcategorias de custos </param>
        /// <param name="createSubcategoryDto"> DTO de criação de sub categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova subcategoria de despesa", Tags = ["Subcategorias"])]
        [ProducesResponseType(typeof(string), 201)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Post([FromServices] ISubCategoryUseCase subCategoryUseCase, [FromBody, Required] CreateSubCategoryDto createSubcategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await subCategoryUseCase.Post(createSubcategoryDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}
