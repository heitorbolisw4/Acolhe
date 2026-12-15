using api.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace api.Infrastructure;

// Converte regras de domínio violadas (DomainException) em 400 ProblemDetails.
// Qualquer outra exceção segue para o UseExceptionHandler padrão (500 + log).
public class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DomainException)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Requisição inválida",
                Detail = exception.Message
            }
        });
    }
}
