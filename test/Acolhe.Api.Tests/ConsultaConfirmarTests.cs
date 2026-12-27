using System.Net;
using System.Net.Http.Json;
using api.Domain;
using api.Endpoints;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class ConsultaConfirmarTests(AcolheApiFactory factory)
{
    // amanhã ao meio-dia em UTC: sempre no futuro, como o domínio exige
    private static readonly DateTime Base = DateTime.UtcNow.Date.AddDays(1).AddHours(12);



    [Fact]
    public async Task Confirmar_ConsultaPropriaEPendente_ConfirmaERetorna204()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await client.CriarConsultaAsync(pacienteId, Base);

        var resp = await client.PostAsync($"/consultas/confirmar/{consultaId}", null);

        Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode); 
        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>("/psicologo/consultas");
        Assert.Equal(StatusConsulta.Confirmada, consultas!.Single(c => c.Id == consultaId).Status);
    }

    [Fact]
    public async Task Confirmar_ConsultaDeOutroPsicologo_Retorna404ENaoAltera()
    {
        var dono = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await dono.CriarPacienteAsync();
        var consultaId = await dono.CriarConsultaAsync(pacienteId, Base);

        var intruso = await factory.CriarPsicologoLogadoAsync();
        var resp = await intruso.PostAsync($"/consultas/confirmar/{consultaId}", null);

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
        var consultas = await dono.GetFromJsonAsync<List<ConsultaResponse>>("/psicologo/consultas");
        Assert.Equal(StatusConsulta.Pendente, consultas!.Single(c => c.Id == consultaId).Status);
    }

    [Fact]
    public async Task Confirmar_ConsultaJaConfirmada_Retorna400ESegueConfirmada()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await client.CriarConsultaAsync(pacienteId, Base);
        var primeira = await client.PostAsync($"/consultas/confirmar/{consultaId}", null);
        Assert.Equal(HttpStatusCode.NoContent, primeira.StatusCode);

        // Consulta.Confirmar só aceita Pendente: a DomainException vira 400 (DomainExceptionHandler)
        var resp = await client.PostAsync($"/consultas/confirmar/{consultaId}", null);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        var consultas = await client.GetFromJsonAsync<List<ConsultaResponse>>("/psicologo/consultas");
        Assert.Equal(StatusConsulta.Confirmada, consultas!.Single(c => c.Id == consultaId).Status);
    }
}