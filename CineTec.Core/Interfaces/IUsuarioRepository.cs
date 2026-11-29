
using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using System.Threading.Tasks;


namespace CineTec.Core.Interfaces
{
    public interface IUsuarioRepository : IBaseRepository<Usuario>
    {
        Task<Usuario?> GetByCorreoAsync(string correo);
    }
}

