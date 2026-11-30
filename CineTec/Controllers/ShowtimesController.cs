using Microsoft.AspNetCore.Mvc;
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using CineTec.Api.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Api.Controllers
{
    /// <summary>
    /// Endpoints de consulta de funciones programadas y mapa de butacas (CU-04 y CU-05).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ShowtimesController : ControllerBase
    {
        private readonly IFuncionService _funcionService;

        public ShowtimesController(IFuncionService funcionService)
        {
            _funcionService = funcionService;
        }

        /// <summary>
        /// CU-04: Consulta las funciones activas próximas, con filtro opcional por fecha.
        /// </summary>
        /// <remarks>
        /// Si no se envía fecha (o el formato no es válido según RN-06), retorna las funciones activas cuya hora de inicio no ha pasado (RN-05).
        /// Si se envía una fecha válida (ej. 2026-12-02), filtra las funciones que inician ese día.
        /// </remarks>
        /// <param name="fecha">Fecha opcional en formato AAAA-MM-DD (ej. 2026-12-02).</param>
        /// <response code="200">Lista de funciones activas coincidentes.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FuncionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetShowtimes([FromQuery] string? fecha)
        {
            var funciones = await _funcionService.GetActiveShowtimesAsync(fecha);
            return Ok(new ApiResponse<IEnumerable<FuncionDto>>(funciones));
        }

        /// <summary>
        /// CU-05: Obtiene el mapa de butacas y disponibilidad de una función activa.
        /// </summary>
        /// <remarks>
        /// Devuelve la distribución por filas y columnas de la sala (RN-08), indicando para cada butaca si se encuentra «libre» u «ocupada».
        /// </remarks>
        /// <param name="id">Identificador de la función.</param>
        /// <response code="200">Mapa completo de butacas de la función.</response>
        /// <response code="404">La función no existe o no está activa (RN-07).</response>
        [HttpGet("{id:int}/seats")]
        [ProducesResponseType(typeof(ApiResponse<MapaButacasDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
