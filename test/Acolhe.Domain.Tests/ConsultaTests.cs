using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;



public class ConsultaTests
{
    public DateTime hora = new(2026, 12, 14, 10, 0, 0);
    public TimeSpan duracao = new(0, 1, 0); 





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
        
        var duracao = TimeSpan.FromHours(1);

        var a = Consulta.Criar(hora.AddHours(3), null, 1, 2, duracao);
        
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
        consulta.Finalizar();
        
        Assert.Throws<DomainException>(() => consulta.Cancelar());
    }
    [Fact]
    public void Cancelar_JaCancelado_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), null, 2, 3, duracao);
        consulta.Cancelar();
        
        
        Assert.Throws<DomainException>(() => consulta.Cancelar());
    }
}