using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CineTec.Api.Response;
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using CineTec.Core.QueryFilters;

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

        // CU-02: Consultar Cartelera (Público / Clientes)
        [HttpGet]
        public async Task<IActionResult> GetMovies([FromQuery] PeliculaQueryFilters? filters)
        {
            var peliculas = await _peliculaService.GetAllMoviesAsync(filters);
            return Ok(new ApiResponse<IEnumerable<PeliculaDto>>(peliculas));
        }

        [HttpGet("dapper")]
        public async Task<IActionResult> GetMoviesDapper([FromQuery] int limit = 10)
        {
            var peliculas = await _peliculaService.GetAllPeliculasDapperAsync(limit);
            return Ok(new ApiResponse<IEnumerable<PeliculaDto>>(peliculas));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var pelicula = await _peliculaService.GetMovieByIdAsync(id);
            return Ok(new ApiResponse<PeliculaDto>(pelicula));
        }
    }
}
