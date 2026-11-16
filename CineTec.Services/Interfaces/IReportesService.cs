using System.Collections.Generic;
using System.Threading.Tasks;
using CineTec.Core.CustomEntities.Reporteria;

namespace CineTec.Services.Interfaces
{
    public interface IReportesService
    {
        Task<IEnumerable<PeliculaTaquillera>> GetPeliculasTaquillerasAsync(int limit = 10);
        Task<IEnumerable<OcupacionFuncion>> GetOcupacionFuncionesAsync(int limit = 10);
    }
}
