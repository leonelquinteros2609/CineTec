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
    /// <summary>
    /// Endpoints de autenticación y registro de usuarios (CU-01 y CU-02).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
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

        /// <summary>
        /// CU-01: Registra un nuevo usuario en el sistema (rol «Cliente» por defecto).
        /// </summary>
        /// <remarks>
        /// Verifica que el correo electrónico no esté previamente registrado (RN-01).
        /// Si no se especifica rol (o es nulo/vacío), asigna automáticamente «Cliente» (RN-02).
        /// </remarks>
        /// <param name="registerDto">Datos del usuario a registrar.</param>
        /// <response code="200">Usuario registrado correctamente.</response>
        /// <response code="400">Datos inválidos o el correo electrónico ya se encuentra registrado.</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<UsuarioAuthDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
            [FromBody] UsuarioDto registerDto)
        {
            var result = await _usuarioService.RegisterAsync(registerDto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new ApiResponse<UsuarioAuthDto>(result.Data!));
        }

        /// <summary>
        /// CU-02: Inicia sesión con correo y contraseña y emite un token JWT.
        /// </summary>
        /// <remarks>
        /// Valida las credenciales contra la base de datos (RN-03) utilizando PBKDF2 y genera un token Bearer válido por 2 horas.
        /// </remarks>
        /// <param name="loginDto">Credenciales de acceso.</param>
        /// <response code="200">Inicio de sesión exitoso; devuelve token JWT y datos del usuario.</response>
        /// <response code="401">Credenciales inválidas.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
