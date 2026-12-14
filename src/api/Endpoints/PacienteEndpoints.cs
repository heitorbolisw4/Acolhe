using System.Security.Claims;
using api.Data;
using api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

public record PacienteRequest(string Nome, string Telefone, string? Obs);


public static class PacienteEndpoints
{
    public static IEndpointRouteBuilder MapPacienteEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/paciente").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());

        group.MapPost("/criar", Criar);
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


    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}