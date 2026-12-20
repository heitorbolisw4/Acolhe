using System.Net;
using System.Net.Http.Json;
using api.Endpoints;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class ConsultaRemarcarTests(AcolheApiFactory factory)
{
    // amanhã ao meio-dia em UTC: sempre no futuro, como o domínio exige
    private static readonly DateTime Base = DateTime.UtcNow.Date.AddDays(1).AddHours(12);

    private static Task<HttpResponseMessage> RemarcarAsync(HttpClient client, int consultaId, DateTime inicio, string? obs = null)
        => client.PostAsJsonAsync($"/consultas/remarcar/{consultaId}", new { Inicio = inicio, Duracao = TimeSpan.FromHours(1), Obs = obs });

    private static async Task<ConsultaResponse> BuscarConsultaAsync(HttpClient client, int consultaId)
    {
        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>("/psicologo/consultas");
        return Assert.Single(consultas!, c => c.Id == consultaId);
    }

    private static async Task<int> CriarConsultaComObsAsync(HttpClient client, int pacienteId, string obs)
    {
        var resp = await client.PostAsJsonAsync("/consultas/criar", new { Inicio = Base, Duracao = TimeSpan.FromHours(1), Obs = obs, PacienteId = pacienteId });
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<int>();
    }

    [Fact]
    public async Task Remarcar_SemToken_Retorna401()
    {
        var client = factory.CreateClient();

        var resp = await RemarcarAsync(client, 1, Base.AddDays(1));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Remarcar_ConsultaPropria_Retorna204EAtualizaHorario()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await client.CriarConsultaAsync(pacienteId, Base);
        var novoInicio = Base.AddDays(2);

        var resp = await RemarcarAsync(client, consultaId, novoInicio);

        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
        var consulta = await BuscarConsultaAsync(client, consultaId);
        Assert.Equal(novoInicio, consulta.Inicio.ToUniversalTime());
        Assert.Equal(novoInicio.AddHours(1), consulta.Fim.ToUniversalTime());
    }

    [Fact]
    public async Task Remarcar_ObsVazia_MantemObsAnterior()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await CriarConsultaComObsAsync(client, pacienteId, "Primeira sessão");

        var resp = await RemarcarAsync(client, consultaId, Base.AddDays(2), obs: "");

        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
        var consulta = await BuscarConsultaAsync(client, consultaId);
        Assert.Equal("Primeira sessão", consulta.Obs);
    }

    [Fact]
    public async Task Remarcar_ObsPreenchida_SubstituiObs()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await CriarConsultaComObsAsync(client, pacienteId, "Primeira sessão");

        var resp = await RemarcarAsync(client, consultaId, Base.AddDays(2), obs: "Remarcada a pedido do paciente");

        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
        var consulta = await BuscarConsultaAsync(client, consultaId);
        Assert.Equal("Remarcada a pedido do paciente", consulta.Obs);
    }

    [Fact]
    public async Task Remarcar_ConsultaDeOutroPsicologo_Retorna404EMantemConsulta()
    {
        var dono = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await dono.CriarPacienteAsync();
        var consultaId = await dono.CriarConsultaAsync(pacienteId, Base);

        var intruso = await factory.CriarPsicologoLogadoAsync();

        var resp = await RemarcarAsync(intruso, consultaId, Base.AddDays(2));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
        var consulta = await BuscarConsultaAsync(dono, consultaId);
        Assert.Equal(Base, consulta.Inicio.ToUniversalTime());
    }

    // RF12 respeita o RF09: o conflito é checado contra o horário NOVO, não o atual
    [Fact]
    public async Task Remarcar_ParaHorarioDeOutraConsulta_Retorna409EMantemHorario()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await client.CriarConsultaAsync(pacienteId, Base);
        await client.CriarConsultaAsync(pacienteId, Base.AddDays(2));

        // 30 min depois do início da outra: sobrepõe a segunda metade dela
        var resp = await RemarcarAsync(client, consultaId, Base.AddDays(2).AddMinutes(30));

        Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
        var consulta = await BuscarConsultaAsync(client, consultaId);
        Assert.Equal(Base, consulta.Inicio.ToUniversalTime());
    }

    [Fact]
    public async Task Remarcar_ConsultaInexistente_Retorna404()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var resp = await RemarcarAsync(client, 999_999, Base.AddDays(2));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Remarcar_InicioNoPassado_Retorna400()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await client.CriarConsultaAsync(pacienteId, Base);

        var resp = await RemarcarAsync(client, consultaId, DateTime.UtcNow.AddDays(-1));

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
