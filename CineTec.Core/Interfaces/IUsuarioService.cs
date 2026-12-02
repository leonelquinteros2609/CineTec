using CineTec.Core.DTOs;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioAuthDto> RegisterAsync(UsuarioDto dto);

        Task<UsuarioAuthDto> LoginAsync(LoginDto dto);
    }
}
