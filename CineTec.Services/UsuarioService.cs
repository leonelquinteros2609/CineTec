
using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using FluentValidation;
using System.Linq;

namespace CineTec.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordService _passwordService;
        private readonly IValidator<UsuarioDto> _usuarioValidator;

        public UsuarioService(
            IUnitOfWork unitOfWork,
            IPasswordService passwordService,
            IValidator<UsuarioDto> usuarioValidator)
        {
            _unitOfWork = unitOfWork;
            _passwordService = passwordService;
            _usuarioValidator = usuarioValidator;
        }

        public async Task<(bool Success, string Message, UsuarioAuthDto? Data)>
            RegisterAsync(UsuarioDto dto)
        {
            var validationResult =
                await _usuarioValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errores = string.Join(" ",
                    validationResult.Errors.Select(x => x.ErrorMessage));

                return (false, errores, null);
            }

            string correo = dto.Correo.Trim().ToLowerInvariant();

            var existe = await _unitOfWork.UsuarioRepository
                .GetByCorreoAsync(correo);

            if (existe != null)
                return (false, "El correo electrónico ya se encuentra registrado", null);

            var rol = string.IsNullOrWhiteSpace(dto.Rol) ? "Cliente" : dto.Rol.Trim();
            if (rol != "Cliente" && rol != "Administrador" && rol != "Taquillero")
            {
                rol = "Cliente";
            }

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Correo = correo,
                PasswordHash = _passwordService.Hash(dto.Password),
                Rol = rol,
                FechaCreacion = DateTime.Now
            };

            await _unitOfWork.UsuarioRepository.Add(usuario);
            await _unitOfWork.SaveChangesAsync();

            return (true, "Usuario registrado exitosamente.",
                CrearUsuarioDto(usuario));
        }

        public async Task<(bool Success, string Message, UsuarioAuthDto? Data)>
            LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Correo) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return (false,
                    "Correo y contraseña son obligatorios.", null);
            }

            string correo = dto.Correo.Trim().ToLowerInvariant();

            var usuario = await _unitOfWork.UsuarioRepository
                .GetByCorreoAsync(correo);

            if (usuario == null ||
                !_passwordService.Check(usuario.PasswordHash, dto.Password))
            {
                return (false, "Credenciales inválidas.", null);
            }

           
            if (usuario.PasswordHash.Split('.').Length != 3)
            {
                usuario.PasswordHash =
                    _passwordService.Hash(dto.Password);

                _unitOfWork.UsuarioRepository.Update(usuario);

                await _unitOfWork.SaveChangesAsync();
            }

            return (true, "Inicio de sesión exitoso.",
                CrearUsuarioDto(usuario));
        }

        private static UsuarioAuthDto CrearUsuarioDto(Usuario usuario)
        {
            return new UsuarioAuthDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                Rol = usuario.Rol
            };
        }
    }
}
