using AutoMapper;
using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Exceptions;
using CineTec.Core.Interfaces;
using CineTec.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PeliculaService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PeliculaDto>> GetAllActiveMoviesAsync()
        {
            var peliculas = await _unitOfWork.PeliculaRepository.GetAllActiveMoviesAsync();
            return _mapper.Map<IEnumerable<PeliculaDto>>(peliculas);
        }

        public async Task<IEnumerable<PeliculaDto>> GetAllMoviesAsync(PeliculaQueryFilters? filters = null)
        {
            var peliculas = await _unitOfWork.PeliculaRepository.GetAll();

            if (filters != null)
            {
                if (filters.Todas != true)
                {
                    peliculas = peliculas.Where(p => p.Estado == "Activa");
                }
                if (!string.IsNullOrWhiteSpace(filters.Titulo))
                {
                    peliculas = peliculas.Where(p => p.Titulo.Contains(filters.Titulo, StringComparison.OrdinalIgnoreCase));
                }
                if (!string.IsNullOrWhiteSpace(filters.Genero))
                {
                    peliculas = peliculas.Where(p => p.Genero.Contains(filters.Genero, StringComparison.OrdinalIgnoreCase));
                }
                if (!string.IsNullOrWhiteSpace(filters.Clasificacion))
                {
                    peliculas = peliculas.Where(p => p.Clasificacion.Equals(filters.Clasificacion, StringComparison.OrdinalIgnoreCase));
                }
            }
            else
            {
                peliculas = peliculas.Where(p => p.Estado == "Activa");
            }

            return _mapper.Map<IEnumerable<PeliculaDto>>(peliculas);
        }

        public async Task<IEnumerable<PeliculaDto>> GetAllPeliculasDapperAsync(int limit = 10)
        {
            var peliculas = await _unitOfWork.PeliculaRepository.GetAllPeliculasDapperAsync(limit);
            return _mapper.Map<IEnumerable<PeliculaDto>>(peliculas);
        }

        public async Task<PeliculaDto> GetMovieByIdAsync(int id)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id);
            if (pelicula == null)
            {
                throw new BusinessException("Película no encontrada", HttpStatusCode.NotFound);
            }

            return _mapper.Map<PeliculaDto>(pelicula);
        }

        public async Task<PeliculaDto> CreateMovieAsync(CrearPeliculaDto dto)
        {
            var pelicula = _mapper.Map<Pelicula>(dto);
            pelicula.Estado = "Activa";

            await _unitOfWork.PeliculaRepository.Add(pelicula);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PeliculaDto>(pelicula);
        }

        public async Task<PeliculaDto> UpdateMovieAsync(int id, ActualizarPeliculaDto dto)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id);
            if (pelicula == null)
            {
                throw new BusinessException("Película no encontrada", HttpStatusCode.NotFound);
            }

            pelicula.Titulo = dto.Titulo;
            pelicula.Sinopsis = dto.Sinopsis;
            pelicula.DuracionMin = dto.DuracionMin;
            pelicula.Clasificacion = dto.Clasificacion;
            pelicula.Genero = dto.Genero;
            if (!string.IsNullOrWhiteSpace(dto.Estado))
            {
                pelicula.Estado = dto.Estado;
            }

            await _unitOfWork.PeliculaRepository.Update(pelicula);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PeliculaDto>(pelicula);
        }

        public async Task DeleteMovieAsync(int id)
        {
            var pelicula = await _unitOfWork.PeliculaRepository.GetById(id);
            if (pelicula == null)
            {
                throw new BusinessException("Película no encontrada", HttpStatusCode.NotFound);
            }

            pelicula.Estado = "Inactiva";
            await _unitOfWork.PeliculaRepository.Update(pelicula);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
