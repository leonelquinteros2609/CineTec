using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IPeliculaRepository _peliculaRepository;

        public PeliculaService(IPeliculaRepository peliculaRepository)
        {
            _peliculaRepository = peliculaRepository;
        }

        public Task<IEnumerable<Pelicula>> GetAllActiveMoviesAsync()
        {
            return _peliculaRepository.GetAllActiveMoviesAsync();
        }
    }
}