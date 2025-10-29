using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TSoftErpDemo.Services
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        private readonly Dictionary<string, (string password, string role)> _users = new()
        {
            { "admin", ("admin123", "Admin") },
            { "user", ("user123", "User") },
            { "manager", ("manager123", "Manager") }
        };

        public AuthService(IConfiguration configuration, ILogger<AuthService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public (bool success, string? token, string? message) Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return (false, null, "Kullanıcı adı ve şifre gereklidir");
            }

            if (!_users.TryGetValue(username, out var userInfo))
            {
                return (false, null, "Kullanıcı bulunamadı");
            }

            if (userInfo.password != password)
            {
                return (false, null, "Şifre yanlış");
            }

            var token = GenerateJwtToken(username, userInfo.role);
            return (true, token, "Giriş başarılı");
        }

        private string GenerateJwtToken(string username, string role)
        {
            var jwtSecret = _configuration["Jwt:Secret"] ?? "YOUR_SUPER_SECRET_KEY_MINIMUM_32_CHARACTERS_LONG";
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "TSoftERP";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "TSoftERP-Users";
            var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480");

            var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
