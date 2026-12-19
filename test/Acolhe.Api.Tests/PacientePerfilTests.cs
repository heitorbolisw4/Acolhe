using System.Net;
using System.Net.Http.Json;
using api.Data;
using api.Domain;
using api.Endpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class PacientePerfilTests(AcolheApiFactory factory)
{
    // amanhã ao meio-dia em UTC: sempre no futuro, como o domínio exige
    private static readonly DateTime Base = DateTime.UtcNow.Date.AddDays(1).AddHours(12);

    private static string Url(int pacienteId) => $"/paciente/{pacienteId}";

    [Fact]
    public async Task Perfil_SemToken_Retorna401()
    {
        var client = factory.CreateClient();

        var resp = await client.GetAsync(Url(1));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Perfil_PacienteSemConsultas_RetornaDadosEListasVazias()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync("Ana Souza");

        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>(Url(pacienteId));

        Assert.Equal(pacienteId, perfil!.Id);
        Assert.Equal("Ana Souza", perfil.Nome);
        Assert.Equal("34999990000", perfil.Telefone);
        Assert.Null(perfil.Obs);
        Assert.Empty(perfil.ProximasConsultas);
        Assert.Empty(perfil.Historico);
    }

    [Fact]
    public async Task Perfil_ProximasConsultas_PendentesEConfirmadasDaMaisPertoPraMaisLonge()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        // criadas fora de ordem de propósito
        var depois = await client.CriarConsultaAsync(pacienteId, Base.AddDays(2));
        var antes = await client.CriarConsultaAsync(pacienteId, Base);
        (await client.PostAsync($"/consultas/confirmar/{depois}", null)).EnsureSuccessStatusCode();

        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>(Url(pacienteId));

        Assert.Equal([antes, depois], perfil!.ProximasConsultas.Select(c => c.Id));
        Assert.Equal(StatusConsulta.Pendente, perfil.ProximasConsultas[0].Status);
        Assert.Equal(StatusConsulta.Confirmada, perfil.ProximasConsultas[1].Status);
        Assert.Empty(perfil.Historico);
    }

    [Fact]
    public async Task Perfil_CanceladaERealizada_VaoProHistorico()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var cancelada = await client.CriarConsultaAsync(pacienteId, Base);
        var realizada = await client.CriarConsultaAsync(pacienteId, Base.AddDays(1));
        var proxima = await client.CriarConsultaAsync(pacienteId, Base.AddDays(2));

        (await client.PostAsync($"/consultas/cancelar/{cancelada}", null)).EnsureSuccessStatusCode();
        (await client.PostAsync($"/consultas/confirmar/{realizada}", null)).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync($"/consultas/realizar/{realizada}", new RealizarConsultaRequest(150m))).EnsureSuccessStatusCode();

        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>(Url(pacienteId));

        Assert.Equal([proxima], perfil!.ProximasConsultas.Select(c => c.Id));
        // histórico: da mais recente pra mais antiga
        Assert.Equal([realizada, cancelada], perfil.Historico.Select(c => c.Id));
    }

    [Fact]
    public async Task Perfil_ConsultaQueJaPassou_VaiProHistorico()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var passada = await client.CriarConsultaAsync(pacienteId, Base);
        var futura = await client.CriarConsultaAsync(pacienteId, Base.AddDays(1));

        // a API não deixa agendar no passado (RN01): move a consulta pra ontem direto no banco
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ontem = DateTime.UtcNow.AddDays(-1);
            await db.Database.ExecuteSqlAsync($"""UPDATE "Consultas" SET "Inicio" = {ontem}, "Fim" = {ontem.AddHours(1)} WHERE "Id" = {passada}""");
        }

        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>(Url(pacienteId));

        Assert.Equal([futura], perfil!.ProximasConsultas.Select(c => c.Id));
        Assert.Equal([passada], perfil.Historico.Select(c => c.Id));
    }

    [Fact]
    public async Task Perfil_NaoMostraConsultasDeOutroPaciente()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync("Ana Souza");
        var outroPaciente = await client.CriarPacienteAsync("Bruno Lima");
        var minha = await client.CriarConsultaAsync(pacienteId, Base);
        await client.CriarConsultaAsync(outroPaciente, Base.AddDays(1));

        var perfil = await client.GetFromJsonAsync<PerfilPacienteResponse>(Url(pacienteId));

        Assert.Equal([minha], perfil!.ProximasConsultas.Select(c => c.Id));
        Assert.Empty(perfil.Historico);
    }

    [Fact]
    public async Task Perfil_PacienteInexistente_Retorna404()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var resp = await client.GetAsync(Url(999_999));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Perfil_PacienteDeOutroPsicologo_Retorna404()
    {
        var dono = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await dono.CriarPacienteAsync();

        var intruso = await factory.CriarPsicologoLogadoAsync();
        var resp = await intruso.GetAsync(Url(pacienteId));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
