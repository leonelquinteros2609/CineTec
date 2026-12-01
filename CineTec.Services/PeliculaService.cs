using AutoMapper;
using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Exceptions;
using CineTec.Core.Interfaces;
using CineTec.Core.QueryFilters;
using CineTec.Services.Validators;
using FluentValidation;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CrearPeliculaDto> _validator;

        public PeliculaService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CrearPeliculaDto> validator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<IEnumerable<PeliculaDto>> GetAllActiveMoviesAsync(PeliculaQueryFilter? filter = null)
        {
            var peliculas = await _unitOfWork.PeliculaRepository.GetAllActiveMoviesAsync(filter);
            return _mapper.Map<IEnumerable<PeliculaDto>>(peliculas);
        }

        public async Task<PeliculaDto> GetByIdAsync(int id)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id)
                ?? throw new BusinessException("Película no encontrada.", HttpStatusCode.NotFound);

            return _mapper.Map<PeliculaDto>(pelicula);
        }

        public async Task<PeliculaDto> CreateAsync(CrearPeliculaDto dto)
        {
            await _validator.EnsureValidAsync(dto);

            var pelicula = _mapper.Map<Pelicula>(dto);
            pelicula.Titulo = pelicula.Titulo.Trim();
            pelicula.Sinopsis = pelicula.Sinopsis?.Trim();
            pelicula.Clasificacion = pelicula.Clasificacion.Trim();
            pelicula.Genero = pelicula.Genero.Trim();
            pelicula.Estado = "Activa";

            await _unitOfWork.PeliculaRepository.Add(pelicula);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PeliculaDto>(pelicula);
        }

        public async Task<PeliculaDto> UpdateAsync(int id, CrearPeliculaDto dto)
        {
            await _validator.EnsureValidAsync(dto);

            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id)
                ?? throw new BusinessException("Película no encontrada.", HttpStatusCode.NotFound);

            pelicula.Titulo = dto.Titulo.Trim();
            pelicula.Sinopsis = dto.Sinopsis?.Trim();
            pelicula.DuracionMinutos = dto.GetDuracion();
            pelicula.Clasificacion = dto.Clasificacion.Trim();
            pelicula.Genero = dto.Genero.Trim();

            _unitOfWork.PeliculaRepository.Update(pelicula);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PeliculaDto>(pelicula);
        }

        public async Task DeleteAsync(int id)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id)
                ?? throw new BusinessException("Película no encontrada.", HttpStatusCode.NotFound);

            // RN-14: Una película no se elimina físicamente: se da de baja cambiando su estado a «Inactiva».
            pelicula.Estado = "Inactiva";
            _unitOfWork.PeliculaRepository.Update(pelicula);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
