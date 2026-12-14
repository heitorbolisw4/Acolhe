using System.Security.Claims;
using api.Data;
using api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

public record ConsultaResponse(
    int Id,
    DateTime Inicio,
    DateTime Fim,
    StatusConsulta Status,
    string? Obs,
    int PacienteId,
    string? PacienteNome);

public static class PsicologoEndpoints
{
    public static IEndpointRouteBuilder MapPsicologoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/psicologo").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());

        group.MapGet("/consultas", ListarConsultas);
        return app;
    }

    // GET /psicologo/consultas?de=2026-12-01&ate=2026-12-31&status=Confirmada
    private static async Task<IResult> ListarConsultas(AppDbContext db, ClaimsPrincipal user, DateTime? de, DateTime? ate, StatusConsulta? status)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if( psicologo is null )
            return Results.BadRequest("Psicologo não Localizado");

        if( de is not null && ate is not null && de > ate )
            return Results.BadRequest("A data inicial deve ser anterior à data final");

        // só as consultas do psicologo logado
        var query = db.Set<Consulta>().AsNoTracking().Where( c => c.PsicologoId == psicologo.Id);

        // coluna é timestamptz: o Npgsql recusa DateTime sem Kind (ex.: "?de=2026-12-01"), então converte pra UTC
        if( de is not null )
        {
            var deUtc = de.Value.ToUniversalTime();
            query = query.Where( c => c.Inicio >= deUtc);
        }
        if( ate is not null )
        {
            var ateUtc = ate.Value.ToUniversalTime();
            query = query.Where( c => c.Inicio <= ateUtc);
        }
        if( status is not null )
            query = query.Where( c => c.Status == status);

        var consultas = await query
            .OrderBy( c => c.Inicio)
            .Select( c => new ConsultaResponse(c.Id, c.Inicio, c.Fim, c.Status, c.Obs, c.PacienteId, c.Paciente!.Nome))
            .ToListAsync();

        return Results.Ok(consultas);
    }


    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
