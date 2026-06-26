using System.Security.Claims;
using AiEmailGenerator.Api.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiEmailGenerator.Api.Tests.Controllers;

public class ProfileControllerTests
{
    [Fact]
    public void GetProfile_ShouldReturnUserProfile_FromClaims()
    {
        // Arrange
        var controller = new ProfileController();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "user-123"),
            new(ClaimTypes.Email, "test@test.com")
        };

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims))
            }
        };

        // Act
        var result = controller.GetProfile();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);

        var value = okResult.Value;

        Assert.Equal("user-123", value!.GetType().GetProperty("id")?.GetValue(value));
        Assert.Equal("test@test.com", value.GetType().GetProperty("email")?.GetValue(value));
        Assert.Equal("Free", value.GetType().GetProperty("plan")?.GetValue(value));
    }
}