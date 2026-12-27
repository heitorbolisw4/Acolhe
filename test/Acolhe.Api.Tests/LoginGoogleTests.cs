using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using api.Infrastructure;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class LoginGoogleTests(AcolheApiFactory factory)
{
    private const string Senha = "Senha@123";

    // região 07 para não bater com os CRPs dos ApiTestHelpers
    private static int _proximoCrp = 10000;

    private readonly HttpClient _client = factory.CreateClient();
    private readonly string _email = $"psi-{Guid.NewGuid():N}@teste.com";
    private readonly string _crp = $"07/{Interlocked.Increment(ref _proximoCrp)}";
    private readonly string _id = Guid.NewGuid().ToString("N");

    private string Credencial => $"{_id}|{_email}";

    private Task<HttpResponseMessage> Entrar(string? credencial = null)
        => _client.PostAsJsonAsync("/login/google", new { Credencial = credencial ?? Credencial });

    private Task<HttpResponseMessage> Registrar(string crp)
        => _client.PostAsJsonAsync("/registrar/google", new { Credencial, Nome = "Marisa Neme", Crp = crp });

    private Task<HttpResponseMessage> Vincular(string senha)
        => _client.PostAsJsonAsync("/login/google/vincular", new { Credencial, Senha = senha });

    private async Task RegistrarComSenha()
        => (await _client.PostAsJsonAsync("/registrar", new { Nome = "Marisa Neme", Email = _email, Crp = _crp, PasswordHash = Senha })).EnsureSuccessStatusCode();

    private async Task AssertTokenFunciona(HttpResponseMessage resp)
    {
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var token = await resp.Content.ReadFromJsonAsync<AccessTokenResponse>();
        var req = new HttpRequestMessage(HttpMethod.Get, "/psicologo/pacientes");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(req)).StatusCode);
    }

    [Fact]
    public async Task Entrar_CredencialInvalida_Retorna401()
        => Assert.Equal(HttpStatusCode.Unauthorized, (await Entrar("lixo")).StatusCode);

    [Fact]
    public async Task Entrar_SemConta_Retorna404ComDadosDoGoogle()
    {
        var resp = await Entrar();

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
        var problema = await resp.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(_email, problema!.Extensions["email"]!.ToString());
        Assert.Equal("Marisa Neme", problema.Extensions["nome"]!.ToString());
    }

    [Fact]
    public async Task Registrar_DevolveTokenEOProximoLoginEntraDireto()
    {
        await AssertTokenFunciona(await Registrar(_crp));
        await AssertTokenFunciona(await Entrar());
    }

    [Fact]
    public async Task Registrar_CrpInvalidoOuRepetido_Retorna400ENaoDeixaUsuarioCriado()
    {
        await RegistrarOutroPsicologo("07/99999");

        Assert.Equal(HttpStatusCode.BadRequest, (await Registrar("07-1")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Registrar("07/99999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Entrar()).StatusCode);
    }

    [Fact]
    public async Task Entrar_EmailJaTemSenha_Retorna409ENaoLigaSozinho()
    {
        await RegistrarComSenha();

        Assert.Equal(HttpStatusCode.Conflict, (await Entrar()).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Entrar()).StatusCode);
    }

    [Fact]
    public async Task Vincular_SenhaErrada_Retorna403ENaoLiga()
    {
        await RegistrarComSenha();

        Assert.Equal(HttpStatusCode.Forbidden, (await Vincular("Errada@123")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Entrar()).StatusCode);
    }

    [Fact]
    public async Task Vincular_SenhaCerta_LigaEOProximoLoginEntraDireto()
    {
        await RegistrarComSenha();

        await AssertTokenFunciona(await Vincular(Senha));
        await AssertTokenFunciona(await Entrar());
    }

    private async Task RegistrarOutroPsicologo(string crp)
        => (await _client.PostAsJsonAsync("/registrar", new { Nome = "Outra Pessoa", Email = $"psi-{Guid.NewGuid():N}@teste.com", Crp = crp, PasswordHash = Senha })).EnsureSuccessStatusCode();
}

// O validador de verdade, sem rede
public class GoogleTokenValidatorTests
{
    private static GoogleTokenValidator Criar(string? clientId)
        => new(new ConfigurationBuilder().AddInMemoryCollection([new("Google:ClientId", clientId)]).Build());

    [Fact]
    public async Task SemClientId_Lanca()
        => await Assert.ThrowsAsync<InvalidOperationException>(() => Criar(null).ValidarAsync("a.b.c"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("lixo")]
    public async Task TokenMalformado_RetornaNull(string? credencial)
        => Assert.Null(await Criar("app-de-teste").ValidarAsync(credencial));
}
