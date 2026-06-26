using System.Security.Claims;
using AiEmailGenerator.Api.DTOs.EmailGeneration;
using AiEmailGenerator.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiEmailGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmailGeneratorController : ControllerBase
{
    private readonly EmailGenerationService _service;

    public EmailGeneratorController(EmailGenerationService service)
    {
        _service = service;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<GenerateEmailResponse>> Generate(
        GenerateEmailRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return Unauthorized();
        }

        var content = await _service.GenerateAsync(request, userId);

        return Ok(new GenerateEmailResponse
        {
            Content = content
        });
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<GeneratedEmailHistoryResponse>>> GetHistory()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return Unauthorized();
        }

        var history = await _service.GetHistoryAsync(userId);

        return Ok(history);
    }
}