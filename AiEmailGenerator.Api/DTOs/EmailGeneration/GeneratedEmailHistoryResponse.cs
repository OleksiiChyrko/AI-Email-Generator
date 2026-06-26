namespace AiEmailGenerator.Api.DTOs.EmailGeneration;

public class GeneratedEmailHistoryResponse
{
    public int Id { get; set; }

    public string Topic { get; set; } = string.Empty;

    public string Tone { get; set; } = string.Empty;

    public string Length { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}