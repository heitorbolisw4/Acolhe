using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication.BearerToken;

namespace Acolhe.Api.Tests;

// Fluxos comuns: registrar + logar psicólogo, criar paciente e consulta pela própria API.
public static class ApiTestHelpers
{
    private const string Senha = "Senha@123";

    // CRP é único no banco e tem exatamente 5 dígitos; o banco é novo a cada execução, então um contador basta
    private static int _proximoCrp = 10000;

    // Cria um psicólogo novo (email e CRP únicos) e devolve um client já autenticado
    public static async Task<HttpClient> CriarPsicologoLogadoAsync(this AcolheApiFactory factory)
    {
        var client = factory.CreateClient();
        var email = $"psi-{Guid.NewGuid():N}@teste.com";
        var crp = $"06/{Interlocked.Increment(ref _proximoCrp)}";

        var registro = await client.PostAsJsonAsync("/registrar", new { Nome = "Marisa Neme", Email = email, Crp = crp, PasswordHash = Senha });
        registro.EnsureSuccessStatusCode();

        var login = await client.PostAsJsonAsync("/login", new { Email = email, Password = Senha });
        login.EnsureSuccessStatusCode();
        var token = await login.Content.ReadFromJsonAsync<AccessTokenResponse>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    public static async Task<int> CriarPacienteAsync(this HttpClient client, string nome = "José de Oliveira")
    {
        var resp = await client.PostAsJsonAsync("/paciente/criar", new { Nome = nome, Telefone = "34999990000", Obs = (string?)null });
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<int>();
    }

    public static async Task<int> CriarConsultaAsync(this HttpClient client, int pacienteId, DateTime inicio)
    {
        var resp = await client.PostAsJsonAsync("/consultas/criar", new { Inicio = inicio, Duracao = TimeSpan.FromHours(1), Obs = (string?)null, PacienteId = pacienteId });
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<int>();
    }
}
