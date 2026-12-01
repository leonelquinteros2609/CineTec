using System.Net;

namespace CineTec.Core.Exceptions
{
    /// <summary>
    /// Excepción de negocio personalizada para reglas de negocio y validaciones.
    /// </summary>
    public class BusinessException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public object? Details { get; }

        public BusinessException(
            string message,
            HttpStatusCode statusCode = HttpStatusCode.BadRequest,
            object? details = null)
            : base(message)
        {
            StatusCode = statusCode;
            Details = details;
        }

        public BusinessException(string message, int statusCode, object? details = null)
            : this(message, (HttpStatusCode)statusCode, details)
        {
        }
    }
}
