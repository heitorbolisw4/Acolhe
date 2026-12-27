using api.Infrastructure;

namespace Acolhe.Api.Tests;

// Aceita credenciais no formato "id|email"; qualquer outra coisa é inválida.
public class GoogleFalso : IGoogleTokenValidator
{
    public Task<ContaGoogle?> ValidarAsync(string? credencial)
    {
        var partes = credencial?.Split('|') ?? [];
        return Task.FromResult(partes.Length == 2 ? new ContaGoogle(partes[0], partes[1], "Marisa Neme") : null);
    }
}
