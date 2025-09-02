namespace MyBudget.Presentation.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Domain.Dtos.Category;
    using MyBudget.Domain.Dtos.Income;
    using MyBudget.Domain.Interfaces.UseCases;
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

        /// <summary> Excluir categoria </summary>
        /// <param name="categoryUseCase"> UseCase responsável por gerenciar as categorias </param>
        /// <param name="id"> Id da categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Exclui categoria por Id", Tags = ["Categorias"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromServices] ICategoryUseCase categoryUseCase, [FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await categoryUseCase.Delete(id, ctx);

            return NoContent();
        }

        /// <summary> Atualizar categoria </summary>
        /// <param name="categoryUseCase"> UseCase responsável por gerenciar as categorias </param>
        /// <param name="id"> Id da categoria </param>
        /// <param name="updateCategoryDto"> Categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Atualiza informações da categoria", Tags = ["Categorias"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Put([FromServices] ICategoryUseCase categoryUseCase, [FromRoute, Required] Guid id, [FromBody] UpdateCategoryDto updateCategoryDto, CancellationToken ctx)
        {
            await categoryUseCase.Put(id, updateCategoryDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}