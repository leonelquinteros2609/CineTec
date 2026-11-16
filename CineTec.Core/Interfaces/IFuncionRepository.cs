using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IFuncionRepository : IBaseRepository<Funcion>
    {
        Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(string? fecha);
        Task<object?> GetSeatsByShowtimeIdAsync(int id);
        Task<IEnumerable<Funcion>> GetAllFuncionesDapperAsync(int limit = 10);
    }
}
