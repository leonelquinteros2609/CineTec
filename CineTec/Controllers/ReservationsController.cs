using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CineTec.Core.CustomEntities;
using CineTec.Core.DTOs;
using CineTec.Core.Enums;
using CineTec.Api.Responses;
using CineTec.Services.Interfaces;

namespace CineTec.Api.Controllers
{
    /// <summary>
    /// Endpoints transaccionales para gestión de reservas de butacas (CU-06, CU-07 y CU-08).
    /// </summary>
    [Authorize(Roles = nameof(RoleType.Cliente))]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservationsController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        /// <summary>
        /// CU-07: Consulta las reservas realizadas por el cliente autenticado.
        /// </summary>
        /// <remarks>
        /// Requiere token JWT con rol «Cliente». Retorna únicamente las reservas pertenecientes al usuario autenticado (RN-11).
        /// </remarks>
        /// <response code="200">Listado de reservas del cliente.</response>
        /// <response code="401">No autenticado o token inválido.</response>
        /// <response code="403">El usuario no tiene el rol «Cliente».</response>
        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ReservaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyReservations()
        {
            if (!TryGetUsuarioId(out int usuarioId))
                return Unauthorized();

            var reservas = await _reservaService
                .GetMisReservasAsync(usuarioId);

            return Ok(new ApiResponse<IEnumerable<ReservaDto>>(reservas));
        }

        /// <summary>
        /// CU-06: Crea una reserva seleccionando una o más butacas libres de una función activa.
        /// </summary>
        /// <remarks>
        /// Ejecuta una transacción con bloqueo pesimista (`FOR UPDATE`) mediante Dapper y UnitOfWork para garantizar que ninguna butaca se reserve dos veces (RN-09) y que la función no haya comenzado (RN-10).
        /// </remarks>
        /// <param name="dto">Identificador de función y lista de IDs de butacas a reservar.</param>
        /// <response code="201">Reserva creada correctamente.</response>
        /// <response code="400">Butacas inválidas, vacías o función inactiva/pasada.</response>
        /// <response code="401">No autenticado.</response>
        /// <response code="403">El usuario no tiene el rol «Cliente».</response>
        /// <response code="404">La función no existe.</response>
        /// <response code="409">Una o más butacas seleccionadas ya están ocupadas (RN-09).</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ReservaCreadaDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(
            [FromBody] CrearReservaDto dto)
        {
            if (!TryGetUsuarioId(out int usuarioId))
                return Unauthorized();

            var reserva = await _reservaService.CrearReservaAsync(usuarioId, dto);
            return StatusCode(201,
                new ApiResponse<ReservaCreadaDto>(reserva));
        }

        /// <summary>
        /// CU-08: Cancela una reserva propia confirmada al menos 30 minutos antes de la función y libera sus butacas.
        /// </summary>
        /// <remarks>
        /// Verifica pertenencia de la reserva al cliente autenticado (RN-11), que la reserva esté en estado «Confirmada» (sin doble cancelación) y que falten al menos 30 minutos para el inicio de la función (RN-12).
        /// </remarks>
        /// <param name="id">Identificador de la compra/reserva.</param>
        /// <response code="204">Reserva cancelada y butacas liberadas correctamente.</response>
        /// <response code="400">La función ya comenzó o faltan menos de 30 minutos para su inicio.</response>
        /// <response code="401">No autenticado.</response>
        /// <response code="403">La reserva pertenece a otro cliente (RN-11).</response>
        /// <response code="404">La reserva no existe.</response>
        /// <response code="409">La reserva ya fue cancelada o no se encuentra en estado «Confirmada».</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!TryGetUsuarioId(out int usuarioId))
                return Unauthorized();

            await _reservaService.CancelarReservaAsync(id, usuarioId);
            return NoContent();
        }

        private bool TryGetUsuarioId(out int usuarioId)
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(claim, out usuarioId);
        }
    }
}
