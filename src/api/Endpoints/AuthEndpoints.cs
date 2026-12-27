using api.Data;
using api.Domain;
using api.Infrastructure;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using static api.Dto.AuthContracts;

namespace api.Endpoints;

public static class AuthEndpoints
{
    private const string Google = "Google";

    public static IEndpointRouteBuilder MapAuthEndpoints( this IEndpointRouteBuilder app)
    {
        app.MapPost("/registrar", Register);
        app.MapPost("/login", Login);
        app.MapPost("/login/google", LoginGoogle);
        app.MapPost("/login/google/vincular", VincularGoogle);
        app.MapPost("/registrar/google", RegisterGoogle);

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

    // Conta Google já ligada → token de acesso, igual ao /login.
    // 409: o e-mail já tem conta com senha. 404: ainda não tem conta (falta o CRP).
    public static async Task<IResult> LoginGoogle(GoogleLoginRequest request, IGoogleTokenValidator validador, UserManager<IdentityUser<int>> userManager, SignInManager<IdentityUser<int>> signInManager)
    {
        var conta = await validador.ValidarAsync(request.Credencial);
        if( conta is null )
            return CredencialGoogleInvalida();

        var user = await userManager.FindByLoginAsync(Google, conta.Id);
        if( user is not null )
            return await Entrar(user, signInManager);

        var dados = new Dictionary<string, object?> { ["email"] = conta.Email, ["nome"] = conta.Nome };

        // Não liga sozinho: o /registrar não confirma e-mail, então a conta com senha pode
        // ter sido criada por outra pessoa. Quem liga prova que sabe a senha (VincularGoogle).
        if( await userManager.FindByEmailAsync(conta.Email) is not null )
            return Results.Problem("Este e-mail já tem uma conta com senha.", statusCode: StatusCodes.Status409Conflict, extensions: dados);

        return Results.Problem("Ainda não há conta para este Google.", statusCode: StatusCodes.Status404NotFound, extensions: dados);
    }

    // Liga o Google a uma conta que já existe com o mesmo e-mail, mediante a senha dela
    public static async Task<IResult> VincularGoogle(GoogleVincularRequest request, IGoogleTokenValidator validador, UserManager<IdentityUser<int>> userManager, SignInManager<IdentityUser<int>> signInManager)
    {
        var conta = await validador.ValidarAsync(request.Credencial);
        if( conta is null )
            return CredencialGoogleInvalida();

        var user = await userManager.FindByEmailAsync(conta.Email);
        if( user is null )
            return SenhaInvalida();

        var senha = await signInManager.CheckPasswordSignInAsync(user, request.Senha, lockoutOnFailure: true);
        if( !senha.Succeeded )
            return SenhaInvalida();

        var vinculo = await userManager.AddLoginAsync(user, new UserLoginInfo(Google, conta.Id, Google));
        if( !vinculo.Succeeded )
            return Results.Problem("Este Google já está ligado a uma conta.", statusCode: StatusCodes.Status409Conflict);

        return await Entrar(user, signInManager);
    }

    // Primeiro acesso com Google: e-mail vem do token; nome e CRP, do formulário. Já devolve o token de acesso.
    public static async Task<IResult> RegisterGoogle(GoogleRegisterRequest request, IGoogleTokenValidator validador, AppDbContext db, UserManager<IdentityUser<int>> userManager, SignInManager<IdentityUser<int>> signInManager)
    {
        var conta = await validador.ValidarAsync(request.Credencial);
        if( conta is null )
            return CredencialGoogleInvalida();

        await using var tx = await db.Database.BeginTransactionAsync();
        var user = new IdentityUser<int>
        {
            UserName = conta.Email,
            Email = conta.Email,
            EmailConfirmed = true   // o Google já confirmou
        };
        var result = await userManager.CreateAsync(user);
        if( result.Succeeded )
            result = await userManager.AddLoginAsync(user, new UserLoginInfo(Google, conta.Id, Google));
        if( !result.Succeeded )
            return Results.ValidationProblem( result.Errors.ToDictionary( e => e.Code, e => new[] {e.Description}));

        var psicologo = Psicologo.Criar( request.Nome, request.Crp, user.Id);
        if( await db.Psicologos.AnyAsync( p => p.Crp == psicologo.Crp) )
            return Results.Problem("Este CRP já tem uma conta.", statusCode: StatusCodes.Status400BadRequest);

        db.Psicologos.Add(psicologo);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return await Entrar(user, signInManager);
    }

    // O handler do bearer escreve o AccessTokenResponse direto na resposta
    private static async Task<IResult> Entrar(IdentityUser<int> user, SignInManager<IdentityUser<int>> signInManager)
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
        await signInManager.SignInAsync(user, isPersistent: false);
        return Results.Empty;
    }

    private static IResult CredencialGoogleInvalida()
        => Results.Problem("Login do Google inválido ou expirado.", statusCode: StatusCodes.Status401Unauthorized);

    // 403 para o front separar "senha errada" de "token do Google expirou" (401)
    private static IResult SenhaInvalida()
        => Results.Problem("Senha inválida.", statusCode: StatusCodes.Status403Forbidden);
}
