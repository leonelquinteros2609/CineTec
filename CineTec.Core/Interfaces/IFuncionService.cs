using CineTec.Core.DTOs;
using CineTec.Core.QueryFilters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IFuncionService
    {
        Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(FuncionQueryFilter? filter = null);
        Task<object> GetSeatsByShowtimeIdAsync(int id);
    }
}
