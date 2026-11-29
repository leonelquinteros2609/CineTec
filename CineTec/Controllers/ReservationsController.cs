
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CineTec.Core.DTOs;
using CineTec.Core.Enums;
using CineTec.Api.Responses;
using CineTec.Services.Interfaces;

namespace CineTec.Api.Controllers
{
    [Authorize(Roles = nameof(RoleType.Cliente))]
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservationsController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyReservations()
        {
            if (!TryGetUsuarioId(out int usuarioId))
                return Unauthorized();

            var reservas = await _reservaService
                .GetMisReservasAsync(usuarioId);

            return Ok(new ApiResponse<IEnumerable<ReservaDto>>(reservas));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CrearReservaDto dto)
        {
            if (!TryGetUsuarioId(out int usuarioId))
                return Unauthorized();

            var result = await _reservaService
                .CrearReservaAsync(usuarioId, dto);

            if (!result.Success)
                return StatusCode(result.StatusCode,
                    new { message = result.Message });

            return StatusCode(201,
                new ApiResponse<ReservaCreadaDto>(result.Data!));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!TryGetUsuarioId(out int usuarioId))
                return Unauthorized();

            var result = await _reservaService
                .CancelarReservaAsync(id, usuarioId);

            if (!result.Success)
                return StatusCode(result.StatusCode,
                    new { message = result.Message });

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
