using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace Acolhe.Api.Tests;

[Collection(ApiCollection.Name)]
public class RegistrarTests(AcolheApiFactory factory)
{
    [Fact]
    public async Task Registrar_CrpInvalido_Retorna400ComProblemDetails()
    {
        var client = factory.CreateClient();
        var email = $"psi-{Guid.NewGuid():N}@teste.com";

        var resp = await client.PostAsJsonAsync("/registrar", new { Nome = "Marisa Neme", Email = email, Crp = "06-98765", PasswordHash = "Senha@123" });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        Assert.Equal("application/problem+json", resp.Content.Headers.ContentType?.MediaType);
        var problem = await resp.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("O CRP informado está inválido", problem!.Detail);
    }

    [Fact]
    public async Task Registrar_CrpInvalido_NaoDeixaUsuarioCriado()
    {
        // o usuário do Identity é criado antes do Psicologo: a transação precisa desfazer tudo
        var client = factory.CreateClient();
        var email = $"psi-{Guid.NewGuid():N}@teste.com";

        await client.PostAsJsonAsync("/registrar", new { Nome = "Marisa Neme", Email = email, Crp = "06-98765", PasswordHash = "Senha@123" });
        var novaTentativa = await client.PostAsJsonAsync("/registrar", new { Nome = "Marisa Neme", Email = email, Crp = "06/54321", PasswordHash = "Senha@123" });

        Assert.Equal(HttpStatusCode.Created, novaTentativa.StatusCode);
    }
}
