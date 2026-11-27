using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class FuncionService : IFuncionService
    {
        private readonly IFuncionRepository _funcionRepository;

        public FuncionService(IFuncionRepository funcionRepository)
        {
            _funcionRepository = funcionRepository;
        }

        public Task<IEnumerable<FuncionDto>> GetActiveShowtimesAsync(string? fecha)
        {
            return _funcionRepository.GetActiveShowtimesAsync(fecha);
        }

        public Task<object?> GetSeatsByShowtimeIdAsync(int id)
        {
            return _funcionRepository.GetSeatsByShowtimeIdAsync(id);
        }
    }
}