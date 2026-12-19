using api.Domain.Exceptions;

namespace api.Domain;

public class Pagamento
{
    private Pagamento(int consultaId, decimal valor)
    {
        ConsultaId = consultaId;
        Valor = valor;
    }


    public int Id { get; private set; }
    
    public int ConsultaId { get; private set; }
    public StatusPagamento Status {get; private set;} = StatusPagamento.EmAberto;
    public decimal Valor { get; private set; }
    public Consulta? Consulta { get; set; }
    // null enquanto o pagamento estiver em aberto
    public DateTime? PagoEm { get; private set; }
    // null enquanto o pagamento estiver em aberto
    public FormaPagamento? Forma { get; private set; }


    public static Pagamento Criar(int consultaId, decimal valor)
    {
        ValidConsultaId(consultaId);
        ValidValor(valor);
        return new Pagamento(consultaId, valor);
    }
    public void QuitarPagamento(DateTime data, FormaPagamento forma)
    {
        if( Status == StatusPagamento.Realizado)
        {
            
            throw new DomainException("O pagamento ja foi Realizado");             
            
        }
        if( !Enum.IsDefined(forma))
        {
            throw new DomainException("Forma de pagamento inválida");
        }
        var dataUtc = data.ToUniversalTime();
        if( dataUtc > DateTime.UtcNow)
        {
            throw new DomainException("O pagamento não deve ser registrado no futuro");            
        }
        PagoEm = dataUtc;
        Forma = forma;
        Status = StatusPagamento.Realizado;

    }
    private static void ValidConsultaId(int consultaId)
    {
        if(consultaId <= 0)
        {
            throw new DomainException("Deve informar um Id da consulta válido");
        }
    }
    private static void ValidValor(decimal valor)
    {
        if( valor <= 0)
        {
            throw new DomainException("O Valor deve ser positivo maior que zero");
        }
    }



}
