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

    public async Task<ResultadoConsulta> ConfirmarAsync(int userId, int consultaId)
    {
        var (busca, consulta) = await BuscarConsultaDoPsicologoAsync(userId, consultaId);
        if( consulta is null )
            return busca;

        consulta.Confirmar();
        await db.SaveChangesAsync();
        return ResultadoConsulta.Ok;
    }

    public async Task<ResultadoConsulta> CancelarAsync(int userId, int consultaId)
    {
        var (busca, consulta) = await BuscarConsultaDoPsicologoAsync(userId, consultaId);
        if( consulta is null )
            return busca;

        consulta.Cancelar();
        await db.SaveChangesAsync();
        return ResultadoConsulta.Ok;
    }

    // realizar gera um pagamento: além do resultado, devolve o id dele para o endpoint montar o 201
    public async Task<(ResultadoConsulta Resultado, int? PagamentoId)> RealizarAsync(int userId, int consultaId, decimal valor)
    {
        var (busca, consulta) = await BuscarConsultaDoPsicologoAsync(userId, consultaId);
        if( consulta is null )
            return (busca, null);

        consulta.Realizar();

        var pagamento = Pagamento.Criar(consulta.Id, valor);
        db.Add(pagamento);
        await db.SaveChangesAsync();
        return (ResultadoConsulta.Ok, pagamento.Id);
    }

    public async Task<ResultadoConsulta> RemarcarAsync(int userId, int consultaId, DateTime inicio, TimeSpan duracao, string? obs)
    {
        var (busca, consulta) = await BuscarConsultaDoPsicologoAsync(userId, consultaId);
        if( consulta is null )
            return busca;

        // RF09: compara com o horário novo e ignora a própria consulta
        var fim = inicio.Add(duracao);
        var conflita = await db.Set<Consulta>().AnyAsync( c => c.Id != consultaId && c.PsicologoId == consulta.PsicologoId && inicio < c.Fim && fim > c.Inicio && c.Status != StatusConsulta.Cancelada);
        if( conflita )
            return ResultadoConsulta.HorarioOcupado;

        consulta.Remarcar(inicio, duracao, obs);
        await db.SaveChangesAsync();
        return ResultadoConsulta.Ok;
    }

    // busca a consulta do psicólogo logado (RF03): consulta de outro psicólogo conta como não encontrada.
    // Quando não acha, Consulta vem null e Resultado diz o motivo.
    private async Task<(ResultadoConsulta Resultado, Consulta? Consulta)> BuscarConsultaDoPsicologoAsync(int userId, int consultaId)
    {
        var psicologo = await BuscarPsicologoAsync(userId);
        if( psicologo is null )
            return (ResultadoConsulta.PsicologoNaoEncontrado, null);

        var consulta = await db.Set<Consulta>().FirstOrDefaultAsync( c => c.Id == consultaId && c.PsicologoId == psicologo.Id);
        if( consulta is null )
            return (ResultadoConsulta.ConsultaNaoEncontrada, null);

        return (ResultadoConsulta.Ok, consulta);
    }

    // psicólogo dono do usuário logado; null se o usuário não tem perfil de psicólogo
    private Task<Psicologo?> BuscarPsicologoAsync(int userId) =>
        db.Psicologos.FirstOrDefaultAsync( p => p.UserId == userId);
}
