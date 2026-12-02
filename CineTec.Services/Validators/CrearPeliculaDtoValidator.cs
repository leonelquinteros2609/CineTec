using CineTec.Core.DTOs;
using FluentValidation;

namespace CineTec.Services.Validators
{
    /// <summary>
    /// Validador FluentValidation para creación y edición de películas (CU-09).
    /// </summary>
    public class CrearPeliculaDtoValidator : AbstractValidator<CrearPeliculaDto>
    {
        public CrearPeliculaDtoValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty()
                .WithMessage("El título de la película es obligatorio.")
                .MaximumLength(150)
                .WithMessage("El título no puede superar los 150 caracteres.");

            RuleFor(x => x.Clasificacion)
                .NotEmpty()
                .WithMessage("La clasificación es obligatoria.")
                .MaximumLength(10)
                .WithMessage("La clasificación no puede superar los 10 caracteres.");

            RuleFor(x => x.Genero)
                .NotEmpty()
                .WithMessage("El género es obligatorio.")
                .MaximumLength(50)
                .WithMessage("El género no puede superar los 50 caracteres.");

            RuleFor(x => x)
                .Must(x => x.GetDuracion() > 0)
                .WithMessage("La duración en minutos debe ser mayor a 0.");
        }
    }
}
