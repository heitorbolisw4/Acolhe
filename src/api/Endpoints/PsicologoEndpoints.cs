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


public record PacienteResponse( int Id, string Nome, string? Obs);

public record PacienteResumoResponse(int Id, string Nome, string Telefone);

public static class PsicologoEndpoints
{
    public static IEndpointRouteBuilder MapPsicologoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/psicologo").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());

        group.MapGet("/consultas", ListarConsultas);
        group.MapGet("/pacientes", ListarPacientes);
        group.MapGet("/pacientes/all", ListarTodos);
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

        // da mais recente para a mais antiga
        var consultas = await query
            .OrderByDescending( c => c.Inicio)
            .Select( c => new ConsultaResponse(c.Id, c.Inicio, c.Fim, c.Status, c.Obs, c.PacienteId, c.Paciente!.Nome))
            .ToListAsync();

        return Results.Ok(consultas);
    }

    // GET /psicologo/pacientes?nome=ana
    private static async Task<IResult> ListarPacientes(AppDbContext db, ClaimsPrincipal user, string? nome)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if( psicologo is null )
            return Results.BadRequest("Psicologo não Localizado");

        // só os pacientes do psicologo logado
        var query = db.Set<Paciente>().AsNoTracking().Where( p => p.PsicologoId == psicologo.Id);

        // busca por parte do nome, sem diferenciar maiúsculas (RF05)
        if( !string.IsNullOrWhiteSpace(nome) )
        {
            var termo = $"%{EscapeLike(nome.Trim())}%";
            query = query.Where( p => EF.Functions.ILike(p.Nome, termo, "\\"));
        }

        // Observacoes ficam de fora da listagem: é dado sensível, vai só no perfil do paciente
        var pacientes = await query
            .OrderBy( p => p.Nome)
            .Select( p => new PacienteResumoResponse(p.Id, p.Nome, p.Telefone))
            .ToListAsync();

        return Results.Ok(pacientes);
    }

    private static async Task<IResult> ListarTodos(AppDbContext db, ClaimsPrincipal user)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");


        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if( psicologo is null )
            return Results.BadRequest("Psicologo não Localizado");


        var pacientes =  await db.Set<Paciente>().Where(p => p.PsicologoId == psicologo.Id).Select( p => ToResponse(p)
        ).ToListAsync();

        return Results.Ok(pacientes);




    }
    
    private static PacienteResponse ToResponse(Paciente paciente)
    {
        return new PacienteResponse(paciente.Id, paciente.Nome, paciente.Observacoes);
    }
    // impede que % e _ digitados pelo usuário virem curinga no ILIKE
    private static string EscapeLike(string valor)
        => valor.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
