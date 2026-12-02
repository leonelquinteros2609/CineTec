using CineTec.Core.DTOs;
using FluentValidation;

namespace CineTec.Services.Validators
{
    /// <summary>
    /// Validador FluentValidation para la creación de reservas de butacas (CU-06).
    /// </summary>
    public class CrearReservaDtoValidator : AbstractValidator<CrearReservaDto>
    {
        public CrearReservaDtoValidator()
        {
            RuleFor(x => x.FuncionId)
                .GreaterThan(0)
                .WithMessage("El identificador de la función debe ser mayor a 0.");

            RuleFor(x => x.ButacasIds)
                .NotEmpty()
                .WithMessage("Debe seleccionar al menos una butaca.")
                .Must(ids => ids != null && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count)
                .WithMessage("Los identificadores de butacas no son válidos o están repetidos.");
        }
    }
}
