namespace api.Domain;

public class Consulta
{
    public int Id { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }
    public StatusConsulta Status { get; set; } = StatusConsulta.Pendente;
    public string? Obs { get; set; }
    public int PsicologaId { get; set; }
    public int PacienteId { get; set; }

    public void Cancelar()
    {
        Status = StatusConsulta.Cancelada;
    }

    public void Confirmar()
    {
        Status = StatusConsulta.Confirmada;
    }
}
