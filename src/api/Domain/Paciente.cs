using System.Text.RegularExpressions;
using api.Domain.Exceptions;

namespace api.Domain;

public partial class Paciente
{
    public const int NomeMaxLength = 50;
    public const int ObservacoesMaxLength = 500;
    private Paciente(string nome, string telefone, string? observacoes, int psicologoId)
    {
        Nome = nome;
        Telefone = telefone;
        Observacoes = observacoes;
        PsicologoId = psicologoId;
    }


    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Telefone { get; private set; } 
    public List<Consulta>? Consultas { get; set; }
    public string? Observacoes { get; private set; }

    // dono do paciente: cada psicologo só enxerga os proprios pacientes (RF03)
    public int PsicologoId { get; private set; }
    public Psicologo? Psicologo { get; private set; }

    public static Paciente Criar(string nome, string telefone, string? obs, int psicologoId)
    {
        var nomeNormalizado = ValidNome(nome);
        var telefoneNormalizado = NormalizeTelefone(telefone);
        var obsNormalizada = ValidObservacoes(obs);
        if( psicologoId <= 0 )
            throw new DomainException("Deve informar um psicologo válido");
        return new Paciente(nomeNormalizado, telefoneNormalizado, obsNormalizada, psicologoId);
    }

    // mesmas regras do Criar; o dono (PsicologoId) não muda na edição
    public void Editar(string nome, string telefone, string? obs)
    {
        var nomeNormalizado = ValidNome(nome);
        var telefoneNormalizado = NormalizeTelefone(telefone);
        var obsNormalizada = ValidObservacoes(obs);

        Nome = nomeNormalizado;
        Telefone = telefoneNormalizado;
        Observacoes = obsNormalizada;
    }

    private static string ValidNome(string nome)
    {
        if(string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O Nome do paciente deve ser informado");

        var normalizado = MultipleSpaces().Replace(nome.Trim(), " ");
        foreach(char c in normalizado)
        {
            bool permitido = normalizado.All(c => char.IsLetter(c) || c is ' ' or '\'' or '-');
            if (!permitido)
            {
                throw new DomainException("O nome tem caracteres inválidos");
            }
        }
                
        if( normalizado.Length < 2 ||normalizado.Length > NomeMaxLength)
            throw new DomainException($"Nome do Paciente deve ter no máximo {NomeMaxLength} caracteres.");
        
        return normalizado;
    }
    private static string NormalizeTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            throw new DomainException("Telefone do paciente é obrigatório.");


        var digitos = Formatacao().Replace(telefone, "");

        if (!digitos.All(char.IsAsciiDigit))
        {
            throw new DomainException("O Telefone deve conter apenas");
        }

        // Remove o código do Brasil se vier junto.
        
        if (digitos.Length is 12 or 13 && digitos.StartsWith("55"))
            digitos = digitos[2..];
        
        // Fixo: DDD + 8 dígitos. Celular: DDD + 9 dígitos.
        if (digitos.Length is not (10 or 11))
            throw new DomainException("Telefone do manager deve ter DDD + número (10 ou 11 dígitos).");

        return digitos;
    }
    private static string? ValidObservacoes(string? observacoes)
    {
        if(string.IsNullOrWhiteSpace(observacoes))
            return null;
        if(observacoes.Length > ObservacoesMaxLength )
            throw new DomainException($"Observação excede o tamanho maximo de {ObservacoesMaxLength}");
        return observacoes.Trim();
    } 


    [GeneratedRegex(@"\s+")]
    private static partial Regex MultipleSpaces();

    [GeneratedRegex(@"[\s().+-]")]
    private static partial Regex Formatacao();

}
