
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using CineTec.Api.Responses;

namespace CineTec.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IConfiguration _configuration;

        public AuthController(
            IUsuarioService usuarioService,
            IConfiguration configuration)
        {
            _usuarioService = usuarioService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] UsuarioDto registerDto)
        {
            var result = await _usuarioService.RegisterAsync(registerDto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new ApiResponse<UsuarioAuthDto>(result.Data!));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto loginDto)
        {
            var result = await _usuarioService.LoginAsync(loginDto);

            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            var usuario = result.Data!;

            string token = GenerateToken(usuario);

            var response = new AuthResponseDto
            {
                Token = token,
                Usuario = usuario
            };

            return Ok(new ApiResponse<AuthResponseDto>(response));
        }

        private string GenerateToken(UsuarioAuthDto usuario)
        {
            var secretKey =
                _configuration["Authentication:SecretKey"]
                ?? throw new InvalidOperationException(
                    "No está configurada la clave JWT.");

            var issuer = _configuration["Authentication:Issuer"];
            var audience = _configuration["Authentication:Audience"];

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()),

                new Claim(ClaimTypes.Name, usuario.Nombre),

                new Claim(ClaimTypes.Email, usuario.Correo),

                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var jwt = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
