using System;
using System.Collections.Generic;
using System.Text;


namespace CineTec.Core.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;

        public UsuarioAuthDto Usuario { get; set; } = null!;
    }
}

