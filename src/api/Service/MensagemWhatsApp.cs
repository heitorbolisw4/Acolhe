using System.Text;
using api.Domain;

namespace api.Service;


public class MensagemWhatsApp
{
    private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
    public static string Montar(Consulta c)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(c.Inicio, Brasilia);
        return ($"Olá, {c.Paciente!.Nome}! Sua consulta é amanhã, {local:dd/MM/yyyy}, às {local:HH:mm}.");

    }

    public static string Link(string telefone, string mensagem)
    {
        return $"https://wa.me/55{telefone}?text={Uri.EscapeDataString(mensagem)}";
    }
}