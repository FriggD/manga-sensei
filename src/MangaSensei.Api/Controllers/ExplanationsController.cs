/*
using Microsoft.AspNetCore.Mvc;
using MangaSensei.Core.Interfaces;
using MangaSensei.Core.Domain;

namespace MangaSensei.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExplanationsController : ControllerBase
{
    private readonly IRAGService _ragService;
    private readonly ILLMService _llmService;
    private readonly IUserProfileRepository _userRepository;
    private readonly ILogger<ExplanationsController> _logger;

    public ExplanationsController(
        IRAGService ragService,
        ILLMService llmService,
        IUserProfileRepository userRepository,
        ILogger<ExplanationsController> logger)
    {
        _ragService = ragService;
        _llmService = llmService;
        _userRepository = userRepository;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<ExplanationResponse>> GenerateExplanation([FromBody] ExplanationRequest request)
    {
        try
        {
            // Get user profile
            var userProfile = await _userRepository.GetByUserIdAsync(request.UserId);
            if (userProfile == null)
                return BadRequest("User profile not found");

            // Parse concepts and language
            var concepts = request.Concepts.Select(c => Enum.Parse<ConceptType>(c)).ToList();
            var language = Enum.Parse<ProgrammingLanguage>(request.Language);
            var userLevel = DetermineDifficultyLevel(userProfile);

            // Create RAG query
            var ragQuery = new RAGQuery
            {
                TargetConcepts = concepts,
                Language = language,
                QueryText = request.Query,
                UserLevel = userLevel
            };

            // Retrieve context
            var ragResult = await _ragService.RetrieveContextAsync(ragQuery, userProfile);

            // Check if context is sufficient
            if (!ragResult.HasSufficientContext)
            {
                return Ok(new ExplanationResponse
                {
                    Content = ragResult.FallbackMessage ?? "Contexto insuficiente para gerar explicação.",
                    IsGrounded = false,
                    HasSufficientContext = false,
                    Quality = ragResult.Quality
                });
            }

            // Generate LLM response
            var llmRequest = new LLMRequest
            {
                TargetConcepts = concepts,
                DidacticObjective = request.Objective ?? "Explain concept based on user's gaps",
                Context = ragResult.Chunks,
                UserProfile = userProfile,
                ExpectedFormat = new ResponseFormat
                {
                    Type = request.Format ?? "explanation",
                    MaxLength = request.MaxLength ?? 500,
                    IncludeExamples = request.IncludeExamples ?? true
                }
            };

            var llmResponse = await _llmService.GenerateResponseAsync(llmRequest);

            return Ok(new ExplanationResponse
            {
                Content = llmResponse.Content,
                IsGrounded = llmResponse.IsGrounded,
                HasSufficientContext = true,
                ChunkReferences = llmResponse.ChunkReferences,
                ConfidenceScore = llmResponse.ConfidenceScore,
                Quality = ragResult.Quality,
                SourceChunks = ragResult.Chunks.Select(c => new SourceChunk
                {
                    Id = c.Id,
                    Source = $"{c.Document?.Title} - {c.Section}",
                    Concepts = c.Concepts.Select(concept => concept.ToString()).ToList(),
                    DifficultyLevel = c.DifficultyLevel.ToString()
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating explanation for user: {UserId}", request.UserId);
            return StatusCode(500, "Error generating explanation");
        }
    }

    [HttpPost("validate-context")]
    public async Task<ActionResult<ContextValidationResponse>> ValidateContext([FromBody] ContextValidationRequest request)
    {
        try
        {
            var userProfile = await _userRepository.GetByUserIdAsync(request.UserId);
            if (userProfile == null)
                return BadRequest("User profile not found");

            var concepts = request.Concepts.Select(c => Enum.Parse<ConceptType>(c)).ToList();
            var language = Enum.Parse<ProgrammingLanguage>(request.Language);
            var userLevel = DetermineDifficultyLevel(userProfile);

            var ragQuery = new RAGQuery
            {
                TargetConcepts = concepts,
                Language = language,
                QueryText = request.Query,
                UserLevel = userLevel
            };

            var ragResult = await _ragService.RetrieveContextAsync(ragQuery, userProfile);

            return Ok(new ContextValidationResponse
            {
                HasSufficientContext = ragResult.HasSufficientContext,
                ChunkCount = ragResult.Chunks.Count,
                Quality = ragResult.Quality,
                FallbackMessage = ragResult.FallbackMessage,
                AvailableSources = ragResult.Chunks.Select(c => c.Document?.Title).Distinct().ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating context for user: {UserId}", request.UserId);
            return StatusCode(500, "Error validating context");
        }
    }

    private DifficultyLevel DetermineDifficultyLevel(UserProfile userProfile)
    {
        var avgMastery = userProfile.ConceptMasteries.Values.DefaultIfEmpty(0.5).Average();
        
        return avgMastery switch
        {
            >= 0.8 => DifficultyLevel.ADVANCED,
            >= 0.5 => DifficultyLevel.INTERMEDIATE,
            _ => DifficultyLevel.BEGINNER
        };
    }
}

public class ExplanationRequest
{
    public string UserId { get; set; } = string.Empty;
    public List<string> Concepts { get; set; } = new();
    public string Language { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public string? Objective { get; set; }
    public string? Format { get; set; }
    public int? MaxLength { get; set; }
    public bool? IncludeExamples { get; set; }
}

public class ExplanationResponse
{
    public string Content { get; set; } = string.Empty;
    public bool IsGrounded { get; set; }
    public bool HasSufficientContext { get; set; }
    public List<string> ChunkReferences { get; set; } = new();
    public double ConfidenceScore { get; set; }
    public QualityMetrics Quality { get; set; } = new();
    public List<SourceChunk> SourceChunks { get; set; } = new();
}

public class SourceChunk
{
    public Guid Id { get; set; }
    public string Source { get; set; } = string.Empty;
    public List<string> Concepts { get; set; } = new();
    public string DifficultyLevel { get; set; } = string.Empty;
}

public class ContextValidationRequest
{
    public string UserId { get; set; } = string.Empty;
    public List<string> Concepts { get; set; } = new();
    public string Language { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
}

public class ContextValidationResponse
{
    public bool HasSufficientContext { get; set; }
    public int ChunkCount { get; set; }
    public QualityMetrics Quality { get; set; } = new();
    public string? FallbackMessage { get; set; }
    public List<string> AvailableSources { get; set; } = new();
}
*/