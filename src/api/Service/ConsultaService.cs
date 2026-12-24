using api.Data;
using api.Domain;
using Microsoft.EntityFrameworkCore;

namespace api.Service;

public enum ResultadoConsulta
{
    Ok,
    PsicologoNaoEncontrado,
    ConsultaNaoEncontrada,
    HorarioOcupado
}

// Casos de uso da consulta: busca no banco, chama a regra do domínio e salva.
// Não conhece HTTP: devolve um resultado, e o endpoint escolhe o status code.
public class ConsultaService(AppDbContext db)
{
    public async Task<ResultadoConsulta> RemarcarAsync(int userId, int consultaId, DateTime inicio, TimeSpan duracao, string? obs)
    {
        var psicologo = await db.Psicologos.FirstOrDefaultAsync( p => p.UserId == userId);
        if( psicologo is null )
            return ResultadoConsulta.PsicologoNaoEncontrado;

        // só encontra consultas do psicólogo logado (RF03)
        var consulta = await db.Set<Consulta>().FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if( consulta is null )
            return ResultadoConsulta.ConsultaNaoEncontrada;

        // RF09: compara com o horário novo e ignora a própria consulta
        var fim = inicio.Add(duracao);
        var conflita = await db.Set<Consulta>().AnyAsync( c => c.Id != consultaId && c.PsicologoId == psicologo.Id && inicio < c.Fim && fim > c.Inicio && c.Status != StatusConsulta.Cancelada);
        if( conflita )
            return ResultadoConsulta.HorarioOcupado;

        consulta.Remarcar(inicio, duracao, obs);
        await db.SaveChangesAsync();
        return ResultadoConsulta.Ok;
    }
}
