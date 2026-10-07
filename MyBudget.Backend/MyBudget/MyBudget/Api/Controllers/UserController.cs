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
    public class UserController(ICreateUserUseCase createUserUseCase, IUpdateUserProfileUseCase updateUserProfileUseCase, IGetUserProfileUseCase getUserProfileUseCase, IChangePasswordUseCase changePasswordUseCase, IUploadAvatarUseCase uploadAvatarUseCase, IGetAvatarUseCase getAvatarUseCase) : ControllerBase
    {
        private readonly ICreateUserUseCase _createUserUseCase = createUserUseCase;
        private readonly IUpdateUserProfileUseCase _updateUserProfileUseCase = updateUserProfileUseCase;
        private readonly IGetUserProfileUseCase _getUserProfileUseCase = getUserProfileUseCase;
        private readonly IChangePasswordUseCase _changePasswordUseCase = changePasswordUseCase;
        private readonly IUploadAvatarUseCase _uploadAvatarUseCase = uploadAvatarUseCase;
        private readonly IGetAvatarUseCase _getAvatarUseCase = getAvatarUseCase;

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

        /// <summary> Retrieves the profile of the user logged into the system. </summary>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("me")]
        [Authorize]
        [SwaggerOperation(Summary = "Get user logged profile", Tags = ["Users"])]
        [ProducesResponseType(typeof(UserProfileResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetProfile(CancellationToken ctx)
        {
            var result = await _getUserProfileUseCase.GetUserProfile(ctx);
            return Ok(result);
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

        /// <summary> Change password of currently logged user </summary>
        /// <param name="changePasswordDto"> DTO with current and new password </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPatch("me/password")]
        [Authorize]
        [SwaggerOperation(Summary = "Change password of currently logged user", Tags = ["Users"])]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> ChangePassword([FromBody, Required] ChangePasswordRequestDto changePasswordDto, CancellationToken ctx)
        {
            await _changePasswordUseCase.ChangePassword(changePasswordDto, ctx);
            return NoContent();
        }

        /// <summary> Upload or update profile picture of currently logged user </summary>
        /// <param name="file"> Image file (JPG, PNG, WEBP) </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost("me/avatar")]
        [Authorize]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(Summary = "Upload profile picture for logged user", Tags = ["Users"])]
        [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> UploadAvatar([Required] IFormFile file, CancellationToken ctx)
        {
            using var stream = file.OpenReadStream();

            var avatarUrl = await _uploadAvatarUseCase.UploadAvatarAsync(stream, file.FileName, file.Length, ctx);

            return Ok(new { avatarUrl });
        }

        /// <summary> Get user avatar image by user ID </summary>
        /// <param name="id"> User ID </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpGet("{id:guid}/avatar")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Get user avatar image", Tags = ["Users"])]
        [ProducesResponseType(typeof(FileResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAvatar([FromRoute] Guid id, CancellationToken ctx)
        {
            var result = await _getAvatarUseCase.GetAvatarAsync(id, ctx);

            if (result == null)
            {
                return NotFound();
            }

            return File(result.Stream, result.ContentType);
        }

        private Uri BaseAddress => new($"https://{Request.Host}{Request.PathBase}");
    }
}