using System.Net;
using System.Net.Http.Json;
using api.Domain;
using api.Endpoints;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class PagamentoQuitarTests(AcolheApiFactory factory)
{
    // amanhã ao meio-dia em UTC: sempre no futuro, como o domínio exige
    private static readonly DateTime Base = DateTime.UtcNow.Date.AddDays(1).AddHours(12);

    private static string Url(int pagamentoId) => $"/pagamento/quitar/{pagamentoId}";

    // consulta confirmada e realizada: a API cria o pagamento em aberto
    private static async Task<int> CriarPagamentoEmAbertoAsync(HttpClient client)
    {
        var pacienteId = await client.CriarPacienteAsync();
        var consultaId = await client.CriarConsultaAsync(pacienteId, Base);
        (await client.PostAsync($"/consultas/confirmar/{consultaId}", null)).EnsureSuccessStatusCode();
        var realizar = await client.PostAsJsonAsync($"/consultas/realizar/{consultaId}", new RealizarConsultaRequest(150m));
        realizar.EnsureSuccessStatusCode();
        return await realizar.Content.ReadFromJsonAsync<int>();
    }

    private static async Task<PagamentoResponse> BuscarAsync(HttpClient client, int pagamentoId)
    {
        var pagamentos = await client.GetFromJsonAsync<List<PagamentoResponse>>("/pagamento");
        return pagamentos!.Single(p => p.Id == pagamentoId);
    }

    [Fact]
    public async Task Listar_PagamentoEmAberto_FormaNula()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pagamentoId = await CriarPagamentoEmAbertoAsync(client);

        var pagamento = await BuscarAsync(client, pagamentoId);

        Assert.Equal(StatusPagamento.EmAberto, pagamento.Status);
        Assert.Null(pagamento.Forma);
    }

    [Theory]
    [InlineData(FormaPagamento.Pix)]
    [InlineData(FormaPagamento.Dinheiro)]
    [InlineData(FormaPagamento.Cartao)]
    public async Task Quitar_ComForma_GravaAForma(FormaPagamento forma)
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pagamentoId = await CriarPagamentoEmAbertoAsync(client);

        var resp = await client.PostAsJsonAsync(Url(pagamentoId), new PagamentoRequest(DateTime.UtcNow.AddHours(-1), forma));

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var pagamento = await BuscarAsync(client, pagamentoId);
        Assert.Equal(StatusPagamento.Realizado, pagamento.Status);
        Assert.Equal(forma, pagamento.Forma);
    }

    [Fact]
    public async Task Quitar_SemForma_Retorna400ENaoQuita()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pagamentoId = await CriarPagamentoEmAbertoAsync(client);

        // corpo antigo, só com a data: não pode virar Pix por padrão
        var resp = await client.PostAsJsonAsync(Url(pagamentoId), new { Data = DateTime.UtcNow.AddHours(-1) });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        var pagamento = await BuscarAsync(client, pagamentoId);
        Assert.Equal(StatusPagamento.EmAberto, pagamento.Status);
        Assert.Null(pagamento.Forma);
    }

    [Fact]
    public async Task Quitar_FormaInexistente_Retorna400ENaoQuita()
    {
        var client = await factory.CriarPsicologoLogadoAsync();
        var pagamentoId = await CriarPagamentoEmAbertoAsync(client);

        var resp = await client.PostAsJsonAsync(Url(pagamentoId), new { Data = DateTime.UtcNow.AddHours(-1), Forma = 99 });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        var pagamento = await BuscarAsync(client, pagamentoId);
        Assert.Equal(StatusPagamento.EmAberto, pagamento.Status);
    }

    [Fact]
    public async Task Quitar_PagamentoDeOutroPsicologo_Retorna404()
    {
        var dono = await factory.CriarPsicologoLogadoAsync();
        var pagamentoId = await CriarPagamentoEmAbertoAsync(dono);

        var intruso = await factory.CriarPsicologoLogadoAsync();
        var resp = await intruso.PostAsJsonAsync(Url(pagamentoId), new PagamentoRequest(DateTime.UtcNow.AddHours(-1), FormaPagamento.Pix));

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
        Assert.Null((await BuscarAsync(dono, pagamentoId)).Forma);
    }
}
