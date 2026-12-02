using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.QueryFilters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IFuncionRepository : IBaseRepository<Funcion>
    {
        Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(FuncionQueryFilter? filter = null);

        Task<object?> GetSeatsByShowtimeIdAsync(int id);
    }
}
