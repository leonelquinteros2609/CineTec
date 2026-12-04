using Microsoft.EntityFrameworkCore;
using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using CineTec.Core.QueryFilters;
using CineTec.Infrastructure.Data;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CineTec.Infrastructure.Repositories
{
    public class FuncionRepository : BaseRepository<Funcion>, IFuncionRepository
    {
        public FuncionRepository(CineTecContext cineTecContext)
            : base(cineTecContext)
        {
        }

        public async Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(FuncionQueryFilter? filter = null)
        {
            var query = _context.Funciones
                .Include(f => f.Pelicula)
                .Include(f => f.Sala)
                .Where(f => f.Estado == "Activa");

            if (!string.IsNullOrEmpty(filter?.Fecha) && DateTime.TryParse(filter.Fecha, out var fechaFiltro))
            {
                query = query.Where(f => f.FechaHoraInicio.Date == fechaFiltro.Date);
            }
            else
            {
                query = query.Where(f => f.FechaHoraInicio >= DateTime.Now);
            }

            if (filter?.PeliculaId.HasValue == true)
            {
                query = query.Where(f => f.PeliculaId == filter.PeliculaId.Value);
            }

            if (filter?.SalaId.HasValue == true)
            {
                query = query.Where(f => f.SalaId == filter.SalaId.Value);
            }

            var funciones = await query.Select(f => new FuncionDto
            {
                FuncionId = f.Id,
                PeliculaId = f.PeliculaId,
                PeliculaTitulo = f.Pelicula.Titulo,
                Clasificacion = f.Pelicula.Clasificacion,
                SalaId = f.SalaId,
                SalaNombre = f.Sala.Nombre,
                FechaHoraInicio = f.FechaHoraInicio,
                FechaHoraFin = f.FechaHoraFin,
                PrecioBase = f.PrecioBase,
                Estado = f.Estado
            }).ToListAsync();

            return funciones;
        }

        public async Task<object?> GetSeatsByShowtimeIdAsync(int id)
        {
            var funcion = await _context.Funciones
                .Include(f => f.Pelicula)
                .Include(f => f.Sala)
                .ThenInclude(s => s.Butacas)
                .FirstOrDefaultAsync(f => f.Id == id && f.Estado == "Activa");

            if (funcion == null)
            {
                return null;
            }

            var ocupadasIds = new HashSet<int>();
            try
            {
                const string sqlOcupadas = @"
                    SELECT DISTINCT e.butaca_id
                    FROM entradas e
                    INNER JOIN compras c ON c.id = e.compra_id
                    WHERE e.funcion_id = @FuncionId
                      AND e.estado IN ('Reservada', 'Pagada', 'Usada')
                      AND (c.estado IN ('Confirmada', 'Pagada') OR (c.estado = 'Pendiente' AND (c.fecha_expiracion IS NULL OR c.fecha_expiracion > NOW())));";

                var conn = _context.Database.GetDbConnection();
                var ocupadas = await conn.QueryAsync<int>(sqlOcupadas, new { FuncionId = id });
                ocupadasIds = new HashSet<int>(ocupadas);
            }
            catch
            {
                // En caso de que no existan reservas aún, todas se reportan como libre
            }

            var butacas = funcion.Sala.Butacas
                .OrderBy(b => b.Fila)
                .ThenBy(b => b.Columna)
                .Select(b => new ButacaEstadoDto
                {
                    Id = b.Id,
                    Codigo = b.Codigo,
                    Fila = b.Fila,
                    Columna = b.Columna,
                    Estado = ocupadasIds.Contains(b.Id) ? "ocupada" : "libre"
                }).ToList();

            var resultado = new MapaButacasDto
            {
                FuncionId = funcion.Id,
                PeliculaTitulo = funcion.Pelicula.Titulo,
                Sala = funcion.Sala.Nombre,
                Filas = funcion.Sala.Filas,
                Columnas = funcion.Sala.Columnas,
                Butacas = butacas
            };

            return resultado;
        }
    }
}
