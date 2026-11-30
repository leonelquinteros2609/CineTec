namespace CineTec.Core.DTOs
{
    /// <summary>
    /// Datos requeridos para el registro de usuario (CU-01).
    /// </summary>
    public class UsuarioDto
    {
        /// <summary>Nombre completo del usuario.</summary>
        public string Nombre { get; set; } = null!;

        /// <summary>Correo electrónico único en el sistema (RN-01).</summary>
        public string Correo { get; set; } = null!;

        /// <summary>Contraseña de acceso.</summary>
        public string Password { get; set; } = null!;

        /// <summary>Rol opcional (Cliente, Administrador o Taquillero). Si se omite, se asigna «Cliente» (RN-02).</summary>
        public string? Rol { get; set; }
    }
}
