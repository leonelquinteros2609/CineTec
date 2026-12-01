using CineTec.Core.DTOs;

namespace CineTec.Services.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<ReservaDto>> GetMisReservasAsync(int usuarioId);

        Task<ReservaCreadaDto> CrearReservaAsync(
            int usuarioId, CrearReservaDto dto);

        Task CancelarReservaAsync(
            int compraId, int usuarioId);
    }
}
