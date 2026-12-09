using System.Globalization;
using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;


public class PagamentoTests
{
    





    // validar consultaId valida -> salva pagamento
    [Fact]
    public void Criar_Pagamento_ConsultaIdValido()
    {
        var pagamento = Pagamento.Criar(2, DateTime.UtcNow.AddDays(-3));
        
        Assert.Equal(2, pagamento.ConsultaId);
    
    }

    [Fact]
    public void Criar_QuandoConsultaIdInvalido_LancaException()
    {
        var idInvalido = 0;
        Assert.Throws<DomainException>(() => Pagamento.Criar(idInvalido, DateTime.UtcNow.AddDays(-3)));
        
    }

    [Theory]
    [InlineData("2025-12-08T10:00:00Z")]
    [InlineData("2026-12-09T10:30:00Z")]
    public void Criar_DataValida_ResultadoEsperado(string data)
    {
        var dataConvert = DateTime.ParseExact(data, "yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
       var pagamento = Pagamento.Criar(2, dataConvert);
        Assert.Equal(dataConvert, pagamento.PagoEm);
    }

    [Fact]
    public void Criar_DataNoFuturo_LancaException()
    {
        
        Assert.Throws<DomainException>(() => Pagamento.Criar(3, DateTime.UtcNow.AddDays(1)));

    }
}