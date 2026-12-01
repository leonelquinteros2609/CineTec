using CineTec.Core.Entities;
using CineTec.Core.QueryFilters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IPeliculaRepository : IBaseRepository<Pelicula>
    {
        Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync(PeliculaQueryFilter? filter = null);
    }
}
