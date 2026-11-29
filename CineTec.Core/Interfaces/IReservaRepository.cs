using System;
using System.Collections.Generic;
using System.Text;
using CineTec.Core.DTOs;

namespace CineTec.Core.Interfaces
{
    public interface IReservaRepository
    {
        Task<IEnumerable<ReservaDto>> GetByUsuarioIdAsync(int usuarioId);

        Task<ReservaOperacionDto> CreateAsync(
            int usuarioId,
            CrearReservaDto dto);

        Task<ReservaOperacionDto> CancelAsync(
            int compraId,
            int usuarioId);
    }
}


