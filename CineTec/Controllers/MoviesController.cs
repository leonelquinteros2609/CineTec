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
    /// <summary>
    /// Endpoints de cartelera pública y administración de películas (CU-03 y CU-09).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MoviesController : ControllerBase
    {
        private readonly IPeliculaService _peliculaService;

        public MoviesController(IPeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        /// <summary>
        /// CU-03: Consulta las películas activas actualmente en cartelera.
        /// </summary>
        /// <remarks>
        /// Endpoint público. Retorna únicamente películas con estado «Activa» (RN-04).
        /// </remarks>
        /// <response code="200">Lista de películas activas en cartelera.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<PeliculaDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMovies()
        {
            var peliculas = await _peliculaService.GetAllActiveMoviesAsync();
            return Ok(new ApiResponse<IEnumerable<PeliculaDto>>(peliculas));
        }

        /// <summary>
        /// Obtiene el detalle de una película por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la película.</param>
        /// <response code="200">Detalle de la película encontrada.</response>
        /// <response code="404">La película no existe.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<PeliculaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var pelicula = await _peliculaService.GetByIdAsync(id);
            if (pelicula == null)
            {
                return NotFound(new { message = "Película no encontrada." });
            }

            return Ok(new ApiResponse<PeliculaDto>(pelicula));
        }

        /// <summary>
        /// CU-09: Registra una nueva película en la cartelera (solo Administrador).
        /// </summary>
        /// <remarks>
        /// Requiere token JWT con rol «Administrador» (RN-13). Se crea con estado inicial «Activa».
        /// </remarks>
        /// <param name="dto">Datos de la nueva película.</param>
        /// <response code="201">Película creada correctamente.</response>
        /// <response code="400">Faltan datos obligatorios o la duración es menor o igual a 0.</response>
        /// <response code="401">No autenticado.</response>
        /// <response code="403">El usuario autenticado no posee el rol «Administrador».</response>
        [Authorize(Roles = nameof(RoleType.Administrador))]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<PeliculaDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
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

        /// <summary>
        /// CU-09: Actualiza los datos de una película existente (solo Administrador).
        /// </summary>
        /// <param name="id">Identificador de la película.</param>
        /// <param name="dto">Nuevos datos de la película.</param>
        /// <response code="200">Película actualizada correctamente.</response>
        /// <response code="400">Faltan datos obligatorios o son inválidos.</response>
        /// <response code="401">No autenticado.</response>
        /// <response code="403">El usuario autenticado no posee el rol «Administrador».</response>
        /// <response code="404">La película no existe.</response>
        [Authorize(Roles = nameof(RoleType.Administrador))]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<PeliculaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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

        /// <summary>
        /// CU-09: Da de baja lógica una película cambiando su estado a «Inactiva» (solo Administrador).
        /// </summary>
        /// <remarks>
        /// Cumple con RN-14: la película no se elimina físicamente de la base de datos, sino que cambia su estado a «Inactiva» y deja de figurar en CU-03.
        /// </remarks>
        /// <param name="id">Identificador de la película.</param>
        /// <response code="204">Película dada de baja correctamente.</response>
        /// <response code="401">No autenticado.</response>
        /// <response code="403">El usuario autenticado no posee el rol «Administrador».</response>
        /// <response code="404">La película no existe.</response>
        [Authorize(Roles = nameof(RoleType.Administrador))]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
