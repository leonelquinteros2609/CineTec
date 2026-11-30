using Microsoft.AspNetCore.Mvc;
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using CineTec.Api.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowtimesController : ControllerBase
    {
        private readonly IFuncionService _funcionService;

        public ShowtimesController(IFuncionService funcionService)
        {
            _funcionService = funcionService;
        }

        // CU-04: Consultar Funciones (RN-05, RN-06)
        [HttpGet]
        public async Task<IActionResult> GetShowtimes([FromQuery] string? fecha)
        {
            var funciones = await _funcionService.GetActiveShowtimesAsync(fecha);
            return Ok(new ApiResponse<IEnumerable<FuncionDto>>(funciones));
        }

        // CU-05: Ver Mapa de Butacas (RN-07, RN-08)
        [HttpGet("{id:int}/seats")]
        public async Task<IActionResult> GetSeats(int id)
        {
            var seatsMap = await _funcionService.GetSeatsByShowtimeIdAsync(id);
            if (seatsMap == null)
            {
                return NotFound(new { message = "Función no disponible o inexistente" });
            }

            return Ok(new ApiResponse<object>(seatsMap));
        }
    }
}
