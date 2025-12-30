using Microsoft.AspNetCore.Mvc;
using MangaSensei.Api.Models;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;

namespace MangaSensei.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KatasController : ControllerBase
{
    private readonly IKataGenerationService _kataService;
    private readonly IGapManagementService _gapService;
    private readonly ILogger<KatasController> _logger;

    public KatasController(
        IKataGenerationService kataService,
        IGapManagementService gapService,
        ILogger<KatasController> logger)
    {
        _kataService = kataService;
        _gapService = gapService;
        _logger = logger;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<KataDto>>> GetUserKatas(string userId)
    {
        try
        {
            var katas = await _kataService.GetKatasForUserAsync(userId);
            var response = katas.Select(MapToDto).ToList();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving katas for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("generate/{gapId}")]
    public async Task<ActionResult<KataDto>> GenerateKataForGap(Guid gapId)
    {
        try
        {
            // Get the gap first
            var gaps = await _gapService.GetActiveGapsAsync(""); // This needs the userId, should be improved
            var gap = gaps.FirstOrDefault(g => g.Id == gapId);
            
            if (gap == null)
            {
                return NotFound($"Gap {gapId} not found or not active");
            }

            var kata = await _kataService.GenerateKataForGapAsync(gap);
            if (kata == null)
            {
                return BadRequest("Could not generate kata for this gap");
            }

            return Ok(MapToDto(kata));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating kata for gap {GapId}", gapId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{kataId}/submit")]
    public async Task<ActionResult<KataResultDto>> SubmitSolution(Guid kataId, [FromBody] SubmitSolutionRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.SolutionCode))
            {
                return BadRequest("Solution code is required");
            }

            var result = await _kataService.ValidateKataSolutionAsync(kataId, request.SolutionCode);
            var response = MapResultToDto(result);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting solution for kata {KataId}", kataId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{kataId}")]
    public async Task<ActionResult<KataDto>> GetKata(Guid kataId)
    {
        try
        {
            // This would need to be implemented in the service
            return NotFound("Kata retrieval not implemented yet");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving kata {KataId}", kataId);
            return StatusCode(500, "Internal server error");
        }
    }

    private KataDto MapToDto(Kata kata)
    {
        return new KataDto
        {
            Id = kata.Id,
            Title = kata.Title,
            Description = kata.Description,
            TargetConcept = kata.TargetConcept.ToString(),
            Language = kata.Language.ToString(),
            Difficulty = kata.Difficulty.ToString(),
            StarterCode = kata.StarterCode,
            Hints = kata.Hints,
            EstimatedTimeMinutes = kata.EstimatedTimeMinutes,
            CreatedAt = kata.CreatedAt,
            Tests = kata.Tests.Select(t => new KataTestDto
            {
                Id = t.Id,
                Name = t.Name,
                TestCode = t.TestCode,
                ExpectedOutput = t.ExpectedOutput
            }).ToList()
        };
    }

    private KataResultDto MapResultToDto(KataResult result)
    {
        return new KataResultDto
        {
            Passed = result.Passed,
            Score = result.Score,
            ExecutionTimeMs = result.ExecutionTime.TotalMilliseconds,
            Feedback = result.Feedback,
            TestResults = result.TestResults.Select(t => new TestResultDto
            {
                TestName = t.TestName,
                Passed = t.Passed,
                Error = t.Error,
                Output = t.Output
            }).ToList()
        };
    }
}