using APIAutenticacao.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIAutenticacao.Service
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly UserService _userService = new UserService();

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string? Autenticar(LoginModel login)
        {
            var user = _userService.GetUser(login.Username, login.Password);
            if (user == null)
                return null;

            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JwtSettings:Secret not configured."));

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
