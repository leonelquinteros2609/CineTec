using CineTec.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Core.Interfaces
{
    public interface IPeliculaService
    {
        Task<IEnumerable<PeliculaDto>> GetAllActiveMoviesAsync();
        Task<PeliculaDto?> GetByIdAsync(int id);
        Task<PeliculaDto> CreateAsync(CrearPeliculaDto dto);
        Task<PeliculaDto?> UpdateAsync(int id, CrearPeliculaDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
