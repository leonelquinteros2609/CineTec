using Microsoft.EntityFrameworkCore;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using CineTec.Core.QueryFilters;
using CineTec.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CineTec.Infrastructure.Repositories
{
    public class PeliculaRepository : BaseRepository<Pelicula>, IPeliculaRepository
    {
        public PeliculaRepository(CineTecContext cineTecContext)
            : base(cineTecContext)
        {
        }

        public async Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync(PeliculaQueryFilter? filter = null)
        {
            var query = _entities.Where(p => p.Estado == "Activa");

            if (!string.IsNullOrWhiteSpace(filter?.Titulo))
            {
                var titulo = filter.Titulo.Trim();
                query = query.Where(p => p.Titulo.Contains(titulo));
            }

            if (!string.IsNullOrWhiteSpace(filter?.Genero))
            {
                var genero = filter.Genero.Trim();
                query = query.Where(p => p.Genero.Contains(genero));
            }

            if (!string.IsNullOrWhiteSpace(filter?.Clasificacion))
            {
                var clasificacion = filter.Clasificacion.Trim();
                query = query.Where(p => p.Clasificacion == clasificacion);
            }

            return await query.ToListAsync();
        }
    }
}
