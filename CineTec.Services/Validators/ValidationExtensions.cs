using CineTec.Core.Exceptions;
using FluentValidation;
using System.Net;

namespace CineTec.Services.Validators
{
    /// <summary>
    /// Extensión compartida para ejecutar FluentValidation y lanzar BusinessException ante errores.
    /// </summary>
    public static class ValidationExtensions
    {
        public static async Task EnsureValidAsync<T>(
            this IValidator<T> validator,
            T instance,
            HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            if (instance == null)
            {
                throw new BusinessException("El cuerpo de la solicitud es obligatorio.", statusCode);
            }

            var validationResult = await validator.ValidateAsync(instance);
            if (!validationResult.IsValid)
            {
                var errores = validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    error = e.ErrorMessage
                });

                throw new BusinessException(
                    message: "Error de validación",
                    statusCode: statusCode,
                    details: errores);
            }
        }
    }
}
