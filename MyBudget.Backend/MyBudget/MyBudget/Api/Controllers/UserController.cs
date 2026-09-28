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
    public class UserController(ICreateUserUseCase createUserUseCase, IUpdateUserProfileUseCase updateUserProfileUseCase) : ControllerBase
    {
        private readonly ICreateUserUseCase _createUserUseCase = createUserUseCase;
        private readonly IUpdateUserProfileUseCase _updateUserProfileUseCase = updateUserProfileUseCase;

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

        /// <summary> Update authenticated user profile </summary>
        /// <param name="updateDto"> DTO with user profile update data </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPatch("me")]
        [Authorize]
        [SwaggerOperation(Summary = "Updates profile of currently logged user", Tags = ["Users"])]
        [ProducesResponseType(typeof(UserProfileResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<ActionResult<UserProfileResponseDto>> UpdateProfile([FromBody, Required] UpdateUserProfileRequestDto updateDto, CancellationToken ctx)
        {
            var result = await _updateUserProfileUseCase.UpdateUserProfile(updateDto, ctx);

            return Ok(result);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}