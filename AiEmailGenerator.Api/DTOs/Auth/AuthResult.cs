namespace AiEmailGenerator.Api.DTOs.Auth;

public class AuthResult
{
    public bool Succeeded { get; set; }
    public AuthResponse? Response { get; set; }
    public string Message { get; set; } = string.Empty;
    public IEnumerable<string> Errors { get; set; } = [];
}