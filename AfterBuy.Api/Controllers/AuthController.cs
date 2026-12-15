using AfterBuy.Api.Responses;
using AfterBuy.Api.Responses.ExceptionResponses;
using AfterBuy.App.DTOs.Input.Auth;
using AfterBuy.App.DTOs.Output;
using AfterBuy.App.Exceptions;
using AfterBuy.App.Services.AuthService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AfterBuy.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authSrvc)
        {
            _authService = authSrvc;
        }
        [HttpPost("register")]
        // [ProducesResponseType(typeof(ApiResponse<RegisterOutputDTO>), 200)]
        [ProducesResponseType(typeof(Created), 201)]
        [ProducesResponseType(typeof(BadRequestExcResponse), 400)]
        [ProducesResponseType(typeof(ConflictExcResponse), 409)]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromQuery]RegisterDTO registerDTO)
        {
            await _authService.Register(registerDTO);
            return Created();
            //return Ok(ApiResponse<RegisterOutputDTO>.Ok(result));
        }
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginOutputDTO>), 200)]
        [ProducesResponseType(typeof(ForbiddenExcResponse), 403)]
        [ProducesResponseType(typeof(UnauthorizedExcResponse), 401)]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromQuery]LoginDTO loginDTO)
        {
            var result = await _authService.Login(loginDTO);
            return Ok(ApiResponse<LoginOutputDTO>.Ok(result));
        }
       
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(ApiResponse<LoginOutputDTO>), 200)]
        [ProducesResponseType(typeof(ForbiddenExcResponse), 403)]
        [ProducesResponseType(typeof(UnauthorizedExcResponse), 401)]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            var result = await _authService.Refresh(refreshToken);
            return Ok(ApiResponse<LoginOutputDTO>.Ok(result));
        }
        [HttpPost("logout")]
        //[ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(NoContent), 204)]
        [AllowAnonymous]
        public async Task<IActionResult> Logout(string refreshToken)
        {
            await _authService.Logout(refreshToken);
            return NoContent();
            //return Ok(ApiResponse<bool>.Ok(result));
        }
    }
}
