using System.Security.Claims;
using AiEmailGenerator.Api.AI;
using AiEmailGenerator.Api.Controllers;
using AiEmailGenerator.Api.DTOs.EmailGeneration;
using AiEmailGenerator.Api.Models;
using AiEmailGenerator.Api.Services;
using AiEmailGenerator.Tests;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiEmailGenerator.Api.Tests.Controllers;

public class EmailGeneratorControllerTests : TestBase
{
    [Fact]
    public async Task Generate_ShouldReturnOk_WithGeneratedEmail()
    {
        // Arrange
        var provider = new FakeEmailProvider();

        using var db = CreateDbContext();

        var service = new EmailGenerationService(provider, db);
        var controller = new EmailGeneratorController(service);

        controller.ControllerContext = CreateControllerContextWithUser("user-123");

        var request = new GenerateEmailRequest
        {
            Topic = "Interview follow up",
            Tone = "Professional",
            Length = "Medium"
        };

        // Act
        var result = await controller.Generate(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GenerateEmailResponse>(okResult.Value);

        response.Content.Should().Be("Generated email content");

        db.GeneratedEmails.Should().ContainSingle();

        var savedEmail = db.GeneratedEmails.Single();

        savedEmail.UserId.Should().Be("user-123");
        savedEmail.Topic.Should().Be("Interview follow up");
        savedEmail.Tone.Should().Be("Professional");
        savedEmail.Length.Should().Be("Medium");
        savedEmail.Content.Should().Be("Generated email content");
    }

    [Fact]
    public async Task GetHistory_ShouldReturnOnlyCurrentUserEmails()
    {
        // Arrange
        using var db = CreateDbContext();

        db.GeneratedEmails.AddRange(
            new GeneratedEmail
            {
                UserId = "user-123",
                Topic = "First email",
                Tone = "Professional",
                Length = "Short",
                Content = "First content",
                CreatedAt = DateTime.UtcNow.AddMinutes(-10)
            },
            new GeneratedEmail
            {
                UserId = "user-123",
                Topic = "Second email",
                Tone = "Friendly",
                Length = "Medium",
                Content = "Second content",
                CreatedAt = DateTime.UtcNow
            },
            new GeneratedEmail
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
        var controller = new EmailGeneratorController(service);

        controller.ControllerContext = CreateControllerContextWithUser("user-123");

        // Act
        var result = await controller.GetHistory();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var history = Assert.IsType<List<GeneratedEmailHistoryResponse>>(okResult.Value);

        history.Should().HaveCount(2);
        history.Should().OnlyContain(email =>
            email.Topic == "First email" ||
            email.Topic == "Second email");

        history.Should().NotContain(email => email.Topic == "Other user email");

        history[0].Topic.Should().Be("Second email");
        history[1].Topic.Should().Be("First email");
    }

    private static ControllerContext CreateControllerContextWithUser(string userId)
    {
        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.NameIdentifier, userId)
                    ], "TestAuth"))
            }
        };
    }

    private class FakeEmailProvider : IEmailProvider
    {
        public Task<string> GenerateAsync(GenerateEmailRequest request)
        {
            return Task.FromResult("Generated email content");
        }
    }
}