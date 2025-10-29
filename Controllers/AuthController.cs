using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TSoftErpDemo.Services;

namespace TSoftErpDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { message = "Kullanıcı adı ve şifre gereklidir" });
                }

                var (success, token, message) = _authService.Login(request.Username, request.Password);

                if (success && token != null)
                {
                    Response.Cookies.Append("AuthToken", token, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = false,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddHours(8)
                    });

                    return Ok(new
                    {
                        success = true,
                        message = "Giriş başarılı",
                        token = token,
                        username = request.Username
                    });
                }

                return Unauthorized(new { success = false, message = message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login hatası");
                return StatusCode(500, new { message = "Sunucu hatası", error = ex.Message });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AuthToken");
            return Ok(new { message = "Çıkış başarılı" });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var username = User.Identity?.Name;
            var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;

            return Ok(new
            {
                username = username,
                role = role,
                isAuthenticated = User.Identity?.IsAuthenticated ?? false
            });
        }

        [HttpGet("demo-users")]
        [AllowAnonymous]
        public IActionResult GetDemoUsers()
        {
            return Ok(new
            {
                message = "Demo kullanıcılar",
                users = new[]
                {
                    new { username = "admin", password = "admin123", role = "Admin" },
                    new { username = "manager", password = "manager123", role = "Manager" },
                    new { username = "user", password = "user123", role = "User" }
                }
            });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
