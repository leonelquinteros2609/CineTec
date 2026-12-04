using CineTec.Core.DTOs;
using CineTec.Core.Exceptions;
using CineTec.Core.Interfaces;
using CineTec.Services.Interfaces;
using CineTec.Services.Validators;
using FluentValidation;
using System.Net;

namespace CineTec.Services.Services
{
    public class ReservaService : IReservaService
    {
        private static readonly TimeSpan AntelacionMinimaCancelacion = TimeSpan.FromMinutes(30);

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
                throw new BusinessException("Usuario no autenticado.", HttpStatusCode.Unauthorized);

            await _validator.EnsureValidAsync(dto);

            var result = await ExecuteInTransactionAsync(async () =>
            {
                var op = await _unitOfWork.ReservaRepository.CreateAsync(usuarioId, dto);
                if (!op.Success)
                {
                    throw new BusinessException(op.Message, op.StatusCode);
                }
                return op;
            });

            return result.Data!;
        }

        public async Task CancelarReservaAsync(
            int compraId, int usuarioId)
        {
            if (usuarioId <= 0)
                throw new BusinessException("Usuario no autenticado.", HttpStatusCode.Unauthorized);

            if (compraId <= 0)
                throw new BusinessException("El identificador de la reserva no es válido.", HttpStatusCode.BadRequest);

            await ExecuteInTransactionAsync(async () =>
            {
                var reserva = await _unitOfWork.ReservaRepository.GetCancelInfoAsync(compraId);
                if (reserva == null)
                    throw new BusinessException("La reserva no existe.", HttpStatusCode.NotFound);

                if (reserva.UsuarioId != usuarioId)
                    throw new BusinessException("No puedes cancelar una reserva ajena.", HttpStatusCode.Forbidden);

                if (string.Equals(reserva.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase))
                    throw new BusinessException(
                        "La reserva ya fue cancelada previamente; no se puede cancelar dos veces.",
                        HttpStatusCode.Conflict);

                if (!string.Equals(reserva.Estado, "Confirmada", StringComparison.OrdinalIgnoreCase))
                    throw new BusinessException(
                        "Solo se puede cancelar una reserva que esté en estado «Confirmada».",
                        HttpStatusCode.Conflict);

                if (reserva.FechaHoraInicio == null)
                    throw new BusinessException("La reserva no tiene entradas o función asociada.", HttpStatusCode.NotFound);

                if (reserva.FechaHoraInicio.Value <= reserva.FechaHoraActual)
                    throw new BusinessException(
                        "La función ya comenzó; no se puede cancelar la reserva.",
                        HttpStatusCode.BadRequest);

                if ((reserva.FechaHoraInicio.Value - reserva.FechaHoraActual) < AntelacionMinimaCancelacion)
                    throw new BusinessException(
                        "Solo se puede cancelar una reserva cuando faltan al menos 30 minutos para que empiece la función.",
                        HttpStatusCode.BadRequest);

                await _unitOfWork.ReservaRepository.MarkAsCancelledAsync(compraId);
                return true;
            });
        }

        private async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var result = await operation();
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
