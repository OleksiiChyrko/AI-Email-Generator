namespace AiEmailGenerator.Api.Models;

public class GeneratedEmail
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    public string Tone { get; set; } = string.Empty;

    public string Length { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}