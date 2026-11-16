using CineTec.Core.DTOs;
using CineTec.Core.QueryFilters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IPeliculaService
    {
        Task<IEnumerable<PeliculaDto>> GetAllActiveMoviesAsync();
        Task<IEnumerable<PeliculaDto>> GetAllMoviesAsync(PeliculaQueryFilters? filters = null);
        Task<IEnumerable<PeliculaDto>> GetAllPeliculasDapperAsync(int limit = 10);
        Task<PeliculaDto> GetMovieByIdAsync(int id);
        Task<PeliculaDto> CreateMovieAsync(CrearPeliculaDto dto);
        Task<PeliculaDto> UpdateMovieAsync(int id, ActualizarPeliculaDto dto);
        Task DeleteMovieAsync(int id);
    }
}
