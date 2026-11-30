namespace CineTec.Core.DTOs
{
    /// <summary>
    /// Credenciales para inicio de sesión (CU-02).
    /// </summary>
    public class LoginDto
    {
        /// <summary>Correo electrónico registrado.</summary>
        public string Correo { get; set; } = null!;

        /// <summary>Contraseña del usuario.</summary>
        public string Password { get; set; } = null!;
    }
}
