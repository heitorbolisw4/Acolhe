using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api.Infrastructure;

// RF09 garantido pelo banco: a exclusion constraint consulta_sem_sobreposicao recusa
// consultas sobrepostas do mesmo psicólogo, inclusive quando duas requisições passam
// juntas pela checagem do C#. O Postgres devolve 23P01 (exclusion_violation): vira 409.
public class ConflitoDeHorarioHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // o EF embrulha o erro do Postgres numa DbUpdateException
        if (exception is not DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation } })
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflito de horário",
                Detail = "Este horário nao esta disponivel"
            }
        });
    }
}
