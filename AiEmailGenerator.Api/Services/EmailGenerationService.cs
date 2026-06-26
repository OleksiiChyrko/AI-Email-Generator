using AiEmailGenerator.Api.AI;
using AiEmailGenerator.Api.Data;
using AiEmailGenerator.Api.DTOs.EmailGeneration;
using AiEmailGenerator.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AiEmailGenerator.Api.Services;

public class EmailGenerationService
{
    private readonly IEmailProvider _provider;
    private readonly AppDbContext _dbContext;

    public EmailGenerationService(
        IEmailProvider provider,
        AppDbContext dbContext)
    {
        _provider = provider;
        _dbContext = dbContext;
    }

    public async Task<string> GenerateAsync(GenerateEmailRequest request, string userId)
    {
        var content = await _provider.GenerateAsync(request);

        var generatedEmail = new GeneratedEmail
        {
            UserId = userId,
            Topic = request.Topic,
            Tone = request.Tone,
            Length = request.Length,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.GeneratedEmails.Add(generatedEmail);
        await _dbContext.SaveChangesAsync();

        return content;
    }

    public async Task<List<GeneratedEmailHistoryResponse>> GetHistoryAsync(string userId)
    {
        return await _dbContext.GeneratedEmails
            .Where(email => email.UserId == userId)
            .OrderByDescending(email => email.CreatedAt)
            .Take(10)
            .Select(email => new GeneratedEmailHistoryResponse
            {
                Id = email.Id,
                Topic = email.Topic,
                Tone = email.Tone,
                Length = email.Length,
                Content = email.Content,
                CreatedAt = email.CreatedAt
            })
            .ToListAsync();
    }
}