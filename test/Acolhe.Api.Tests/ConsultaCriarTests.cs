using System.Net;
using System.Net.Http.Json;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class ConsultaCriarTests(AcolheApiFactory factory)
{
    private const string Url = "/consultas/criar";

    // amanhã ao meio-dia em UTC: sempre no futuro, como o domínio exige
    private static readonly DateTime Base = DateTime.UtcNow.Date.AddDays(1).AddHours(12);

    private static Task<HttpResponseMessage> PostConsultaAsync(HttpClient client, int pacienteId)
        => client.PostAsJsonAsync(Url, new { Inicio = Base, Duracao = TimeSpan.FromHours(1), Obs = (string?)null, PacienteId = pacienteId });

    [Fact]
    public async Task Criar_ComPacienteProprio_Retorna201()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();

        var resp = await PostConsultaAsync(client, pacienteId);

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
    }

    [Fact]
    public async Task Criar_ComPacienteDeOutroPsicologo_Retorna400()
    {
        var outro = await factory.CriarPsicologoLogadoAsync();
        var pacienteDoOutro = await outro.CriarPacienteAsync();

        var client = await factory.CriarPsicologoLogadoAsync();

        var resp = await PostConsultaAsync(client, pacienteDoOutro);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Criar_ComPacienteInexistente_Retorna400()
    {
        var client = await factory.CriarPsicologoLogadoAsync();

        var resp = await PostConsultaAsync(client, 999_999);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Criar_VariasRequisicoes_AoMesmoTempo_SoUmaGrava()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pacienteId = await client.CriarPacienteAsync();
        const int numRequisicoes = 10;

        // dispara todas sem await, para ficarem em andamento ao mesmo tempo, e só então espera
        var tentativas = Enumerable.Range(0, numRequisicoes)
            .Select( _ => PostConsultaAsync(client, pacienteId))
            .ToList();

        var respostas = await Task.WhenAll(tentativas);

        // RF09: só uma grava; as demais recebem 409 (e não 500 nem outro erro)
        Assert.Single(respostas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.All(respostas.Where( r => r.StatusCode != HttpStatusCode.Created),
                   r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
    }
}
