namespace CineTec.Core.Exceptions
{
    /// <summary>
    /// Excepción personalizada para violaciones de reglas de negocio y validaciones de entrada.
    /// </summary>
    public class BusinessException : Exception
    {
        public int StatusCode { get; }

        public BusinessException(string message, int statusCode = 400)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
