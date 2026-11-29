using System;
using System.Collections.Generic;
using System.Text;


namespace CineTec.Core.DTOs
{
    public class CrearReservaDto
    {
        public int FuncionId { get; set; }

        public List<int> ButacasIds { get; set; } = new();
    }
}

