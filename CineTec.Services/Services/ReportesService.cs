using System.Collections.Generic;
using System.Threading.Tasks;
using CineTec.Core.CustomEntities.Reporteria;
using CineTec.Core.Interfaces;
using CineTec.Services.Interfaces;

namespace CineTec.Services.Services
{
    public class ReportesService : IReportesService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PeliculaTaquillera>> GetPeliculasTaquillerasAsync(int limit = 10)
        {
            return await _unitOfWork.ReportesRepository.GetPeliculasTaquillerasAsync(limit);
        }

        public async Task<IEnumerable<OcupacionFuncion>> GetOcupacionFuncionesAsync(int limit = 10)
        {
            return await _unitOfWork.ReportesRepository.GetOcupacionFuncionesAsync(limit);
        }
    }
}
