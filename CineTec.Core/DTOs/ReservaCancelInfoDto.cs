namespace CineTec.Core.DTOs
{
    /// <summary>
    /// Datos de la reserva y de la función necesarios para validar las reglas de cancelación.
    /// </summary>
    public class ReservaCancelInfoDto
    {
        public int CompraId { get; set; }
        public int UsuarioId { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime? FechaHoraInicio { get; set; }
        public DateTime FechaHoraActual { get; set; }
    }
}
