using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTec.Core.CustomEntities.Reporteria;
using CineTec.Core.Interfaces;
using CineTec.Infrastructure.Queries;

namespace CineTec.Infrastructure.Repositories
{
    public class ReportesRepository : IReportesRepository
    {
        private readonly IDapperContext _dapper;

        public ReportesRepository(IDapperContext dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<PeliculaTaquillera>> GetPeliculasTaquillerasAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<PeliculaTaquillera>(
                    Reportes.peliculasTaquillerasMySql, new { Limit = limit });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<OcupacionFuncion>> GetOcupacionFuncionesAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<OcupacionFuncion>(
                    Reportes.ocupacionFuncionesMySql, new { Limit = limit });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
