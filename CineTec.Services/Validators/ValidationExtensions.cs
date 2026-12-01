using CineTec.Core.Exceptions;
using FluentValidation;

namespace CineTec.Services.Validators
{
    /// <summary>
    /// Extensión compartida para ejecutar FluentValidation y lanzar BusinessException ante errores.
    /// </summary>
    public static class ValidationExtensions
    {
        public static async Task EnsureValidAsync<T>(this IValidator<T> validator, T instance, int statusCode = 400)
        {
            if (instance == null)
            {
                throw new BusinessException("El cuerpo de la solicitud es obligatorio.", statusCode);
            }

            var result = await validator.ValidateAsync(instance);
            if (!result.IsValid)
            {
                var errores = string.Join(" ", result.Errors.Select(e => e.ErrorMessage));
                throw new BusinessException(errores, statusCode);
            }
        }
    }
}
