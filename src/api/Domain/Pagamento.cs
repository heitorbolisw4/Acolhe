using api.Domain.Exceptions;

namespace api.Domain;

public class Pagamento
{
    private Pagamento(int consultaId, DateTime pagoEm)
    {
        ConsultaId = consultaId;
        PagoEm = pagoEm;
    }


    public int Id { get; private set; }
    
    public int ConsultaId { get; private set; }
    public Consulta? Consulta { get; set; }
    public DateTime PagoEm { get; private set; }


    public static Pagamento Criar(int consultaId, DateTime pagoEm)
    {
        ValidConsultaId(consultaId);
        ValidDataPagamento(pagoEm);
        return new Pagamento(consultaId, pagoEm);
    }

    private static void ValidConsultaId(int consultaId)
    {
        if(consultaId <= 0)
        {
            throw new DomainException("Deve informar um Id da consulta válido");
        }
    }
    private static void ValidDataPagamento(DateTime pagoEm)
    {
        if( pagoEm > DateTime.Now)
        {
            throw new DomainException("O pagamento não deve ser registrado no futuro");            
        }
    }



}
