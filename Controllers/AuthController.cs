using AdornersERP.Models;
using AdornersERP.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdornersERP.Controllers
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

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authService.LoginAsync(request);
            if (result == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            // Set cookie for MVC views if needed, or just return JSON for frontend JS to handle
            // For Hybrid approach:
            Response.Cookies.Append("AuthToken", result.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true, 
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return Ok(result);
        }

        [HttpPost("seed")]
        public async Task<IActionResult> SeedAdmin()
        {
            await _authService.RegisterAdminIfNotExists();
            return Ok(new { message = "Seeded admin if not exists" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AuthToken");
            return Ok(new { message = "Logged out successfully" });
        }
    }
}
