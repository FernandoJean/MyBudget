using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBudget.Application.UseCases.Auth.Interfaces;
using MyBudget.Domain.Dtos.Auth;
using System.Net;

namespace MyBudget.Presentation.Api.Controllers
{
    /// <summary>
    /// Controller for auth
    /// </summary>
    [ApiController]
    [Route("v1/auth")]
    [AllowAnonymous]
    public sealed class AuthController(IAuthenticateUserUseCase authenticateUserUseCase) : ControllerBase
    {
        private readonly IAuthenticateUserUseCase _authenticateUserUseCase = authenticateUserUseCase;

        /// <summary> Authenticate User </summary>
        /// <param name="loginRequestDto"> DTO with user login </param>
        /// <param name="ctx"> Cancellation token </param>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto loginRequestDto, CancellationToken ctx)
        {
            var result = await _authenticateUserUseCase.Authenticate(loginRequestDto, ctx);

            return Ok(result);
        }
    }
}