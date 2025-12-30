using Microsoft.AspNetCore.Mvc;
using MangaSensei.Api.Models;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;

namespace MangaSensei.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GapsController : ControllerBase
{
    private readonly IGapManagementService _gapService;
    private readonly ILogger<GapsController> _logger;

    public GapsController(IGapManagementService gapService, ILogger<GapsController> logger)
    {
        _gapService = gapService;
        _logger = logger;
    }

    [HttpGet("user/{userId}/active")]
    public async Task<ActionResult<List<GapDto>>> GetActiveGaps(string userId)
    {
        try
        {
            var gaps = await _gapService.GetActiveGapsAsync(userId);
            var response = gaps.Select(MapToDto).ToList();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active gaps for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("user/{userId}/resolved")]
    public async Task<ActionResult<List<GapDto>>> GetResolvedGaps(string userId, [FromQuery] int days = 90)
    {
        try
        {
            var gaps = await _gapService.GetResolvedGapsAsync(userId, days);
            var response = gaps.Select(MapToDto).ToList();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving resolved gaps for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{gapId}/status")]
    public async Task<ActionResult<GapDto>> UpdateGapStatus(Guid gapId, [FromBody] UpdateGapStatusRequest request)
    {
        try
        {
            if (!Enum.TryParse<GapStatus>(request.Status, out var status))
            {
                return BadRequest($"Invalid status: {request.Status}");
            }

            var gap = await _gapService.UpdateGapStatusAsync(gapId, status);
            if (gap == null)
            {
                return NotFound($"Gap {gapId} not found");
            }

            return Ok(MapToDto(gap));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating gap status for {GapId}", gapId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("user/{userId}/process-lifecycle")]
    public async Task<ActionResult> ProcessGapLifecycle(string userId)
    {
        try
        {
            await _gapService.ProcessGapLifecycleAsync(userId);
            return Ok(new { message = "Gap lifecycle processed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing gap lifecycle for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    private GapDto MapToDto(Gap gap)
    {
        return new GapDto
        {
            Id = gap.Id,
            Concept = gap.Concept.ToString(),
            Language = gap.Language.ToString(),
            Status = gap.Status.ToString(),
            Severity = gap.Severity.ToString(),
            Confidence = gap.Confidence,
            Recurrence = gap.Recurrence,
            FirstDetectedAt = gap.FirstDetectedAt,
            LastDetectedAt = gap.LastDetectedAt,
            ResolvedAt = gap.ResolvedAt,
            EvidenceCount = gap.EvidenceIds.Count,
            RelatedKataCount = gap.RelatedKataIds.Count
        };
    }
}