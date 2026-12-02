using CineTec.Core.DTOs;
using CineTec.Core.Exceptions;
using CineTec.Core.Interfaces;
using CineTec.Services.Interfaces;
using CineTec.Services.Validators;
using FluentValidation;

namespace CineTec.Services.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CrearReservaDto> _validator;

        public ReservaService(
            IUnitOfWork unitOfWork,
            IValidator<CrearReservaDto> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public Task<IEnumerable<ReservaDto>> GetMisReservasAsync(int usuarioId)
        {
            return _unitOfWork.ReservaRepository
                .GetByUsuarioIdAsync(usuarioId);
        }

        public async Task<ReservaCreadaDto> CrearReservaAsync(
            int usuarioId, CrearReservaDto dto)
        {
            if (usuarioId <= 0)
                throw new BusinessException("Usuario no autenticado.", 401);

            await _validator.EnsureValidAsync(dto);

            var result = await ExecuteInTransactionAsync(
                () => _unitOfWork.ReservaRepository.CreateAsync(usuarioId, dto));

            return result.Data!;
        }

        public async Task CancelarReservaAsync(
            int compraId, int usuarioId)
        {
            if (usuarioId <= 0)
                throw new BusinessException("Usuario no autenticado.", 401);

            if (compraId <= 0)
                throw new BusinessException("El identificador de la reserva no es válido.", 400);

            await ExecuteInTransactionAsync(
                () => _unitOfWork.ReservaRepository.CancelAsync(compraId, usuarioId));
        }

        private async Task<ReservaOperacionDto> ExecuteInTransactionAsync(
            Func<Task<ReservaOperacionDto>> operation)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var result = await operation();
                if (!result.Success)
                {
                    await _unitOfWork.RollbackAsync();
                    throw new BusinessException(result.Message, result.StatusCode);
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
    }
}
