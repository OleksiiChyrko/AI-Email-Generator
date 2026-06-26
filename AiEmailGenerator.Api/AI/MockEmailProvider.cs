using AiEmailGenerator.Api.DTOs.EmailGeneration;

namespace AiEmailGenerator.Api.AI;

public class MockEmailProvider : IEmailProvider
{
    public Task<string> GenerateAsync(GenerateEmailRequest request)
    {
        var result = $"""
Subject: {request.Topic}

Hello,

Thank you for your interest regarding {request.Topic}.

This email was generated using:
Tone: {request.Tone}
Length: {request.Length}

We appreciate your time and look forward to hearing from you.

Best regards,
AI Email Generator
""";

        return Task.FromResult(result);
    }
}