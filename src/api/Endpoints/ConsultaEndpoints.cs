using System.Security.Claims;
using api.Data;
using api.Domain;
using api.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

public record ConsultaRequest(DateTime Inicio, TimeSpan Duracao, string? Obs, int PacienteId);
public record RemarcarConsultaRequest(DateTime Inicio, TimeSpan Duracao, string? Obs);
public record RealizarConsultaRequest(decimal Valor);
public static class ConsultaEndpoints
{
    public static IEndpointRouteBuilder MapConsultaEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/consultas").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());
        group.MapPost("/criar", Criar);
        group.MapPost("/cancelar/{consultaId:int}", Cancelar);
        group.MapPost("/remarcar/{consultaId:int}", Remarcar);
        group.MapPost("/confirmar/{consultaId:int}", Confirmar);
        group.MapPost("/realizar/{consultaId:int}", Realizar);
        group.MapPost("/lembrete/{consultaId:int}", EnviarMensagem);
        return app;
    }



    private static async Task<IResult> Criar(AppDbContext db, ConsultaRequest request, ClaimsPrincipal user)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        // só aceita paciente do proprio psicologo (RF03); mesma resposta para paciente inexistente
        // e de outro psicologo, pra não revelar que o id existe
        var pacienteEhDoPsicologo = await db.Set<Paciente>().AnyAsync( p => p.Id == request.PacienteId && p.PsicologoId == psicologo.Id);
        if( !pacienteEhDoPsicologo )
            return Results.BadRequest("Paciente não Localizado");



        var consulta = Consulta.Criar(request.Inicio, request.Obs, psicologo.Id, request.PacienteId, request.Duracao);

        // conflito de horário é só com a agenda do proprio psicologo
        var conflita = await db.Set<Consulta>().AnyAsync( c => c.PsicologoId == psicologo.Id && c.Inicio < consulta.Fim && c.Fim > consulta.Inicio && c.Status != StatusConsulta.Cancelada);
        if(conflita)
            return Results.Conflict("Este horário nao esta disponivel");
        
        db.Add(consulta);
        await db.SaveChangesAsync();
        return Results.Created($"/consultas/{consulta.Id}", consulta.Id);

    }

    private static async Task<IResult> Remarcar(AppDbContext db, ClaimsPrincipal user, int consultaId, RemarcarConsultaRequest request)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        // só encontra consultas do psicólogo logado: as de outro psicólogo dão 404
        var consulta = await db.Set<Consulta>().FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if( consulta is null)
        {
            return Results.NotFound("Consulta não localizada");
        }

        var conflita = await db.Set<Consulta>().AnyAsync(c => c.Id != consultaId && c.PsicologoId == psicologo.Id && request.Inicio < c.Fim && request.Inicio.Add(request.Duracao) > c.Inicio  && c.Status != StatusConsulta.Cancelada );

        if(conflita)
            return Results.Conflict("Este horário nao esta disponivel");
        
        consulta.Remarcar(request.Inicio, request.Duracao, request.Obs);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
    private static async Task<IResult> Confirmar(AppDbContext db, ClaimsPrincipal user, int consultaId)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        // só encontra consultas do psicólogo logado: as de outro psicólogo dão 404
        var consulta = await db.Set<Consulta>().FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if(consulta is null)
            return Results.NotFound("Consulta não localizada");

        consulta.Confirmar();
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static async Task<IResult> Realizar(AppDbContext db, ClaimsPrincipal user, int consultaId, RealizarConsultaRequest request)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        var consulta = await db.Set<Consulta>().FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if(consulta is null)
            return Results.NotFound("Consulta não localizada");

        consulta.Realizar();

        var pagamento = Pagamento.Criar(consulta.Id, request.Valor);
        
        db.Add(pagamento);
        await db.SaveChangesAsync();
        return Results.Created($"/pagamento/{pagamento.Id}", pagamento.Id);

        
    }

    // cancelar uma consulta
    private static async Task<IResult> Cancelar(AppDbContext db, ClaimsPrincipal user, int consultaId)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");

        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        // só encontra consultas do psicólogo logado: as de outro psicólogo dão 404
        var consulta = await db.Set<Consulta>().FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if( consulta is null)
        {
            return Results.NotFound("Consulta não localizada");
        }

        consulta.Cancelar();
        await db.SaveChangesAsync();
        return Results.NoContent();

    }

    private static async Task<IResult> EnviarMensagem(AppDbContext db, ClaimsPrincipal user, int consultaId)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");
        
        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        var consulta = await db.Set<Consulta>().Include(c => c.Paciente).FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if( consulta is null)
        {
            return Results.NotFound("Consulta não localizada");
        }

        var res = MensagemWhatsApp.Montar(consulta);
        string url = MensagemWhatsApp.Link(consulta.Paciente!.Telefone, res);
        return Results.Ok(new { url });
    }


    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}