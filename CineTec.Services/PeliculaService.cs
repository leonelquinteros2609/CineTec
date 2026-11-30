using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<IEnumerable<PeliculaDto>> GetAllActiveMoviesAsync()
        {
            var peliculas = await _unitOfWork.PeliculaRepository.GetAllActiveMoviesAsync();
            return peliculas.Select(MapToDto);
        }

        public async Task<PeliculaDto?> GetByIdAsync(int id)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id);
            return pelicula != null ? MapToDto(pelicula) : null;
        }

        public async Task<PeliculaDto> CreateAsync(CrearPeliculaDto dto)
        {
            var pelicula = new Pelicula
            {
                Titulo = dto.Titulo.Trim(),
                Sinopsis = dto.Sinopsis?.Trim(),
                DuracionMinutos = dto.GetDuracion(),
                Clasificacion = dto.Clasificacion.Trim(),
                Genero = dto.Genero.Trim(),
                Estado = "Activa"
            };

            await _unitOfWork.PeliculaRepository.Add(pelicula);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(pelicula);
        }

        public async Task<PeliculaDto?> UpdateAsync(int id, CrearPeliculaDto dto)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id);
            if (pelicula == null)
                return null;

            pelicula.Titulo = dto.Titulo.Trim();
            pelicula.Sinopsis = dto.Sinopsis?.Trim();
            pelicula.DuracionMinutos = dto.GetDuracion();
            pelicula.Clasificacion = dto.Clasificacion.Trim();
            pelicula.Genero = dto.Genero.Trim();

            _unitOfWork.PeliculaRepository.Update(pelicula);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(pelicula);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id);
            if (pelicula == null)
                return false;

            // RN-14: Una película no se elimina físicamente: se da de baja cambiando su estado a «Inactiva».
            pelicula.Estado = "Inactiva";
            _unitOfWork.PeliculaRepository.Update(pelicula);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static PeliculaDto MapToDto(Pelicula p)
        {
            return new PeliculaDto
            {
                Id = p.Id,
                Titulo = p.Titulo,
                Sinopsis = p.Sinopsis,
                DuracionMinutos = p.DuracionMinutos,
                Clasificacion = p.Clasificacion,
                Genero = p.Genero,
                Estado = p.Estado
            };
        }
    }
}
