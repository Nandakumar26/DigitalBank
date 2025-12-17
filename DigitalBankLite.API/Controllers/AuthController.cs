using DigitalBankLite.API.DTOs;
using DigitalBankLite.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBankLite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }
            return Ok(new { message = result.Message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (!result.Success)
            {
                // In a real app, distinguish 401 vs 404 vs 400
                return StatusCode(401, new { message = result.Message });
            }
            return Ok(result.Response);
        }

        [HttpGet("debug")]
        public async Task<IActionResult> DebugUsers()
        {
            var users = await _authService.DebugUsersAsync();
            return Ok(users);
        }

        [HttpGet("reset-admin-password")]
        public async Task<IActionResult> ResetAdminPassword()
        {
            await _authService.ResetAdminPasswordAsync();
            return Ok(new { message = "Password for myadmin@bank.com reset to 'Admin@123'" });
        }
    }
}
