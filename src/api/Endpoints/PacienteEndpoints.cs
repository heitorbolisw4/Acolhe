using System.Security.Claims;
using api.Data;
using api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

public record PacienteRequest(string Nome, string Telefone, string? Obs);
public record ConsultaResumoResponse(int Id, DateTime Inicio, DateTime Fim, StatusConsulta Status, string? Obs);
// RF07: dados do paciente + próximas consultas + histórico
public record PerfilPacienteResponse(int Id, string Nome, string Telefone, string? Obs, List<ConsultaResumoResponse> ProximasConsultas, List<ConsultaResumoResponse> Historico);


public static class PacienteEndpoints
{
    public static IEndpointRouteBuilder MapPacienteEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/paciente").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());

        group.MapPost("/criar", Criar);
        group.MapPut("/editar/{pacienteId:int}", Editar);
        group.MapGet("/{pacienteId:int}", Perfil);
        return app;
    }





    private static async Task<IResult> Criar(AppDbContext db, ClaimsPrincipal user, PacienteRequest request)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        if( string.IsNullOrWhiteSpace(request.Nome) || string.IsNullOrWhiteSpace(request.Telefone))
        {
            return Results.BadRequest("Nome e Telefone deve ser preenchido");
        }
        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if( psicologo is null )
            return Results.BadRequest("Psicologo não Localizado");

        var paciente = Paciente.Criar(request.Nome, request.Telefone, request.Obs, psicologo.Id);
        db.Add(paciente);
        await db.SaveChangesAsync();
        return Results.Created($"{paciente.Id}", paciente.Id);
    }

    private static async Task<IResult> Editar(AppDbContext db, ClaimsPrincipal user, int pacienteId, PacienteRequest request)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if( psicologo is null )
            return Results.BadRequest("Psicologo não Localizado");

        // só encontra pacientes do psicólogo logado (RF03): os de outro psicólogo dão 404
        var paciente = await db.Set<Paciente>().FirstOrDefaultAsync( p => p.Id == pacienteId && p.PsicologoId == psicologo.Id);
        if( paciente is null )
            return Results.NotFound("Paciente não localizado");

        paciente.Editar(request.Nome, request.Telefone, request.Obs);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }


    // RF07: GET /paciente/{pacienteId}
    private static async Task<IResult> Perfil(AppDbContext db, ClaimsPrincipal user, int pacienteId)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if( psicologo is null )
            return Results.BadRequest("Psicologo não Localizado");

        // só encontra pacientes do psicólogo logado (RF03): os de outro psicólogo dão 404
        var paciente = await db.Set<Paciente>().AsNoTracking().FirstOrDefaultAsync( p => p.Id == pacienteId && p.PsicologoId == psicologo.Id);
        if( paciente is null )
            return Results.NotFound("Paciente não localizado");

        var consultas = await db.Set<Consulta>().AsNoTracking()
            .Where( c => c.PacienteId == paciente.Id && c.PsicologoId == psicologo.Id)
            .Select( c => new ConsultaResumoResponse(c.Id, c.Inicio, c.Fim, c.Status, c.Obs))
            .ToListAsync();

        // próximas: ainda vão acontecer e não foram canceladas, da mais perto pra mais longe
        // histórico: todo o resto (passadas, realizadas e canceladas), da mais recente pra mais antiga
        var agora = DateTime.UtcNow;
        var ehProxima = (ConsultaResumoResponse c) => c.Inicio >= agora && c.Status is StatusConsulta.Pendente or StatusConsulta.Confirmada;

        var proximas = consultas.Where(ehProxima).OrderBy( c => c.Inicio).ToList();
        var historico = consultas.Where( c => !ehProxima(c)).OrderByDescending( c => c.Inicio).ToList();

        return Results.Ok(new PerfilPacienteResponse(paciente.Id, paciente.Nome, paciente.Telefone, paciente.Observacoes, proximas, historico));
    }

    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}