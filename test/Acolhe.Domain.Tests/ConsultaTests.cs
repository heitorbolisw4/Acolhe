using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;



public class ConsultaTests
{
    // Relativo a "agora": uma data fixa expira e quebra os testes (Consulta rejeita início no passado)
    private readonly DateTime hora = DateTime.Now.Date.AddDays(1).AddHours(10);
    private readonly TimeSpan duracao = TimeSpan.FromHours(1);





    // Data
    [Fact]
    public void Criar_ComInicioNoPassado_LancaException()
    {
        var inicio = hora.AddDays(-3);

        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, null, 1, 2, duracao));

    }

    [Fact]
    public void Criar_DuracaoIgualaZero_LancaException()
    {
        var inicio = hora.AddDays(3);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, null, 1, 2, new TimeSpan(0, 0, 0)));

    }

    // RN02: duração negativa deixaria o Fim antes do Inicio
    [Fact]
    public void Criar_DuracaoNegativa_LancaException()
    {
        var inicio = hora.AddDays(3);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, null, 1, 2, TimeSpan.FromMinutes(-50)));
    }

    [Fact]
    public void Remarcar_DuracaoNegativa_LancaExceptionEMantemHorario()
    {
        var consulta = Consulta.Criar(hora, null, 1, 2, duracao);

        Assert.Throws<DomainException>(() => consulta.Remarcar(hora.AddDays(1), TimeSpan.FromMinutes(-50), null));
        Assert.Equal(hora, consulta.Inicio);
        Assert.Equal(hora + duracao, consulta.Fim);
    }

    // RN01 com início em UTC (é como chega da API). Só diferencia o bug antigo
    // (comparar com DateTime.Now) numa máquina com fuso atrás de UTC, como Brasília
    [Fact]
    public void Criar_InicioUtcUmaHoraAtras_LancaException()
    {
        var inicio = DateTime.UtcNow.AddHours(-1);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, null, 1, 2, duracao));
    }

    [Fact]
    public void Criar_InicioUtcUmaHoraAFrente_NaoLanca()
    {
        var inicio = DateTime.UtcNow.AddHours(1);
        var consulta = Consulta.Criar(inicio, null, 1, 2, duracao);
        Assert.Equal(inicio, consulta.Inicio);
    }

    // Psicologo
    [Fact]
    public void Criar_PsicologoIdInvalido_LancaException()
    {
        var inicio = hora.AddDays(2);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, null, -1, 2, duracao));
    }

    // Paciente
    [Fact]
    public void Criar_PacienteIdInvalido_LancaException()
    {
        var inicio = hora.AddDays(2);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, null, 1, -2, duracao));
    

    }

    [Fact]
    public void Criar_InicioEDuracaoValida_NasceComFimCalculado()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 1, 2, duracao);

        var esperado = hora.AddHours(3) + duracao;
        Assert.Equal(esperado, consulta.Fim);    
    }
    
    [Fact]
    public void SobrepoeCom_HorarioParcial_RetornaTrue()
    {
        var a =Consulta.Criar(hora.AddHours(3), null, 1, 2, duracao);
        
        var b = Consulta.Criar(hora.AddHours(3).AddMinutes(30), null, 1, 2, duracao);
        Assert.True(a.SeSobrepoe(b));

    }
    
    [Fact]
    public void SobrepoeCom_HorariosEncostados_RetornaFalse()
    {
        var a = Consulta.Criar(hora.AddHours(3), null, 1, 2, duracao);
        var b = Consulta.Criar(hora.AddHours(4), null, 1, 2, duracao);
        Assert.False(a.SeSobrepoe(b));

    }



    // Cancelar
    [Fact]
    public void Cancelar_StatusConsultaRealizado_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Confirmar();
        consulta.Realizar();
        
        Assert.Throws<DomainException>(() => consulta.Cancelar());
    }
    [Fact]
    public void Cancelar_JaCancelado_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Cancelar();
        
        
        Assert.Throws<DomainException>(() => consulta.Cancelar());
    }

    // Confirmar
    [Fact]
    public void Criar_ConsultaNova_NascePendente()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);

        Assert.Equal(StatusConsulta.Pendente, consulta.Status);
    }

    [Fact]
    public void Confirmar_ConsultaPendente_FicaConfirmada()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);

        consulta.Confirmar();

        Assert.Equal(StatusConsulta.Confirmada, consulta.Status);
    }

    [Fact]
    public void Confirmar_JaConfirmada_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Confirmar();

        Assert.Throws<DomainException>(() => consulta.Confirmar());
    }

    [Fact]
    public void Confirmar_ConsultaCancelada_LancaExceptionSemAlterarStatus()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Cancelar();

        Assert.Throws<DomainException>(() => consulta.Confirmar());
        Assert.Equal(StatusConsulta.Cancelada, consulta.Status);
    }

    [Fact]
    public void Confirmar_ConsultaRealizada_LancaExceptionSemAlterarStatus()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Confirmar();
        consulta.Realizar();

        Assert.Throws<DomainException>(() => consulta.Confirmar());
        Assert.Equal(StatusConsulta.Realizada, consulta.Status);
    }

    // Realizar
    [Fact]
    public void Realizar_ConsultaConfirmada_FicaRealizada()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Confirmar();

        consulta.Realizar();

        Assert.Equal(StatusConsulta.Realizada, consulta.Status);
    }

    [Fact]
    public void Realizar_ConsultaPendente_LancaExceptionSemAlterarStatus()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);

        Assert.Throws<DomainException>(() => consulta.Realizar());
        Assert.Equal(StatusConsulta.Pendente, consulta.Status);
    }

    [Fact]
    public void Realizar_ConsultaCancelada_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Confirmar();
        consulta.Cancelar();

        Assert.Throws<DomainException>(() => consulta.Realizar());
    }

    // impede gerar um segundo pagamento para a mesma consulta
    [Fact]
    public void Realizar_JaRealizada_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Confirmar();
        consulta.Realizar();

        Assert.Throws<DomainException>(() => consulta.Realizar());
    }

    // Remarcar
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Remarcar_ObsVazia_MantemObsAnterior(string? obsNova)
    {
        var consulta = Consulta.Criar(hora.AddHours(3), "Primeira sessão", 1, 2, duracao);

        consulta.Remarcar(hora.AddDays(1), duracao, obsNova);

        Assert.Equal("Primeira sessão", consulta.Obs);
    }

    [Fact]
    public void Remarcar_ObsPreenchida_SubstituiObsNormalizada()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), "Primeira sessão", 1, 2, duracao);

        consulta.Remarcar(hora.AddDays(1), duracao, "  Remarcada a pedido do paciente  ");

        Assert.Equal("Remarcada a pedido do paciente", consulta.Obs);
    }

    [Fact]
    public void Remarcar_HorarioValido_AtualizaInicioEFim()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 1, 2, duracao);
        var novoInicio = hora.AddDays(2);
        var novaDuracao = TimeSpan.FromMinutes(50);

        consulta.Remarcar(novoInicio, novaDuracao, null);

        Assert.Equal(novoInicio, consulta.Inicio);
        Assert.Equal(novoInicio + novaDuracao, consulta.Fim);
    }

    [Fact]
    public void Remarcar_InicioNoPassado_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 1, 2, duracao);

        Assert.Throws<DomainException>(() => consulta.Remarcar(hora.AddDays(-3), duracao, null));
    }

    [Fact]
    public void Remarcar_ObsAcimaDoLimite_LancaExceptionSemAlterarConsulta()
    {
        var inicioOriginal = hora.AddHours(3);
        var consulta = Consulta.Criar(inicioOriginal, "Primeira sessão", 1, 2, duracao);
        var obsGrande = new string('a', Consulta.ObservacoesMaxLength + 1);

        Assert.Throws<DomainException>(() => consulta.Remarcar(hora.AddDays(1), duracao, obsGrande));
        Assert.Equal(inicioOriginal, consulta.Inicio);
        Assert.Equal("Primeira sessão", consulta.Obs);
    }
}