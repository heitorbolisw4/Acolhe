namespace api.Dto;


public class AuthContracts
{
    public record RegisterRequest(string Nome, string Email, string Crp, string PasswordHash);
}