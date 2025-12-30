using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace MangaSensei.Core.Services;

public class OpenAILLMService : ILLMService
{
    private readonly ILogger<OpenAILLMService> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public OpenAILLMService(
        ILogger<OpenAILLMService> logger, 
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _logger = logger;
        _httpClient = httpClient;
        _apiKey = configuration["OpenAI:ApiKey"] ?? throw new ArgumentException("OpenAI API key not configured");
        _model = configuration["OpenAI:Model"] ?? "gpt-4";
        
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<LLMResponse> GenerateResponseAsync(LLMRequest request)
    {
        try
        {
            ValidateInput(request);

            if (!request.Context.Any())
            {
                return CreateFallbackResponse("Contexto insuficiente para gerar resposta fundamentada.");
            }

            var prompt = AssembleContextualPrompt(request);
            var rawResponse = await CallOpenAIAsync(prompt);
            var validatedResponse = ValidateResponse(rawResponse, request.Context);

            return validatedResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating OpenAI LLM response");
            return CreateFallbackResponse("Erro interno ao gerar resposta.");
        }
    }

    private async Task<string> CallOpenAIAsync(string prompt)
    {
        var requestBody = new
        {
            model = _model,
            messages = new[]
            {
                new { role = "system", content = "You are a technical mentor that provides explanations based strictly on provided context. Never use external knowledge for technical content." },
                new { role = "user", content = prompt }
            },
            max_tokens = 1000,
            temperature = 0.3,
            top_p = 0.9
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"OpenAI API error: {response.StatusCode} - {errorContent}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<OpenAIResponse>(responseJson);

        return result?.Choices?.FirstOrDefault()?.Message?.Content ?? "No response generated";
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

        prompt.AppendLine($"User Profile: {GetUserProfileSummary(request.UserProfile)}");
        prompt.AppendLine($"Objective: {request.DidacticObjective}");
        prompt.AppendLine();

        prompt.AppendLine("CRITICAL INSTRUCTIONS:");
        prompt.AppendLine("1. Use ONLY information from the provided context chunks");
        prompt.AppendLine("2. Reference specific chunks when making technical claims [CHUNK_001]");
        prompt.AppendLine("3. If context is insufficient, explicitly state the limitation");
        prompt.AppendLine("4. Do NOT use external knowledge for technical content");
        prompt.AppendLine("5. Adapt explanation to user's level and preferences");

        return prompt.ToString();
    }

    private LLMResponse ValidateResponse(string rawResponse, List<DocumentChunk> context)
    {
        var violations = new List<string>();
        var hasChunkReferences = ExtractChunkReferences(rawResponse);
        
        var technicalClaims = ExtractTechnicalClaims(rawResponse);
        foreach (var claim in technicalClaims)
        {
            if (!IsSupportedByContext(claim, context))
            {
                violations.Add($"Unsourced technical claim: {claim}");
            }
        }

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
        
        var referenceRatio = Math.Min(1.0, (double)chunkReferences / contextSize);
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
        var words1 = text1.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var words2 = text2.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        var intersection = words1.Intersect(words2).Count();
        var union = words1.Union(words2).Count();
        
        return union > 0 ? (double)intersection / union : 0;
    }
}

public class OpenAIResponse
{
    public OpenAIChoice[]? Choices { get; set; }
}

public class OpenAIChoice
{
    public OpenAIMessage? Message { get; set; }
}

public class OpenAIMessage
{
    public string? Content { get; set; }
}