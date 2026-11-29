
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PeliculaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync()
        {
            return _unitOfWork.PeliculaRepository.GetAllActiveMoviesAsync();
        }
    }
}
