using Microsoft.AspNetCore.Mvc;
using MangaSensei.Core.Interfaces;

namespace MangaSensei.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class Context7Controller : ControllerBase
{
    private readonly IContext7Service _context7Service;
    private readonly ILogger<Context7Controller> _logger;

    public Context7Controller(IContext7Service context7Service, ILogger<Context7Controller> logger)
    {
        _context7Service = context7Service;
        _logger = logger;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeCode([FromBody] AnalyzeCodeRequest request)
    {
        try
        {
            var result = await _context7Service.AnalyzeCodeAsync(request.Code, request.Language);
            return Ok(new { analysis = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao analisar código");
            return StatusCode(500, "Erro interno do servidor");
        }
    }

    [HttpPost("explain")]
    public async Task<IActionResult> ExplainConcept([FromBody] ExplainConceptRequest request)
    {
        try
        {
            var result = await _context7Service.GenerateExplanationAsync(request.Concept, request.UserLevel);
            return Ok(new { explanation = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar explicação");
            return StatusCode(500, "Erro interno do servidor");
        }
    }

    [HttpPost("kata")]
    public async Task<IActionResult> CreateKata([FromBody] CreateKataRequest request)
    {
        try
        {
            var result = await _context7Service.CreateKataAsync(request.Gap, request.Difficulty);
            return Ok(new { kata = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar kata");
            return StatusCode(500, "Erro interno do servidor");
        }
    }
}

public record AnalyzeCodeRequest(string Code, string Language);
public record ExplainConceptRequest(string Concept, string UserLevel);
public record CreateKataRequest(string Gap, string Difficulty);