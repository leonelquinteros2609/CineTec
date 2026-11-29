
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using CineTec.Services.Interfaces;

namespace CineTec.Services.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReservaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<IEnumerable<ReservaDto>> GetMisReservasAsync(int usuarioId)
        {
            return _unitOfWork.ReservaRepository
                .GetByUsuarioIdAsync(usuarioId);
        }

        public async Task<ReservaOperacionDto> CrearReservaAsync(
            int usuarioId, CrearReservaDto dto)
        {
            if (usuarioId <= 0)
                return Error(401, "Usuario no autenticado.");

            if (dto == null || dto.ButacasIds == null ||
                dto.ButacasIds.Count == 0)
                return Error(400, "Debe seleccionar al menos una butaca.");

            if (dto.ButacasIds.Any(x => x <= 0) ||
                dto.ButacasIds.Distinct().Count() != dto.ButacasIds.Count)
                return Error(400, "Los identificadores de butacas no son válidos.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var result = await _unitOfWork.ReservaRepository
                    .CreateAsync(usuarioId, dto);

                if (!result.Success)
                {
                    await _unitOfWork.RollbackAsync();
                    return result;
                }

                await _unitOfWork.CommitAsync();

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<ReservaOperacionDto> CancelarReservaAsync(
            int compraId, int usuarioId)
        {
            if (compraId <= 0 || usuarioId <= 0)
                return Error(400, "Los identificadores no son válidos.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var result = await _unitOfWork.ReservaRepository
                    .CancelAsync(compraId, usuarioId);

                if (!result.Success)
                {
                    await _unitOfWork.RollbackAsync();
                    return result;
                }

                await _unitOfWork.CommitAsync();

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        private static ReservaOperacionDto Error(
            int statusCode, string message)
        {
            return new ReservaOperacionDto
            {
                Success = false,
                StatusCode = statusCode,
                Message = message
            };
        }
    }
}
