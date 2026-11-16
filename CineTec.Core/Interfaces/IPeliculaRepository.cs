using CineTec.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IPeliculaRepository : IBaseRepository<Pelicula>
    {
        Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync();
        Task<IEnumerable<Pelicula>> GetAllPeliculasDapperAsync(int limit = 10);
    }
}
