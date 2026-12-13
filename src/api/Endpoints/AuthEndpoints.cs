using api.Data;
using api.Domain;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using static api.Dto.AuthContracts;

namespace api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints( this IEndpointRouteBuilder app)
    {
        app.MapPost("/registrar", Register);
        app.MapPost("/login", Login);

        return app;
    }

    public static async Task<IResult> Register(UserRegisterRequest request, AppDbContext db, UserManager<IdentityUser<int>> userManager)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var user = new IdentityUser<int>
        {
            UserName = request.Email,
            Email = request.Email
        };
        var result = await userManager.CreateAsync(user, request.PasswordHash);
        if(!result.Succeeded)
            return Results.ValidationProblem( result.Errors.ToDictionary( e => e.Code, e => new[] {e.Description}));

        
        db.Psicologos.Add( Psicologo.Criar( request.Nome, request.Crp, user.Id));

        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Results.Created($"/psicologos/{user.Id}", null);
    }

    public static async Task<Results<Ok<AccessTokenResponse>, EmptyHttpResult,ProblemHttpResult>> Login( LoginRequest request, SignInManager<IdentityUser<int>> signInManager)
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;

        var result = await signInManager.PasswordSignInAsync(request.Email, request.Password, false, lockoutOnFailure: true );

        if( !result.Succeeded)
        {
            return TypedResults.Problem("Credenciais inválidas.", statusCode: StatusCodes.Status401Unauthorized);
        }
        
        return TypedResults.Empty;
    }
}