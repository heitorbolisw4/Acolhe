namespace api.Dto;


public class AuthContracts
{
    public record UserRegisterRequest(string Nome, string Email, string Crp, string PasswordHash);
}