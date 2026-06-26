using AiEmailGenerator.Api.DTOs.EmailGeneration;

namespace AiEmailGenerator.Api.AI;

public interface IEmailProvider
{
    Task<string> GenerateAsync(GenerateEmailRequest request);
}