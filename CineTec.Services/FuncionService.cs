using CineTec.Core.DTOs;
using CineTec.Core.Exceptions;
using CineTec.Core.Interfaces;
using CineTec.Core.QueryFilters;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class FuncionService : IFuncionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FuncionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(FuncionQueryFilter? filter = null)
        {
            return _unitOfWork.FuncionRepository.GetActiveShowtimesAsync(filter);
        }

        public async Task<object> GetSeatsByShowtimeIdAsync(int id)
        {
            var mapa = await _unitOfWork.FuncionRepository.GetSeatsByShowtimeIdAsync(id);
            if (mapa == null)
            {
                throw new BusinessException("Función no disponible o inexistente.", HttpStatusCode.NotFound);
            }

            return mapa;
        }
    }
}
