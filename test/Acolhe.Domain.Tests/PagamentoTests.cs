using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;


public class PagamentoTests
{
    // validar consultaId valida -> salva pagamento
    [Fact]
    public void Criar_Pagamento_ConsultaIdValido()
    {
        var pagamento = Pagamento.Criar(2, 150m);

        Assert.Equal(2, pagamento.ConsultaId);
    }

    [Fact]
    public void Criar_QuandoConsultaIdInvalido_LancaException()
    {
        var idInvalido = 0;
        Assert.Throws<DomainException>(() => Pagamento.Criar(idInvalido, 150m));
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(150)]
    [InlineData(299.90)]
    public void Criar_ValorValido_ResultadoEsperado(decimal valor)
    {
        var pagamento = Pagamento.Criar(2, valor);
        Assert.Equal(valor, pagamento.Valor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-150.50)]
    public void Criar_ValorZeroOuNegativo_LancaException(decimal valor)
    {
        Assert.Throws<DomainException>(() => Pagamento.Criar(3, valor));
    }

    // pagamento nasce em aberto: só vira Realizado quando for quitado
    [Fact]
    public void Criar_Pagamento_ComecaEmAberto()
    {
        var pagamento = Pagamento.Criar(2, 150m);
        Assert.Equal(StatusPagamento.EmAberto, pagamento.Status);
    }

    [Fact]
    public void Criar_Pagamento_PagoEmComecaNulo()
    {
        var pagamento = Pagamento.Criar(2, 150m);
        Assert.Null(pagamento.PagoEm);
    }

    // QuitarPagamento
    [Fact]
    public void QuitarPagamento_DataNoPassado_PreenchePagoEmEMarcaRealizado()
    {
        var pagamento = Pagamento.Criar(2, 150m);
        var data = DateTime.UtcNow.AddDays(-1);

        pagamento.QuitarPagamento(data, FormaPagamento.Pix);

        Assert.Equal(data, pagamento.PagoEm);
        Assert.Equal(StatusPagamento.Realizado, pagamento.Status);
    }

    [Fact]
    public void QuitarPagamento_DataAgora_Aceita()
    {
        var pagamento = Pagamento.Criar(2, 150m);

        pagamento.QuitarPagamento(DateTime.UtcNow, FormaPagamento.Pix);

        Assert.Equal(StatusPagamento.Realizado, pagamento.Status);
    }

    [Fact]
    public void QuitarPagamento_DataNoFuturo_LancaExceptionSemAlterarPagamento()
    {
        var pagamento = Pagamento.Criar(2, 150m);

        Assert.Throws<DomainException>(() => pagamento.QuitarPagamento(DateTime.UtcNow.AddDays(1), FormaPagamento.Pix));
        Assert.Null(pagamento.PagoEm);
        Assert.Equal(StatusPagamento.EmAberto, pagamento.Status);
    }

    [Fact]
    public void QuitarPagamento_JaQuitado_LancaExceptionSemAlterarData()
    {
        var pagamento = Pagamento.Criar(2, 150m);
        var primeiraData = DateTime.UtcNow.AddDays(-2);
        pagamento.QuitarPagamento(primeiraData, FormaPagamento.Pix);

        Assert.Throws<DomainException>(() => pagamento.QuitarPagamento(DateTime.UtcNow.AddDays(-1), FormaPagamento.Pix));
        Assert.Equal(primeiraData, pagamento.PagoEm);
    }

    // o Npgsql só grava DateTime com Kind=Utc em "timestamp with time zone"
    [Fact]
    public void QuitarPagamento_DataLocal_GravaEmUtc()
    {
        var pagamento = Pagamento.Criar(2, 150m);
        var dataLocal = DateTime.Now.AddHours(-1);

        pagamento.QuitarPagamento(dataLocal, FormaPagamento.Pix);

        Assert.Equal(DateTimeKind.Utc, pagamento.PagoEm!.Value.Kind);
        Assert.Equal(dataLocal.ToUniversalTime(), pagamento.PagoEm.Value);
    }

    // bug de fuso: uma data UTC recente não pode ser comparada com o horário local do servidor
    [Fact]
    public void QuitarPagamento_DataUtcRecente_NaoConsideraFuturo()
    {
        var pagamento = Pagamento.Criar(2, 150m);

        pagamento.QuitarPagamento(DateTime.UtcNow.AddMinutes(-1), FormaPagamento.Pix);

        Assert.Equal(StatusPagamento.Realizado, pagamento.Status);
    }

    [Theory]
    [InlineData(FormaPagamento.Pix)]
    [InlineData(FormaPagamento.Dinheiro)]
    [InlineData(FormaPagamento.Cartao)]
    public void QuitarPagamento_GravaAForma(FormaPagamento forma)
    {
        var pagamento = Pagamento.Criar(2, 150m);

        pagamento.QuitarPagamento(DateTime.UtcNow.AddDays(-1), forma);

        Assert.Equal(forma, pagamento.Forma);
    }

    [Fact]
    public void Criar_FormaComecaNula()
    {
        var pagamento = Pagamento.Criar(2, 150m);

        Assert.Null(pagamento.Forma);
    }

    [Fact]
    public void QuitarPagamento_FormaInvalida_LancaExceptionSemAlterarPagamento()
    {
        var pagamento = Pagamento.Criar(2, 150m);

        Assert.Throws<DomainException>(() => pagamento.QuitarPagamento(DateTime.UtcNow.AddDays(-1), (FormaPagamento)99));
        Assert.Null(pagamento.Forma);
        Assert.Null(pagamento.PagoEm);
        Assert.Equal(StatusPagamento.EmAberto, pagamento.Status);
    }

    [Fact]
    public void QuitarPagamento_JaQuitado_NaoTrocaAForma()
    {
        var pagamento = Pagamento.Criar(2, 150m);
        pagamento.QuitarPagamento(DateTime.UtcNow.AddDays(-2), FormaPagamento.Pix);

        Assert.Throws<DomainException>(() => pagamento.QuitarPagamento(DateTime.UtcNow.AddDays(-1), FormaPagamento.Cartao));
        Assert.Equal(FormaPagamento.Pix, pagamento.Forma);
    }
}
