using CineTec.Api.Responses;
using CineTec.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CineTec.Api.Filters
{
    /// <summary>
    /// Filtro global de excepciones que captura BusinessException y errores no controlados
    /// devolviendo un JSON estandarizado mediante ApiResponse.
    /// </summary>
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            if (context.Exception is BusinessException businessEx)
            {
                context.Result = new ObjectResult(ApiResponse<object>.Fail(businessEx.Message))
                {
                    StatusCode = businessEx.StatusCode
                };
                context.ExceptionHandled = true;
                return;
            }

            _logger.LogError(context.Exception, "Error no controlado en la solicitud HTTP.");

            context.Result = new ObjectResult(
                ApiResponse<object>.Fail("Ocurrió un error interno en el servidor."))
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
            context.ExceptionHandled = true;
        }
    }
}
