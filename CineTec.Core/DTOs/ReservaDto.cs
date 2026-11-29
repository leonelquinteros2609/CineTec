using System;
using System.Collections.Generic;
using System.Text;


namespace CineTec.Core.DTOs
{
    public class ReservaDto
    {
        public int CompraId { get; set; }

        public DateTime? FechaCompra { get; set; }

        public decimal Total { get; set; }

        public string? Estado { get; set; }

        public int FuncionId { get; set; }

        public string PeliculaTitulo { get; set; } = null!;

        public string SalaNombre { get; set; } = null!;

        public DateTime FechaHoraInicio { get; set; }

        public DateTime FechaHoraFin { get; set; }

        public string Butacas { get; set; } = string.Empty;
    }
}
