using ERMS.Core.DTOs;
using ERMS.Core.DTOs.Auth;
using ERMS.Core.DTOs.ExpenseRequest;
using ERMS.Core.Interfaces.Services;
using ERMS.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;


namespace ERMS.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController :  ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            return Ok(result);
        }

        // POST: api/auth/refresh
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto.RefreshToken);
            return Ok(result);
        }


        // POST: api/auth/logout
        
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutDto dto)
        {
            await _authService.LogoutAsync(dto.RefreshToken);
            return NoContent();
        }


    }
}
