using AiEmailGenerator.Api.AI;
using AiEmailGenerator.Api.DTOs.EmailGeneration;
using FluentAssertions;

namespace AiEmailGenerator.Api.Tests.AI;

public class MockEmailProviderTests
{
    [Fact]
    public async Task GenerateAsync_ShouldReturnEmailContent_WithProvidedTopicToneAndLength()
    {
        // Arrange
        var provider = new MockEmailProvider();

        var request = new GenerateEmailRequest
        {
            Topic = "Follow up after interview",
            Tone = "Professional",
            Length = "Medium"
        };

        // Act
        var result = await provider.GenerateAsync(request);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
        result.Should().Contain("Follow up after interview");
        result.Should().Contain("Professional");
        result.Should().Contain("Medium");
        result.Should().Contain("Subject:");
    }
}