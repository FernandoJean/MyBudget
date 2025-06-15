namespace MyBudget.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Core.Dtos.Subcategory;
    using MyBudget.Core.Entities;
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

        /// <summary> Inserir Subcategoria </summary>
        /// <param name="subCategoryUseCase"> UseCase responsável por gerenciar as subcategorias de custos </param>
        /// <param name="createSubcategoryDto"> DTO de criação de sub categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova subcategoria de despesa", Tags = ["Subcategorias"])]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Post([FromServices] ISubCategoryUseCase subCategoryUseCase, [FromBody, Required] CreateSubCategoryRequestDto createSubcategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await subCategoryUseCase.Post(createSubcategoryDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Obter todas as Subcategorias </summary>
        /// <param name="subCategoryUseCase"> UseCase responsável por gerenciar as subcategorias de custos </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Lista todas as subcategorias de despesa", Tags = ["Subcategorias"])]
        [ProducesResponseType(typeof(IEnumerable<SubCategory>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll([FromServices] ISubCategoryUseCase subCategoryUseCase, CancellationToken ctx)
        {
            var result = await subCategoryUseCase.GetAll(ctx);

            return Ok(result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}
