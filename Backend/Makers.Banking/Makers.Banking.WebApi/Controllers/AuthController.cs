using Makers.Banking.Application.Interfaces;
using Makers.Banking.Domain.Entities;
using Makers.Banking.WebApi.Dto;
using Makers.Banking.WebApi.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Makers.Banking.WebApi.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly JwtOptions _jwt;

        public AuthController(IAuthService authService, IOptions<JwtOptions> jwtOptions)
        {
            _authService = authService;
            _jwt = jwtOptions.Value;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult> Register([FromBody] LoginDto request)
        {
            var exists = await _authService.ValidateUserCredentialsAsync(request.Username, request.Password);
            if (exists != null) return BadRequest("El usuario ya existe");
            var user = await _authService.RegisterAsync(request.Username, request.Password);
            var token = GenerateJwt(user);
            return Ok(new { token, user = new { id = user.Id, username = user.Username, role = user.Role } });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult> Login([FromBody] LoginDto request)
        {
            var user = await _authService.ValidateUserCredentialsAsync(request.Username, request.Password);
            if (user is null) return Unauthorized("Credenciales inválidas");
            var token = GenerateJwt(user);
            return Ok(new { token, user = new { id = user.Id, username = user.Username, role = user.Role } });
        }

        private string GenerateJwt(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
