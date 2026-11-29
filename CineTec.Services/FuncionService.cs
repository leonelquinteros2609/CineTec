
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using System.Collections.Generic;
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

        public Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(string? fecha)
        {
            return _unitOfWork.FuncionRepository.GetActiveShowtimesAsync(fecha);
        }

        public Task<object?> GetSeatsByShowtimeIdAsync(int id)
        {
            return _unitOfWork.FuncionRepository.GetSeatsByShowtimeIdAsync(id);
        }
    }
}
