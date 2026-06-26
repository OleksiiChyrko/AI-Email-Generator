using AiEmailGenerator.Api.AI;
using AiEmailGenerator.Api.DTOs.EmailGeneration;
using AiEmailGenerator.Api.Services;
using AiEmailGenerator.Tests;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AiEmailGenerator.Api.Tests.Services;

public class EmailGenerationServiceTests : TestBase
{
    [Fact]
    public async Task GenerateAsync_ShouldReturnResult_FromEmailProvider_AndSaveGeneratedEmail()
    {
        // Arrange
        var provider = new FakeEmailProvider();

        using var db = CreateDbContext();

        var service = new EmailGenerationService(provider, db);

        var request = new GenerateEmailRequest
        {
            Topic = "Welcome email",
            Tone = "Friendly",
            Length = "Short"
        };

        // Act
        var result = await service.GenerateAsync(request, "user-123");

        // Assert
        result.Should().Be("Generated email content");
        provider.WasCalled.Should().BeTrue();

        var savedEmail = await db.GeneratedEmails.SingleAsync();

        savedEmail.UserId.Should().Be("user-123");
        savedEmail.Topic.Should().Be("Welcome email");
        savedEmail.Tone.Should().Be("Friendly");
        savedEmail.Length.Should().Be("Short");
        savedEmail.Content.Should().Be("Generated email content");
    }

    [Fact]
    public async Task GetHistoryAsync_ShouldReturnOnlyCurrentUserEmails_OrderedByNewestFirst()
    {
        // Arrange
        using var db = CreateDbContext();

        db.GeneratedEmails.AddRange(
            new()
            {
                UserId = "user-123",
                Topic = "Old email",
                Tone = "Professional",
                Length = "Short",
                Content = "Old content",
                CreatedAt = DateTime.UtcNow.AddMinutes(-10)
            },
            new()
            {
                UserId = "user-123",
                Topic = "New email",
                Tone = "Friendly",
                Length = "Medium",
                Content = "New content",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                UserId = "another-user",
                Topic = "Other user email",
                Tone = "Casual",
                Length = "Long",
                Content = "Other content",
                CreatedAt = DateTime.UtcNow
            }
        );

        await db.SaveChangesAsync();

        var service = new EmailGenerationService(new FakeEmailProvider(), db);

        // Act
        var history = await service.GetHistoryAsync("user-123");

        // Assert
        history.Should().HaveCount(2);
        history[0].Topic.Should().Be("New email");
        history[1].Topic.Should().Be("Old email");
        history.Should().NotContain(email => email.Topic == "Other user email");
    }

    private class FakeEmailProvider : IEmailProvider
    {
        public bool WasCalled { get; private set; }

        public Task<string> GenerateAsync(GenerateEmailRequest request)
        {
            WasCalled = true;
            return Task.FromResult("Generated email content");
        }
    }
}