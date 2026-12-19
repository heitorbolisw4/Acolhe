using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;




public class PacienteTests
{
    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(null)]
    public void Criar_NomeVazio_LancaException(string? nome)
    {
        Assert.Throws<DomainException>(() => Paciente.Criar(nome!, "34999999999", "", 1));

    }

    [Theory]
    [InlineData("  João-Silva  ", "João-Silva")]
    [InlineData("  João   Silva  ", "João Silva")]
    [InlineData("Manuela D'avila", "Manuela D'avila")]
    [InlineData("Zé", "Zé")]
    public void Criar_NomePacienteValido_ResultadoEsperado(string nome, string esperado)
    {
        var paciente = Paciente.Criar(nome, "34999999999", "", 1);
    
        Assert.Equal(esperado, paciente.Nome);
    
    }

    [Theory]
    [InlineData("$ilva")]
    [InlineData("a")]
    [InlineData("João-@liveira")]
    [InlineData("J0ao")]
    public void Criar_NomeInvalido_LancaException(string nome)
    {
        Assert.Throws<DomainException>(() => Paciente.Criar(nome, "34999999999", "", 1));
    }







    [Theory]
    [InlineData("abc")]
    [InlineData("3499")]
    [InlineData("349a99999999")]
    [InlineData("34a99999999")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Criar_TelefonePacienteInvalido_LancaException(string? telefone)
    {
        Assert.Throws<DomainException>(() => Paciente.Criar("José de Oliveira", telefone!, "", 1));
    }

    [Theory]
    [InlineData("(34) 9999-9999", "3499999999")]
    [InlineData("(34) 99999-0000", "34999990000")]
    [InlineData("34999990000", "34999990000")]
    [InlineData("+55 (34) 99999-0000", "34999990000")]
    public void Criar_TelefoneValido_GravaSoDigits(string? telefone, string esperado)
    {
        var paciente = Paciente.Criar("José de Olviera", telefone!, "", 1);
        Assert.Equal(esperado, paciente.Telefone);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Criar_PsicologoInvalido_LancaException(int psicologoId)
    {
        Assert.Throws<DomainException>(() => Paciente.Criar("José de Oliveira", "34999999999", "", psicologoId));
    }
}

public class PacienteEditarTests
{
    private static Paciente NovoPaciente() => Paciente.Criar("José de Oliveira", "34999990000", "obs antiga", 1);

    [Fact]
    public void Editar_DadosValidos_AtualizaENormaliza()
    {
        var paciente = NovoPaciente();

        paciente.Editar("  Maria   Souza ", "+55 (11) 98888-7777", "  nova obs  ");

        Assert.Equal("Maria Souza", paciente.Nome);
        Assert.Equal("11988887777", paciente.Telefone);
        Assert.Equal("nova obs", paciente.Observacoes);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Editar_ObsVazia_LimpaObservacao(string? obs)
    {
        var paciente = NovoPaciente();

        paciente.Editar("José de Oliveira", "34999990000", obs);

        Assert.Null(paciente.Observacoes);
    }

    [Fact]
    public void Editar_NaoMudaODono()
    {
        var paciente = NovoPaciente();

        paciente.Editar("Maria Souza", "34999990000", null);

        Assert.Equal(1, paciente.PsicologoId);
    }

    [Theory]
    [InlineData("", "34999990000")]
    [InlineData("J0ao", "34999990000")]
    [InlineData("José de Oliveira", "3499")]
    [InlineData("José de Oliveira", "")]
    public void Editar_DadoInvalido_LancaExceptionENaoAltera(string nome, string telefone)
    {
        var paciente = NovoPaciente();

        Assert.Throws<DomainException>(() => paciente.Editar(nome, telefone, "outra obs"));

        Assert.Equal("José de Oliveira", paciente.Nome);
        Assert.Equal("34999990000", paciente.Telefone);
        Assert.Equal("obs antiga", paciente.Observacoes);
    }

    [Fact]
    public void Editar_ObsMuitoLonga_LancaException()
    {
        var paciente = NovoPaciente();
        var obs = new string('a', Paciente.ObservacoesMaxLength + 1);

        Assert.Throws<DomainException>(() => paciente.Editar("José de Oliveira", "34999990000", obs));
    }
}
