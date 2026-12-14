using System.Net;
using System.Net.Http.Json;
using api.Endpoints;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class PsicologoPacientesTests(AcolheApiFactory factory)
{
    private const string Url = "/psicologo/pacientes";

    [Fact]
    public async Task Listar_SemToken_Retorna401()
    {
        var client = factory.CreateClient();

        var resp = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Listar_SemPacientes_RetornaListaVazia()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var pacientes = await client.GetFromJsonAsync<List<PacienteResumoResponse>>(Url);

        Assert.NotNull(pacientes);
        Assert.Empty(pacientes);
    }

    [Fact]
    public async Task Listar_RetornaPacientesOrdenadosPorNome_MesmoSemConsulta()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        // criados fora de ordem de propósito
        var bruno = await client.CriarPacienteAsync("Bruno Lima");
        var ana = await client.CriarPacienteAsync("Ana Souza");

        var pacientes = await client.GetFromJsonAsync<List<PacienteResumoResponse>>(Url);

        Assert.Equal([ana, bruno], pacientes!.Select(p => p.Id));
        Assert.Equal("Ana Souza", pacientes![0].Nome);
        Assert.Equal("34999990000", pacientes![0].Telefone);
    }

    [Fact]
    public async Task Listar_NaoRetornaPacientesDeOutroPsicologo()
    {
        var outro = await factory.CriarPsicologoLogadoAsync();
        await outro.CriarPacienteAsync("Paciente Do Outro");

        var client = await factory.CriarPsicologoLogadoAsync();
        var meu = await client.CriarPacienteAsync();

        var pacientes = await client.GetFromJsonAsync<List<PacienteResumoResponse>>(Url);

        Assert.Equal([meu], pacientes!.Select(p => p.Id));
    }

    [Fact]
    public async Task Listar_FiltroNome_BuscaParteDoNomeSemDiferenciarMaiusculas()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var ana = await client.CriarPacienteAsync("Ana Souza");
        var mariana = await client.CriarPacienteAsync("Mariana Costa");
        await client.CriarPacienteAsync("Bruno Lima");

        var pacientes = await client.GetFromJsonAsync<List<PacienteResumoResponse>>($"{Url}?nome=ANA");

        Assert.Equal([ana, mariana], pacientes!.Select(p => p.Id));
    }

    [Fact]
    public async Task Listar_FiltroNomeComCuringa_NaoRetornaTodos()
    {
        // "%" digitado pelo usuário é texto, não curinga do ILIKE
        var client = await factory.CriarPsicologoLogadoAsync();
        await client.CriarPacienteAsync("Ana Souza");

        var pacientes = await client.GetFromJsonAsync<List<PacienteResumoResponse>>($"{Url}?nome={Uri.EscapeDataString("%")}");

        Assert.Empty(pacientes!);
    }
}
