using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;



public class ConsultaTests
{
    public DateTime hora = DateTime.Now;






    // Data
    [Fact]
    public void Criar_ComInicioNoPassado_LancaException()
    {
        var inicio = hora.AddDays(-3);
        var fim = inicio.AddMinutes(60);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, fim, " ", 1, 2));

    }

    [Fact]
    public void Criar_InicioMaiorQueFim_LancaException()
    {
        var inicio = hora.AddDays(3);
        var fim = inicio.AddMinutes(-60);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, fim, null, 1, 2));

    }

    // Psicologo
    [Fact]
    public void Criar_PsicologoIdInvalido_LancaException()
    {
        var inicio = hora.AddDays(2);
        var fim = inicio.AddMinutes(60);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, fim, " ", 0, 2));
    }

    // Paciente
    [Fact]
    public void Criar_PacienteIdInvalido_LancaException()
    {
        var inicio = hora.AddDays(2);
        var fim = inicio.AddMinutes(60);
        Assert.Throws<DomainException>(() => Consulta.Criar(inicio, fim, " ", 2, -2));
    

    }
    
    [Fact]
    public void SobrepoeCom_HorarioParcial_RetornaTrue()
    {
        var a = Consulta.Criar(hora.AddHours(3), hora.AddHours(4), " ", 2, 3);
        var b = Consulta.Criar(hora.AddHours(3).AddMinutes(30), hora.AddHours(5), " ", 2, 4);
        Assert.True(a.SeSobrepoe(b));

    }
    
    [Fact]
    public void SobrepoeCom_HorariosEncostados_RetornaFalse()
    {
        var a = Consulta.Criar(hora.AddHours(3), hora.AddHours(4), " ", 2, 3);
        var b = Consulta.Criar(hora.AddHours(4), hora.AddHours(5), " ", 2, 4);
        Assert.False(a.SeSobrepoe(b));

    }



    // Cancelar
    [Fact]
    public void Cancelar_StatusConsultaRealizado_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), hora.AddHours(4), " ", 2, 3);
        consulta.Confirmar();
        consulta.Finalizar();
        
        Assert.Throws<DomainException>(() => consulta.Cancelar());
    }
    [Fact]
    public void Cancelar_JaCancelado_LancaException()
    {
        var consulta = Consulta.Criar(hora.AddHours(3), hora.AddHours(4), " ", 2, 3);
        consulta.Cancelar();
        
        
        Assert.Throws<DomainException>(() => consulta.Cancelar());
    }
}