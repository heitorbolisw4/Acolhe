using System.Text.RegularExpressions;
using api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace api.Domain;

public partial class Psicologo
{
    private Psicologo(string nome, string crp, int userId)
    {
        Nome = nome;
        Crp = crp;
        UserId = userId;

    }

    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Crp { get; private set; }
    public int UserId { get; private set; } 
    public IdentityUser<int> User { get; private set; } = null!;
    public ICollection<Consulta>? Consultas { get; set; }

    public static Psicologo Criar(string nome, string crp, int userId)
    {
        var nomeNormalizado = ValidNome(nome);
        var crpNormalizado = ValidCrp(crp);
        return new Psicologo(nomeNormalizado, crpNormalizado, userId);
    }
    private static string ValidNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new DomainException("O nome do Psicologo nao pode estar vazio!");
        }
        return nome.Trim();
    } 
    private static string ValidCrp(string crp)
    {
        if (string.IsNullOrWhiteSpace(crp))
        {
            throw new DomainException("O CRP do Psicologo nao pode estar vazio!");
        }

        
        var match = CrpRegex().Match(crp.Trim());
        
    
        if (!match.Success)
             throw new DomainException("O CRP informado está inválido");

        int regiao = int.Parse(match.Groups[1].Value);
        if (!RegioesValidas.Contains(regiao))
        {
            throw new DomainException($"Região {regiao:D2} do CRP não existe");
        }

        return $"{regiao:D2}/{match.Groups[2].Value}"; 
    }

    private static readonly HashSet<int> RegioesValidas =
    [
        1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
        11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
        21, 22, 23, 24
    ];


    [GeneratedRegex(@"^(?:CRP\s*)?([0-9]{2})/([0-9]{5})$", RegexOptions.IgnoreCase)]
    private static partial Regex CrpRegex(); 
}
