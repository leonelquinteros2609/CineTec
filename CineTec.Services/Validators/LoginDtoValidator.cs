using CineTec.Core.DTOs;
using FluentValidation;

namespace CineTec.Services.Validators
{
    /// <summary>
    /// Validador FluentValidation para credenciales de inicio de sesión (CU-02).
    /// </summary>
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Correo)
                .NotEmpty()
                .WithMessage("El correo es obligatorio.")
                .EmailAddress()
                .WithMessage("El correo electrónico no tiene un formato válido.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("La contraseña es obligatoria.");
        }
    }
}
