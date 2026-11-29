using System;
using System.Collections.Generic;
using System.Text;

using CineTec.Core.DTOs;

namespace CineTec.Services.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<ReservaDto>> GetMisReservasAsync(int usuarioId);

        Task<ReservaOperacionDto> CrearReservaAsync(
            int usuarioId, CrearReservaDto dto);

        Task<ReservaOperacionDto> CancelarReservaAsync(
            int compraId, int usuarioId);
    }
}


