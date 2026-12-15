using System.Security.Claims;
using api.Data;
using api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

public record ConsultaRequest(DateTime Inicio, TimeSpan Duracao, string? Obs, int PacienteId);

public static class ConsultaEndpoints
{
    public static IEndpointRouteBuilder MapConsultaEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/consultas").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());
        group.MapPost("/criar", Criar);
        group.MapPost("/cancelar/{consultaId:int}", Cancelar);
        return app;
    }



    private static async Task<IResult> Criar(AppDbContext db, ConsultaRequest request, ClaimsPrincipal user)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicoId = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicoId is null)
            return Results.BadRequest("Psicologo não Localizado");

        // só aceita paciente do proprio psicologo (RF03); mesma resposta para paciente inexistente
        // e de outro psicologo, pra não revelar que o id existe
        var pacienteEhDoPsicologo = await db.Set<Paciente>().AnyAsync( p => p.Id == request.PacienteId && p.PsicologoId == psicoId.Id);
        if( !pacienteEhDoPsicologo )
            return Results.BadRequest("Paciente não Localizado");



        var consulta = Consulta.Criar(request.Inicio, request.Obs, psicoId.Id, request.PacienteId, request.Duracao);

        // conflito de horário é só com a agenda do proprio psicologo
        var conflita = await db.Set<Consulta>().AnyAsync( c => c.PsicologoId == psicoId.Id && c.Inicio < consulta.Fim && c.Fim > consulta.Inicio);
        if(conflita)
            return Results.Conflict("Este horário nao esta disponivel");
        
        db.Add(consulta);
        await db.SaveChangesAsync();
        return Results.Created($"/consultas/{consulta.Id}", consulta.Id);

    }


    // cancelar uma consulta
    private static async Task<IResult> Cancelar(AppDbContext db, ClaimsPrincipal user, int consultaId)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicoId = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicoId is null)
            return Results.BadRequest("Psicologo não Localizado");


        var consulta = db.Set<Consulta>().FirstOrDefault( c => c.Id == consultaId );
        if( consulta is null)
        {
            return Results.NotFound("Consulta não localizada");
        }

        consulta.Cancelar();
        await db.SaveChangesAsync();
        return Results.NoContent();

    }


    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}