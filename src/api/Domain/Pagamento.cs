namespace api.Domain;

public class Pagamento
{
    public int Id { get; set; }
    public int ConsultaId { get; set; }
    public DateTime PagoEm { get; set; }
}
