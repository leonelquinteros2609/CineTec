using System;
using System.Collections.Generic;
using System.Text;


namespace CineTec.Core.DTOs
{
    public class ReservaOperacionDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public int StatusCode { get; set; }

        public ReservaCreadaDto? Data { get; set; }
    }
}

