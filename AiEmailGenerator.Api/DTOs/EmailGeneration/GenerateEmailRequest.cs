namespace AiEmailGenerator.Api.DTOs.EmailGeneration;

public class GenerateEmailRequest
{
    public string Topic { get; set; } = string.Empty;
    public string Tone { get; set; } = "Professional";
    public string Length { get; set; } = "Medium";
}