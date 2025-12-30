using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace MangaSensei.Core.Services;

public class LLMService : ILLMService
{
    private readonly IRAGService _ragService;
    private readonly ILogger<LLMService> _logger;
    private readonly HttpClient _httpClient;

    public LLMService(IRAGService ragService, ILogger<LLMService> logger, HttpClient httpClient)
    {
        _ragService = ragService;
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<LLMResponse> GenerateResponseAsync(LLMRequest request)
    {
        try
        {
            // 1. Validate input contract
            ValidateInput(request);

            // 2. Check if context is sufficient
            if (!request.Context.Any())
            {
                return CreateFallbackResponse("Contexto insuficiente para gerar resposta fundamentada.");
            }

            // 3. Assemble contextual prompt
            var prompt = AssembleContextualPrompt(request);

            // 4. Generate response with validation
            var rawResponse = await CallLLMAsync(prompt);

            // 5. Validate response for anti-hallucination
            var validatedResponse = ValidateResponse(rawResponse, request.Context);

            return validatedResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating LLM response");
            return CreateFallbackResponse("Erro interno ao gerar resposta.");
        }
    }

    private void ValidateInput(LLMRequest request)
    {
        if (!request.TargetConcepts.Any())
            throw new ArgumentException("TargetConcepts is required");

        if (string.IsNullOrEmpty(request.DidacticObjective))
            throw new ArgumentException("DidacticObjective is required");

        if (request.UserProfile == null)
            throw new ArgumentException("UserProfile is required");

        if (request.ExpectedFormat == null)
            throw new ArgumentException("ExpectedFormat is required");
    }

    private string AssembleContextualPrompt(LLMRequest request)
    {
        var prompt = new StringBuilder();

        // Context section - ALWAYS FIRST
        prompt.AppendLine("=== RETRIEVED CONTEXT ===");
        prompt.AppendLine();

        for (int i = 0; i < request.Context.Count; i++)
        {
            var chunk = request.Context[i];
            var chunkId = $"CHUNK_{i + 1:D3}";
            
            prompt.AppendLine($"[{chunkId}] Source: \"{chunk.Document?.Title} - {chunk.Section}\" | " +
                            $"Concepts: {string.Join(", ", chunk.Concepts)} | " +
                            $"Level: {chunk.DifficultyLevel}");
            prompt.AppendLine(chunk.Content);
            prompt.AppendLine();
        }

        prompt.AppendLine("=== END CONTEXT ===");
        prompt.AppendLine();

        // User profile adaptation
        prompt.AppendLine($"User Profile: {GetUserProfileSummary(request.UserProfile)}");
        prompt.AppendLine();

        // Didactic objective
        prompt.AppendLine($"Objective: {request.DidacticObjective}");
        prompt.AppendLine();

        // Anti-hallucination instructions
        prompt.AppendLine("CRITICAL INSTRUCTIONS:");
        prompt.AppendLine("1. Use ONLY information from the provided context chunks");
        prompt.AppendLine("2. Reference specific chunks when making technical claims [CHUNK_001]");
        prompt.AppendLine("3. If context is insufficient, explicitly state the limitation");
        prompt.AppendLine("4. Do NOT use external knowledge for technical content");
        prompt.AppendLine("5. Adapt explanation to user's level and preferences");
        prompt.AppendLine();

        // Response format requirements
        prompt.AppendLine($"Format: {request.ExpectedFormat.Type}");
        prompt.AppendLine($"Max Length: {request.ExpectedFormat.MaxLength} words");
        prompt.AppendLine($"Include Examples: {request.ExpectedFormat.IncludeExamples}");

        return prompt.ToString();
    }

    private async Task<string> CallLLMAsync(string prompt)
    {
        // This would integrate with actual LLM service (OpenAI, Azure OpenAI, etc.)
        // For now, returning a mock response
        
        var mockResponse = new
        {
            choices = new[]
            {
                new
                {
                    message = new
                    {
                        content = "Baseado na análise do contexto fornecido [CHUNK_001], o conceito de async/await permite execução não-bloqueante..."
                    }
                }
            }
        };

        // Simulate API call delay
        await Task.Delay(100);

        return mockResponse.choices[0].message.content;
    }

    private LLMResponse ValidateResponse(string rawResponse, List<DocumentChunk> context)
    {
        var violations = new List<string>();

        // Check for chunk references
        var hasChunkReferences = ExtractChunkReferences(rawResponse);
        
        // Check for unsourced technical claims
        var technicalClaims = ExtractTechnicalClaims(rawResponse);
        foreach (var claim in technicalClaims)
        {
            if (!IsSupportedByContext(claim, context))
            {
                violations.Add($"Unsourced technical claim: {claim}");
            }
        }

        // Check for external knowledge usage
        if (ContainsExternalKnowledge(rawResponse, context))
        {
            violations.Add("External knowledge detected");
        }

        var isGrounded = !violations.Any();
        var confidenceScore = CalculateConfidenceScore(rawResponse, context);

        if (!isGrounded)
        {
            _logger.LogWarning("LLM response validation failed: {Violations}", string.Join("; ", violations));
            return CreateFallbackResponse("Resposta não atende aos critérios de qualidade.");
        }

        return new LLMResponse
        {
            Content = rawResponse,
            ChunkReferences = hasChunkReferences,
            IsGrounded = isGrounded,
            ConfidenceScore = confidenceScore
        };
    }

    private List<string> ExtractChunkReferences(string response)
    {
        var references = new List<string>();
        var matches = System.Text.RegularExpressions.Regex.Matches(response, @"\[CHUNK_\d{3}\]");
        
        foreach (System.Text.RegularExpressions.Match match in matches)
        {
            references.Add(match.Value);
        }

        return references;
    }

    private List<string> ExtractTechnicalClaims(string response)
    {
        // Simplified extraction - should be more sophisticated
        var claims = new List<string>();
        var sentences = response.Split('.', StringSplitOptions.RemoveEmptyEntries);

        foreach (var sentence in sentences)
        {
            if (IsTechnicalClaim(sentence.Trim()))
            {
                claims.Add(sentence.Trim());
            }
        }

        return claims;
    }

    private bool IsTechnicalClaim(string sentence)
    {
        var technicalKeywords = new[] { "async", "await", "exception", "class", "method", "function", "pattern", "best practice" };
        return technicalKeywords.Any(keyword => sentence.ToLower().Contains(keyword));
    }

    private bool IsSupportedByContext(string claim, List<DocumentChunk> context)
    {
        // Check if claim is semantically similar to any context chunk
        foreach (var chunk in context)
        {
            if (SemanticSimilarity(claim, chunk.Content) > 0.7)
            {
                return true;
            }
        }
        return false;
    }

    private bool ContainsExternalKnowledge(string response, List<DocumentChunk> context)
    {
        // Check for phrases that indicate external knowledge
        var externalIndicators = new[]
        {
            "geralmente", "normalmente", "a maioria", "é comum que",
            "segundo martin fowler", "a comunidade recomenda", "em produção"
        };

        return externalIndicators.Any(indicator => 
            response.ToLower().Contains(indicator.ToLower()));
    }

    private double CalculateConfidenceScore(string response, List<DocumentChunk> context)
    {
        var chunkReferences = ExtractChunkReferences(response).Count;
        var contextSize = context.Count;
        
        if (contextSize == 0) return 0;
        
        // Higher score for more chunk references relative to context size
        var referenceRatio = Math.Min(1.0, (double)chunkReferences / contextSize);
        
        // Penalty for external knowledge indicators
        var externalPenalty = ContainsExternalKnowledge(response, context) ? 0.3 : 0;
        
        return Math.Max(0, referenceRatio - externalPenalty);
    }

    private string GetUserProfileSummary(UserProfile profile)
    {
        var avgMastery = profile.ConceptMasteries.Any() ? 
            profile.ConceptMasteries.Average(cm => (double)cm.Status) / 3.0 : 0.5;
        var level = avgMastery switch
        {
            >= 0.8 => "Advanced",
            >= 0.5 => "Intermediate", 
            _ => "Beginner"
        };

        return $"Level: {level}, Primary Language: {profile.PrimaryLanguage}";
    }

    private LLMResponse CreateFallbackResponse(string message)
    {
        return new LLMResponse
        {
            Content = message,
            ChunkReferences = new List<string>(),
            IsGrounded = false,
            ConfidenceScore = 0
        };
    }

    private double SemanticSimilarity(string text1, string text2)
    {
        // Simplified similarity - should use proper semantic similarity
        var words1 = text1.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var words2 = text2.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        var intersection = words1.Intersect(words2).Count();
        var union = words1.Union(words2).Count();
        
        return union > 0 ? (double)intersection / union : 0;
    }
}