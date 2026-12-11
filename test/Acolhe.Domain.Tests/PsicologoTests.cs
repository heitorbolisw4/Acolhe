using api.Domain;
using api.Domain.Exceptions;

namespace Acolhe.Domain.Tests;

public class PsicologoTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Criar_SemNome_LancaExcecao(string? nome)
    {
        Assert.Throws<DomainException>(() => Psicologo.Criar(nome!, "XX/XXXXX", 1));
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("56/98765")]      // região inexistente
    [InlineData("06/9876")]       // poucos dígitos
    [InlineData("06-98765")]      // separador errado
    [InlineData("٠٦/98765")] 
    public void Criar_CrpInvalido_LancaExcecao(string? crp)
    {
        Assert.Throws<DomainException>(() => Psicologo.Criar("Marisa Neme", crp!, 1));
    }
    [Theory]
    [InlineData("06/98765",       "06/98765")]
    [InlineData("  06/98765  ",   "06/98765")]  // trim
    [InlineData("crp 06/98765",   "06/98765")]  // prefixo minúsculo
    [InlineData("CRP06/98765",    "06/98765")]  
    public void Crp_Valido_Normaliza(string crp, string esperado)
    {
        var psi = Psicologo.Criar("Marisa Neme", crp!, 1);
        Assert.Equal(esperado, psi.Crp);
    }
    
    [Fact]
    public void Criar_NomeValido_NasceAtivoComId()
    {
        var psicologo = Psicologo.Criar("Marisa Neme", "06/98765", 1);
        Assert.True(psicologo.UserId > 0);
       
        
    
    }
}
