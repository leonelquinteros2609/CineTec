using System;
using System.Collections.Generic;
using System.Text;


namespace CineTec.Core.DTOs
{
    public class ReservaCreadaDto
    {
        public int CompraId { get; set; }

        public int FuncionId { get; set; }

        public string PeliculaTitulo { get; set; } = string.Empty;

        public string SalaNombre { get; set; } = string.Empty;

        public DateTime FechaHoraInicio { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;

        public List<string> Butacas { get; set; } = new();
    }
}

