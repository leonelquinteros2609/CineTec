using System;

namespace CineTec.Core.DTOs.Reporteria
{
    public class OcupacionFuncionDto
    {
        public int FuncionId { get; set; }
        public string PeliculaTitulo { get; set; } = string.Empty;
        public string SalaNombre { get; set; } = string.Empty;
        public DateTime FechaHoraInicio { get; set; }
        public int TotalButacas { get; set; }
        public int ButacasOcupadas { get; set; }
        public decimal PorcentajeOcupacion { get; set; }
    }
}
