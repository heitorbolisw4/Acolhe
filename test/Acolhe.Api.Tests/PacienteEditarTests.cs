using System.Net;
using System.Net.Http.Json;
using api.Endpoints;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class PacienteEditarTests(AcolheApiFactory factory)
{
    private static string Url(int pacienteId) => $"/paciente/editar/{pacienteId}";

    [Fact]
    public async Task Editar_SemToken_Retorna401()
    {
        var client = factory.CreateClient();

        var resp = await client.PutAsJsonAsync(Url(1), new PacienteRequest("Maria Souza", "34999990000", null));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Editar_PacienteProprio_Retorna204EAtualiza()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync("José de Oliveira");

        var resp = await client.PutAsJsonAsync(Url(pacienteId), new PacienteRequest("Maria  Souza", "(11) 98888-7777", "nova obs"));

        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>($"/paciente/{pacienteId}");
        Assert.Equal("Maria Souza", perfil!.Nome);
        Assert.Equal("11988887777", perfil.Telefone);
        Assert.Equal("nova obs", perfil.Obs);
    }

    [Fact]
    public async Task Editar_TelefoneSemDDD_Retorna400ENaoAltera()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync("José de Oliveira");

        var resp = await client.PutAsJsonAsync(Url(pacienteId), new PacienteRequest("Maria Souza", "98888777", null));

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>($"/paciente/{pacienteId}");
        Assert.Equal("José de Oliveira", perfil!.Nome);
        Assert.Equal("34999990000", perfil.Telefone);
    }

    [Fact]
    public async Task Editar_PacienteInexistente_Retorna404()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var resp = await client.PutAsJsonAsync(Url(999_999), new PacienteRequest("Maria Souza", "34999990000", null));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Editar_PacienteDeOutroPsicologo_Retorna404ENaoAltera()
    {
        var dono = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await dono.CriarPacienteAsync("José de Oliveira");

        var intruso = await factory.CriarPsicologoLogadoAsync();
        var resp = await intruso.PutAsJsonAsync(Url(pacienteId), new PacienteRequest("Nome Trocado", "34999990000", null));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
        var perfil = await dono.GetFromJsonAsync<PerfilPacienteResponse>($"/paciente/{pacienteId}");
        Assert.Equal("José de Oliveira", perfil!.Nome);
    }
}
