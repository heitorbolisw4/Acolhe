using System.Security.Claims;
using api.Data;
using api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

// Forma é anulável só pra devolver 400 quando não vier no corpo (sem isso viraria Pix, o valor 0)
public record PagamentoRequest(DateTime Data, FormaPagamento? Forma);
// Data e Forma são null enquanto o pagamento estiver em aberto
public record PagamentoResponse(int Id, int ConsultaId, StatusPagamento Status,decimal Valor, DateTime? Data, FormaPagamento? Forma);


public static class PagamentoEndpoints
{
    public static IEndpointRouteBuilder MapPagamentoEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/pagamento").RequireAuthorization( p => p.AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());
        group.MapGet("/", ListarTodos);
        group.MapPost("/quitar/{pagamentoId:int}", Registrar);

        return app;
    }




    private static async Task<IResult> Registrar(AppDbContext db, ClaimsPrincipal user, PagamentoRequest request, int pagamentoId)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");
        
        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        var pagamento  = await db.Set<Pagamento>().FirstOrDefaultAsync( p => p.Id == pagamentoId && p.Consulta!.PsicologoId == psicologo.Id);

        if(pagamento is null)
            return Results.NotFound("Pagamento não Localizado");

        if(request.Forma is null)
            return Results.BadRequest("Forma de pagamento deve ser informada");
        
        pagamento.QuitarPagamento(request.Data, request.Forma.Value);
        await db.SaveChangesAsync();
        return Results.Ok();
    }

    // GET /pagamento?status=EmAberto
    private static async Task<IResult> ListarTodos(AppDbContext db, ClaimsPrincipal user, StatusPagamento? status)
    {
        var currentUser = GetCurrentUser(user);
        if( currentUser is null )
            return Results.BadRequest("Não deu para processar sua requisição");
        
        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == currentUser);
        if(psicologo is null)
            return Results.BadRequest("Psicologo não Localizado");

        // só os pagamentos de consultas do psicologo logado
        var query = db.Set<Pagamento>().AsNoTracking().Where( p => p.Consulta!.PsicologoId == psicologo.Id);

        if( status is not null )
            query = query.Where( p => p.Status == status);

        // mais recentes primeiro, pela data da consulta
        var pagamentos = await query
            .OrderByDescending( p => p.Consulta!.Inicio)
            .Select( p => new PagamentoResponse(p.Id, p.ConsultaId, p.Status, p.Valor, p.PagoEm, p.Forma))
            .ToListAsync();

        return Results.Ok(pagamentos);
    }
    


    // helper pra identificar o usuario atual
    private static int? GetCurrentUser(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return userIdClaim is not null && int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}