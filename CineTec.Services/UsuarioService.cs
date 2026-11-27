using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public Task<(bool Success, string Message, object? Data)> RegisterAsync(UsuarioDto dto)
        {
            return _usuarioRepository.RegisterAsync(dto);
        }

        public Task<(bool Success, string Message, object? Data)> LoginAsync(LoginDto dto)
        {
            return _usuarioRepository.LoginAsync(dto);
        }
    }
}