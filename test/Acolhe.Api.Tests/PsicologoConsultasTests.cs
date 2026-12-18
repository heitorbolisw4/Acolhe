using System.Net;
using System.Net.Http.Json;
using api.Endpoints;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class PsicologoConsultasTests(AcolheApiFactory factory)
{
    private const string Url = "/psicologo/consultas";

    // amanhã ao meio-dia em UTC: sempre no futuro, como o domínio exige
    private static readonly DateTime Base = DateTime.UtcNow.Date.AddDays(1).AddHours(12);

    [Fact]
    public async Task Listar_SemToken_Retorna401()
    {
        var client = factory.CreateClient();

        var resp = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Listar_SemConsultas_RetornaListaVazia()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>(Url);

        Assert.NotNull(consultas);
        Assert.Empty(consultas);
    }

    [Fact]
    public async Task Listar_RetornaConsultasDaMaisRecenteParaAMaisAntiga_ComNomeDoPaciente()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync("Ana Souza");
        // criadas fora de ordem de propósito
        var antes = await client.CriarConsultaAsync(pacienteId, Base);
        var depois = await client.CriarConsultaAsync(pacienteId, Base.AddDays(2));

        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>(Url);

        Assert.Equal([depois, antes], consultas!.Select(c => c.Id));
        Assert.All(consultas!, c => Assert.Equal("Ana Souza", c.PacienteNome));
        Assert.Equal(Base.AddHours(1), consultas![1].Fim.ToUniversalTime());
    }

    [Fact]
    public async Task Listar_NaoRetornaConsultasDeOutroPsicologo()
    {
        var outro = await factory.CriarPsicologoLogadoAsync();
        var pacienteDoOutro = await outro.CriarPacienteAsync();
        await outro.CriarConsultaAsync(pacienteDoOutro, Base);

        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var minha = await client.CriarConsultaAsync(pacienteId, Base);

        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>(Url);

        Assert.Equal([minha], consultas!.Select(c => c.Id));
    }

    [Fact]
    public async Task Listar_FiltroDeAte_RetornaSoConsultasNoPeriodo()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        await client.CriarConsultaAsync(pacienteId, Base);
        var dentro = await client.CriarConsultaAsync(pacienteId, Base.AddDays(5));
        await client.CriarConsultaAsync(pacienteId, Base.AddDays(10));

        var de = Base.AddDays(4).ToString("O");
        var ate = Base.AddDays(6).ToString("O");
        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>($"{Url}?de={Uri.EscapeDataString(de)}&ate={Uri.EscapeDataString(ate)}");

        Assert.Equal([dentro], consultas!.Select(c => c.Id));
    }

    [Fact]
    public async Task Listar_FiltroDataSemFuso_NaoQuebra()
    {
        // "?de=2026-12-01" chega com Kind Unspecified, que o Npgsql recusa em coluna timestamptz
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var id = await client.CriarConsultaAsync(pacienteId, Base.AddDays(1));

        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>($"{Url}?de={Base:yyyy-MM-dd}");

        Assert.Equal([id], consultas!.Select(c => c.Id));
    }

    [Fact]
    public async Task Listar_FiltroStatus_RetornaSoOStatusPedido()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        await client.CriarConsultaAsync(pacienteId, Base); // nasce Pendente

        var pendentes = await client.GetFromJsonAsync<List<ConsultaResponse>>($"{Url}?status=Pendente");
        var confirmadas = await client.GetFromJsonAsync<List<ConsultaResponse>>($"{Url}?status=Confirmada");

        Assert.Single(pendentes!);
        Assert.Empty(confirmadas!);
    }

    [Fact]
    public async Task Listar_DeMaiorQueAte_Retorna400()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var resp = await client.GetAsync($"{Url}?de=2026-12-20&ate=2026-12-10");

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
