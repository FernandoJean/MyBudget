namespace MyBudget.Presentation.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using MyBudget.Application.UseCases.Categories.Interfaces;
    using MyBudget.Domain.Dtos.Category;
    using MyBudget.Domain.Dtos.Income;
    using Swashbuckle.AspNetCore.Annotations;
    using System.ComponentModel.DataAnnotations;
    using System.Net;

    /// <summary>
    /// Controller para o gerênciamento de categorias de custos
    /// </summary>
    [ApiController]
    [Route("v1/categories")]
    public class CategoryController(ICreateCategoryUseCase createCategoryUseCase, IDeleteCategoryUseCase deleteCategoryUseCase, IGetAllCategoriesUseCase getAllCategoriesUseCase, IUpdateCategoryUseCase updateCategoryUseCase) : ControllerBase
    {
        private readonly ICreateCategoryUseCase _createCategoryUseCase = createCategoryUseCase;
        private readonly IDeleteCategoryUseCase _deleteCategoryUseCase = deleteCategoryUseCase;
        private readonly IGetAllCategoriesUseCase _getAllCategoriesUseCase = getAllCategoriesUseCase;
        private readonly IUpdateCategoryUseCase _updateCategoryUseCase = updateCategoryUseCase;


        /// <summary> Inserir Categoria </summary>
        /// <param name="createCategoryDto"> DTO de criação de categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova categoria de despesa", Tags = ["Categorias"])]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Created)]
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

        /// <summary> Consulta todas as categorias </summary>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpGet]
        [SwaggerOperation(Summary = "Consulta todas as categorias", Tags = ["Categorias"])]
        [ProducesResponseType(typeof(IEnumerable<IncomeResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAll(CancellationToken ctx)
        {
            var result = await _getAllCategoriesUseCase.GetAllCategories(ctx);

            return Ok(result);
        }

        /// <summary> Excluir categoria </summary>
        /// <param name="id"> Id da categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Exclui categoria por Id", Tags = ["Categorias"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute, Required] Guid id, CancellationToken ctx)
        {
            await _deleteCategoryUseCase.DeleteCategory(id, ctx);

            return NoContent();
        }

        /// <summary> Atualizar categoria </summary>
        /// <param name="id"> Id da categoria </param>
        /// <param name="updateCategoryDto"> Categoria </param>
        /// <param name="ctx"> Token de cancelamento </param>
        [HttpPut]
        [Route("{id}")]
        [SwaggerOperation(Summary = "Atualiza informações da categoria", Tags = ["Categorias"])]
        [ProducesResponseType(204)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute, Required] Guid id, [FromBody] UpdateCategoryDto updateCategoryDto, CancellationToken ctx)
        {
            await _updateCategoryUseCase.UpdateCategory(id, updateCategoryDto, ctx);

            return NoContent();
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}