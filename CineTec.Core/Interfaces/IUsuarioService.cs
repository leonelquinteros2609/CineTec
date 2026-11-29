
using CineTec.Core.DTOs;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IUsuarioService
    {
        Task<(bool Success, string Message, UsuarioAuthDto? Data)>
            RegisterAsync(UsuarioDto dto);

        Task<(bool Success, string Message, UsuarioAuthDto? Data)>
            LoginAsync(LoginDto dto);
    }
}
