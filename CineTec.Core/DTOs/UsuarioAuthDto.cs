using System;

namespace CineTec.Core.DTOs
{
    public class UsuarioAuthDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = null!;

        public string Correo { get; set; } = null!;

        public string Email => Correo;

        public string Rol { get; set; } = null!;
    }
}
