using Google.Apis.Auth;

namespace api.Infrastructure;

// Id é o "sub" do token: identifica a conta Google para sempre. O e-mail pode mudar.
public record ContaGoogle(string Id, string Email, string Nome);

public interface IGoogleTokenValidator
{
    // null = token inválido, expirado, emitido para outro app ou com e-mail não verificado
    Task<ContaGoogle?> ValidarAsync(string? credencial);
}

public class GoogleTokenValidator(IConfiguration config) : IGoogleTokenValidator
{
    public async Task<ContaGoogle?> ValidarAsync(string? credencial)
    {
        // sem Audience a biblioteca aceita token de qualquer app Google, então é obrigatório
        var clientId = config["Google:ClientId"];
        if (string.IsNullOrWhiteSpace(clientId))
            throw new InvalidOperationException("Google:ClientId não configurado");

        if (string.IsNullOrWhiteSpace(credencial))
            return null;

        try
        {
            // confere assinatura (chaves públicas do Google), emissor, validade e audience
            var dados = await GoogleJsonWebSignature.ValidateAsync(credencial,
                new GoogleJsonWebSignature.ValidationSettings { Audience = [clientId] });

            return dados.EmailVerified ? new ContaGoogle(dados.Subject, dados.Email, dados.Name ?? "") : null;
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}
