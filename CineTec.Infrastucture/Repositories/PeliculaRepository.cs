using Microsoft.EntityFrameworkCore;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using CineTec.Infrastructure.Data;
using CineTec.Infrastructure.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CineTec.Infrastructure.Repositories
{
    public class PeliculaRepository : BaseRepository<Pelicula>, IPeliculaRepository
    {
        private readonly IDapperContext _dapper;

        public PeliculaRepository(CineTecContext context, IDapperContext dapper) : base(context)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync()
        {
            return await _entities
                .Where(p => p.Estado == "Activa")
                .ToListAsync();
        }

        public async Task<IEnumerable<Pelicula>> GetAllPeliculasDapperAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<Pelicula>(
                    Primero.peliculasMySql, new { Limit = limit });
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}
