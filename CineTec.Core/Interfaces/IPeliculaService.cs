using CineTec.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IPeliculaService
    {
        Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync();
    }
}