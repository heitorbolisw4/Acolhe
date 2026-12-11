using api.Domain.Exceptions;

namespace api.Domain;

public class Consulta
{
    public const int ObservacoesMaxLength = 500;

    private Consulta(DateTime inicio, DateTime fim, string? obs, int psicologoId, int pacienteId)
    {
        Inicio = inicio;
        Fim = fim;
        Obs = obs;
        PsicologoId = psicologoId;
        PacienteId = pacienteId;
    }


    public int Id { get; private set; }
    public DateTime Inicio { get; private set; }
    public DateTime Fim { get; private set; }
    public StatusConsulta Status { get; private set; } = StatusConsulta.Pendente;
    public string? Obs { get; private set; }
    public int PsicologoId { get; private set; }
    public Psicologo? Psicologo { get; set; }
    public Pagamento? Pagamento { get; set; }
    public Paciente? Paciente { get; set; }
    public int PacienteId { get; private set; }



    public static Consulta Criar(DateTime inicio, DateTime fim, string? obs, int psicologoId, int pacienteId)
    {
        ValidData(inicio, fim);
        var obsNormalizada = ValidObservacoes(obs);
        ValidId(psicologoId, pacienteId);
        return new Consulta(inicio, fim, obs, psicologoId, pacienteId);

    }



    public void Cancelar()
    {
        if(Status != StatusConsulta.Pendente && Status != StatusConsulta.Confirmada)
            throw new DomainException("A Consulta não pode ser cancelada");
        
        Status = StatusConsulta.Cancelada;
    }

    public void Confirmar()
    {
        Status = StatusConsulta.Confirmada;
    }

    public void Finalizar()
    {
        if(Status != StatusConsulta.Confirmada)
            throw new DomainException("A consulta não pode ser Finalizada");

        Status = StatusConsulta.Realizada;
    }


    private static void ValidData(DateTime inicio, DateTime fim)
    {
        // data não pode ser no passado e inicio não pode ser maior que fim
        
        if( inicio <= DateTime.Now || inicio >= fim )
            throw new DomainException("A consulta deve ter um horario valido");
    }

    private static string? ValidObservacoes(string? observacoes)
    {
        if(string.IsNullOrWhiteSpace(observacoes))
            return null;
        if(observacoes.Length > ObservacoesMaxLength )
            throw new DomainException($"Observação excede o tamanho maximo de {ObservacoesMaxLength}");
        return observacoes.Trim();
    } 

    private static void ValidId(int psicologoId, int pacienteId)
    {
        if( psicologoId <= 0)
            throw new DomainException("Deve informar um psicologo válido");
        if( pacienteId <= 0)
            throw new DomainException("Deve informar um paciente válido");
    }

    public bool SeSobrepoe(Consulta outra)
        => outra.Inicio < Fim && outra.Fim > Inicio;

        // a.inicio não pode ser menor que b.fim && a.fim não pode ser maior que b.inicio
}
