namespace api.Dto;


public class AuthContracts
{
    public record UserRegisterRequest(string Nome, string Email, string Crp, string PasswordHash);

    // Credencial = ID token (JWT) que o botão do Google entrega ao front
    public record GoogleLoginRequest(string Credencial);
    public record GoogleVincularRequest(string Credencial, string Senha);
    public record GoogleRegisterRequest(string Credencial, string Nome, string Crp);
}