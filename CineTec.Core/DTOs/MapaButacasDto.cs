using System.Collections.Generic;

namespace CineTec.Core.DTOs
{
    /// <summary>
    /// Mapa completo de butacas y disponibilidad para una función específica.
    /// </summary>
    public class MapaButacasDto
    {
        public int FuncionId { get; set; }
        public string PeliculaTitulo { get; set; } = string.Empty;
        public string Sala { get; set; } = string.Empty;
        public int Filas { get; set; }
        public int Columnas { get; set; }
        public List<ButacaEstadoDto> Butacas { get; set; } = new();
    }
}
