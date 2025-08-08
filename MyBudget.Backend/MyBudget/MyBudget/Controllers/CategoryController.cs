namespace MyBudget.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Dtos.Category;
    using MyBudget.Core.Dtos.Income;
    using MyBudget.Core.Enums;
    using MyBudget.Core.Interfaces.UseCases;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento de categorias de custos
    /// </summary>
    [ApiController]
    [Route("v1/categories")]
    public class CategoryController : ControllerBase
    {
        /// <summary>
        ///  Construtor do Controller Category
        /// </summary>
        public CategoryController()
        {
        }

        /// <summary> Inserir Categoria </summary>
        /// <param name="categoryUseCase"> UseCase responsável por gerenciar as categorias de custos </param>
        /// <param name="createCategoryDto"> DTO de criação de categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova categoria de despesa", Tags = ["Categorias"])]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Post([FromServices] ICategoryUseCase categoryUseCase, [FromBody, Required] CreateCategoryRequestDto createCategoryDto, CancellationToken ctx)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await categoryUseCase.Post(createCategoryDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        /// <summary> Consulta todas as categorias </summary>
        /// <param name="categoryUseCase"> UseCase responsável por gerenciar as categorias </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Consulta todas as categorias", Tags = ["Categorias"])]
        [ProducesResponseType(typeof(IEnumerable<IncomeResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll([FromServices] ICategoryUseCase categoryUseCase, CancellationToken ctx)
        {
            var result = await categoryUseCase.GetAll(ctx);

            return Ok(result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}
