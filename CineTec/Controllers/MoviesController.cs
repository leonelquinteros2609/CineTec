using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CineTec.Core.DTOs;
using CineTec.Core.Enums;
using CineTec.Core.Interfaces;
using CineTec.Api.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IPeliculaService _peliculaService;

        public MoviesController(IPeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        // CU-03: Consultar Cartelera (Todos)
        [HttpGet]
        public async Task<IActionResult> GetMovies()
        {
            var peliculas = await _peliculaService.GetAllActiveMoviesAsync();
            return Ok(new ApiResponse<IEnumerable<PeliculaDto>>(peliculas));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var pelicula = await _peliculaService.GetByIdAsync(id);
            if (pelicula == null)
            {
                return NotFound(new { message = "Película no encontrada." });
            }

            return Ok(new ApiResponse<PeliculaDto>(pelicula));
        }

        // CU-09: Crear Película (Administrador)
        [Authorize(Roles = nameof(RoleType.Administrador))]
        [HttpPost]
        public async Task<IActionResult> CreateMovie([FromBody] CrearPeliculaDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Titulo) ||
                string.IsNullOrWhiteSpace(dto.Clasificacion) ||
                string.IsNullOrWhiteSpace(dto.Genero) ||
                dto.GetDuracion() <= 0)
            {
                return BadRequest(new { message = "Faltan datos obligatorios o los datos son inválidos." });
            }

            var nuevaPelicula = await _peliculaService.CreateAsync(dto);
            return StatusCode(201, new ApiResponse<PeliculaDto>(nuevaPelicula));
        }

        // CU-09: Editar Película (Administrador)
        [Authorize(Roles = nameof(RoleType.Administrador))]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMovie(int id, [FromBody] CrearPeliculaDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Titulo) ||
                string.IsNullOrWhiteSpace(dto.Clasificacion) ||
                string.IsNullOrWhiteSpace(dto.Genero) ||
                dto.GetDuracion() <= 0)
            {
                return BadRequest(new { message = "Faltan datos obligatorios o los datos son inválidos." });
            }

            var peliculaActualizada = await _peliculaService.UpdateAsync(id, dto);
            if (peliculaActualizada == null)
            {
                return NotFound(new { message = "Película no encontrada." });
            }

            return Ok(new ApiResponse<PeliculaDto>(peliculaActualizada));
        }

        // CU-09: Dar de baja Película (Administrador - baja lógica RN-14)
        [Authorize(Roles = nameof(RoleType.Administrador))]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var eliminado = await _peliculaService.DeleteAsync(id);
            if (!eliminado)
            {
                return NotFound(new { message = "Película no encontrada." });
            }

            return NoContent();
        }
    }
}
