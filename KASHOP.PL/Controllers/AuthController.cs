using KASHOP.BLL;
using KASHOP.BLL.Common;
using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Responses;
using KASHOP.PL.Extenstions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private const string RefreshTokenCookies = "refreshToken";
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
      
        [HttpPost("register")]
        public async Task<IActionResult> Create(RegisterRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _authService.RegisterAsync(request);

            return result.IsSuccess ? Ok() : result.ToErrorResponse();

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _authService.LoginAsync(request);
            if (!result.IsSuccess) return result.ToErrorResponse();
            var tokens = result.Data;

            setRefreshTokenCookies(tokens.RefreshToken,tokens.RefreshTokenExpiresAt);
            return Ok(new LoginResponses { Token = tokens.AccessToken });
            return result.IsSuccess ? Ok() : result.ToErrorResponse();
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId , [FromQuery] string token )
        {
            var result = await _authService.ConfirmEmailAsync(userId,token);

            return result.IsSuccess ? Ok() : result.ToErrorResponse();
        }
       
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies[RefreshTokenCookies];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new {errors = new[] {"refresh token is missing"}});
            }
            var result = await _authService.RefreshAsync(refreshToken);
            if (!result.IsSuccess) return result.ToErrorResponse();
            return Ok(new LoginResponses { Token = result.Data});
        }
        
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies[RefreshTokenCookies];
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _authService.LogoutAsync(refreshToken);
            }
            DeleteRefreshTokenCookies();

            return NoContent();
        }

        private void setRefreshTokenCookies(string refreshToken , DateTime expriseAt )
        {

            var cookiesOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expriseAt,
                Path = "/api/auth"
            };
            Response.Cookies.Append(RefreshTokenCookies, refreshToken, cookiesOptions);
        }

        private void DeleteRefreshTokenCookies()
        {

            var cookiesOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth"
            };
            Response.Cookies.Delete(RefreshTokenCookies, cookiesOptions);
        }




    }

}
