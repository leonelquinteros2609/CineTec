using CineTec.Core.DTOs;

namespace CineTec.Core.Interfaces
{
    public interface IReservaRepository
    {
        Task<IEnumerable<ReservaDto>> GetByUsuarioIdAsync(int usuarioId);

        Task<ReservaOperacionDto> CreateAsync(
            int usuarioId,
            CrearReservaDto dto);

        Task<ReservaCancelInfoDto?> GetCancelInfoAsync(int compraId);

        Task MarkAsCancelledAsync(int compraId);
    }
}
