using System;
using System.Collections.Generic;
using System.Text;

namespace CineTec.Core.DTOs
{
    public class UsuarioAuthDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = null!;

        public string Correo { get; set; } = null!;

        public string Rol { get; set; } = null!;
    }
}

