namespace CineTec.Api.Responses
{
    /// <summary>
    /// Estructura estándar de respuesta JSON para todos los endpoints de la API.
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string? Message { get; set; }
        public T? Data { get; set; }

        public ApiResponse(T? data, string? message = null, bool success = true)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> Fail(string message)
        {
            return new ApiResponse<T>(default, message, false);
        }
    }
}
