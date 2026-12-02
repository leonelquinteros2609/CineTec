using System.Collections.Generic;

namespace CineTec.Core.DTOs
{
    /// <summary>
    /// Datos requeridos para crear una reserva de butacas (CU-06).
    /// </summary>
    public class CrearReservaDto
    {
        /// <summary>Identificador de la función activa a reservar.</summary>
        public int FuncionId { get; set; }

        /// <summary>Lista de identificadores de butacas pertenecientes a la sala de la función.</summary>
        public List<int> ButacasIds { get; set; } = new();
    }
}
