using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Dtos.User;
using MyBudget.Presentation.Api.Responses;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for managing users
    /// </summary>
    [ApiController]
    [Route("v1/users")]
    [AllowAnonymous]
    public class UserController(ICreateUserUseCase createUserUseCase) : ControllerBase
    {
        private readonly ICreateUserUseCase _createUserUseCase = createUserUseCase;

        /// <summary> Create a new user </summary>
        /// <param name="createUserDto"> DTO with user creation data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new user", Tags = ["Users"])]
        [ProducesResponseType(typeof(UserResponseDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<UserResponseDto>> Create([FromBody, Required] CreateUserRequestDto createUserDto, CancellationToken ctx)
        {
            var result = await _createUserUseCase.CreateUser(createUserDto, ctx);

            var uri = new Uri($"{BaseAddress}/v1");

            return Created(uri, result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}