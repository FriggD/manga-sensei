using Microsoft.AspNetCore.Mvc;
using MangaSensei.Api.Models;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using MangaSensei.Infrastructure.Repositories;

namespace MangaSensei.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly ICodeAnalysisService _analysisService;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IGapManagementService _gapManagementService;
    private readonly ILogger<AnalysisController> _logger;

    public AnalysisController(
        ICodeAnalysisService analysisService,
        IUserProfileRepository userProfileRepository,
        IGapManagementService gapManagementService,
        ILogger<AnalysisController> logger)
    {
        _analysisService = analysisService;
        _userProfileRepository = userProfileRepository;
        _gapManagementService = gapManagementService;
        _logger = logger;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<AnalyzeCodeResponse>> AnalyzeCode([FromBody] AnalyzeCodeRequest request)
    {
        try
        {
            // Validate request
            if (string.IsNullOrWhiteSpace(request.Code))
            {
                return BadRequest("Code is required");
            }

            if (!Enum.TryParse<ProgrammingLanguage>(request.Language, true, out var language))
            {
                return BadRequest($"Unsupported language: {request.Language}");
            }

            // Get user ID (simplified for Phase 1)
            var userId = HttpContext.Request.Headers["X-User-Id"].FirstOrDefault() ?? "anonymous";

            // Perform analysis
            var analysis = await _analysisService.AnalyzeCodeAsync(
                request.Code, 
                language, 
                userId, 
                "test.cs");

            // Store analysis in user profile
            await _userProfileRepository.AddAnalysisAsync(userId, analysis);

            // Detect and manage gaps
            var detectedGaps = await _gapManagementService.DetectGapsFromEvidencesAsync(userId, analysis.Evidences);
            
            // Process gap lifecycle
            await _gapManagementService.ProcessGapLifecycleAsync(userId);

            // Update concept masteries
            await UpdateConceptMasteries(userId, analysis);

            // Return response
            var response = MapToResponse(analysis);
            return Ok(response);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogWarning(ex, "Unsupported language analysis attempted");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing code");
            return StatusCode(500, "Internal server error during analysis");
        }
    }

    [HttpGet("profile/{userId}")]
    public async Task<ActionResult<UserProfileResponse>> GetUserProfile(string userId)
    {
        try
        {
            var profile = await _userProfileRepository.GetByUserIdAsync(userId);
            if (profile == null)
            {
                return NotFound($"Profile not found for user: {userId}");
            }

            var response = new UserProfileResponse
            {
                UserId = profile.UserId,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt,
                TotalAnalyses = profile.AnalysisHistory.Count,
                ConceptMasteries = profile.ConceptMasteries.Select(m => new ConceptMasteryDto
                {
                    Concept = m.Concept.ToString(),
                    Language = m.Language.ToString(),
                    Status = m.Status.ToString(),
                    Confidence = m.Confidence,
                    EvidenceCount = m.EvidenceCount,
                    FirstObservedAt = m.FirstObservedAt,
                    LastObservedAt = m.LastObservedAt
                }).ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user profile for {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    private async Task UpdateConceptMasteries(string userId, CodeAnalysis analysis)
    {
        var conceptGroups = analysis.Evidences
            .Where(e => e.Metadata.ContainsKey("concept"))
            .GroupBy(e => new { 
                Concept = Enum.Parse<ConceptType>(e.Metadata["concept"].ToString()!),
                Language = e.Language 
            });

        foreach (var group in conceptGroups)
        {
            var evidenceCount = group.Count();
            var avgConfidence = group.Average(e => e.Confidence);
            
            // Simple mastery calculation for Phase 1
            var status = CalculateMasteryStatus(evidenceCount, avgConfidence);

            var mastery = new ConceptMastery
            {
                Concept = group.Key.Concept,
                Language = group.Key.Language,
                Status = status,
                Confidence = avgConfidence,
                EvidenceCount = evidenceCount,
                FirstObservedAt = DateTime.UtcNow,
                LastObservedAt = DateTime.UtcNow
            };

            await _userProfileRepository.UpdateConceptMasteryAsync(userId, mastery);
        }
    }

    private MasteryLevel CalculateMasteryStatus(int evidenceCount, double avgConfidence)
    {
        // Simple heuristic for Phase 1
        if (evidenceCount >= 5 && avgConfidence > 0.8)
            return MasteryLevel.Practicing;
        else if (evidenceCount >= 2)
            return MasteryLevel.Learning;
        else
            return MasteryLevel.Unknown;
    }

    private AnalyzeCodeResponse MapToResponse(CodeAnalysis analysis)
    {
        return new AnalyzeCodeResponse
        {
            AnalysisId = analysis.Id,
            Language = analysis.Language.ToString(),
            LinesOfCode = analysis.LinesOfCode,
            AnalyzedAt = analysis.AnalyzedAt,
            Evidences = analysis.Evidences.Select(e => new EvidenceDto
            {
                Id = e.Id,
                Type = e.Type,
                Description = e.Description,
                Confidence = e.Confidence,
                Location = new EvidenceLocationDto
                {
                    File = e.Location.File,
                    StartLine = e.Location.StartLine,
                    EndLine = e.Location.EndLine,
                    StartColumn = e.Location.StartColumn,
                    EndColumn = e.Location.EndColumn
                },
                Concept = e.Metadata.GetValueOrDefault("concept", "Unknown").ToString()
            }).ToList(),
            Metrics = new AnalysisMetricsDto
            {
                TotalPatterns = analysis.Metrics.TotalPatterns,
                AverageConfidence = analysis.Metrics.AverageConfidence,
                ProcessingTimeMs = analysis.Metrics.ProcessingTime.TotalMilliseconds,
                ConceptCounts = analysis.Metrics.ConceptCounts.ToDictionary(
                    kvp => kvp.Key.ToString(),
                    kvp => kvp.Value
                )
            }
        };
    }
}