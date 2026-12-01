using AutoMapper;
using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Exceptions;
using CineTec.Core.Interfaces;
using CineTec.Services.Validators;
using FluentValidation;
using System.Net;

namespace CineTec.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordService _passwordService;
        private readonly IMapper _mapper;
        private readonly IValidator<UsuarioDto> _usuarioValidator;
        private readonly IValidator<LoginDto> _loginValidator;

        public UsuarioService(
            IUnitOfWork unitOfWork,
            IPasswordService passwordService,
            IMapper mapper,
            IValidator<UsuarioDto> usuarioValidator,
            IValidator<LoginDto> loginValidator)
        {
            _unitOfWork = unitOfWork;
            _passwordService = passwordService;
            _mapper = mapper;
            _usuarioValidator = usuarioValidator;
            _loginValidator = loginValidator;
        }

        public async Task<UsuarioAuthDto> RegisterAsync(UsuarioDto dto)
        {
            await _usuarioValidator.EnsureValidAsync(dto);

            string correo = dto.Correo.Trim().ToLowerInvariant();

            var existe = await _unitOfWork.UsuarioRepository
                .GetByCorreoAsync(correo);

            if (existe != null)
            {
                throw new BusinessException("El correo electrónico ya se encuentra registrado.", HttpStatusCode.BadRequest);
            }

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
                FechaCreacion = DateTime.UtcNow
            };

            await _unitOfWork.UsuarioRepository.Add(usuario);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<UsuarioAuthDto>(usuario);
        }

        public async Task<UsuarioAuthDto> LoginAsync(LoginDto dto)
        {
            await _loginValidator.EnsureValidAsync(dto);

            string correo = dto.Correo.Trim().ToLowerInvariant();

            var usuario = await _unitOfWork.UsuarioRepository
                .GetByCorreoAsync(correo);

            if (usuario == null ||
                !_passwordService.Check(usuario.PasswordHash, dto.Password))
            {
                throw new BusinessException("Credenciales inválidas.", HttpStatusCode.Unauthorized);
            }

            // Migra contraseñas semilla en texto plano a PBKDF2 en el primer inicio de sesión
            if (usuario.PasswordHash.Split('.').Length != 3)
            {
                usuario.PasswordHash = _passwordService.Hash(dto.Password);
                _unitOfWork.UsuarioRepository.Update(usuario);
                await _unitOfWork.SaveChangesAsync();
            }

            return _mapper.Map<UsuarioAuthDto>(usuario);
        }
    }
}
