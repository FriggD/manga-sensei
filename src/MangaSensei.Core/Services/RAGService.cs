using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace MangaSensei.Core.Services;

public class RAGService : IRAGService
{
    private readonly IVectorIndexService _vectorService;
    private readonly IDocumentChunkRepository _chunkRepository;
    private readonly ILogger<RAGService> _logger;

    public RAGService(
        IVectorIndexService vectorService,
        IDocumentChunkRepository chunkRepository,
        ILogger<RAGService> logger)
    {
        _vectorService = vectorService;
        _chunkRepository = chunkRepository;
        _logger = logger;
    }

    public async Task<RAGResult> RetrieveContextAsync(RAGQuery query, UserProfile userProfile)
    {
        try
        {
            // 1. Semantic similarity search
            var queryEmbedding = await _vectorService.GenerateEmbeddingAsync(query.QueryText);
            var candidates = await _vectorService.SearchSimilarAsync(queryEmbedding, 50);

            // 2. Apply mandatory filters
            var filtered = ApplyMandatoryFilters(candidates, query, userProfile);

            // 3. Check if context is sufficient
            if (!filtered.Any())
            {
                return CreateFallbackResult("NO_RELEVANT_CHUNKS", query);
            }

            // 4. Rank and select final chunks
            var selected = RankAndSelect(filtered, 5);

            // 5. Assemble context with diversity
            var finalChunks = AssembleContext(selected);

            // 6. Calculate quality metrics
            var quality = CalculateQualityMetrics(finalChunks, query);

            return new RAGResult
            {
                Chunks = finalChunks,
                HasSufficientContext = true,
                Quality = quality
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving RAG context for query: {Query}", query.QueryText);
            return CreateFallbackResult("RETRIEVAL_ERROR", query);
        }
    }

    private List<DocumentChunk> ApplyMandatoryFilters(List<DocumentChunk> candidates, RAGQuery query, UserProfile userProfile)
    {
        return candidates.Where(chunk =>
            ValidateConceptAssociation(chunk, query) &&
            ValidateLanguageCompatibility(chunk, query) &&
            ValidateDifficultyLevel(chunk, userProfile) &&
            ValidateSourceReliability(chunk)
        ).ToList();
    }

    private bool ValidateConceptAssociation(DocumentChunk chunk, RAGQuery query)
    {
        // Must have at least 1 concept in common
        var intersection = chunk.Concepts.Intersect(query.TargetConcepts);
        return intersection.Any() && chunk.RelevanceScore >= 0.7;
    }

    private bool ValidateLanguageCompatibility(DocumentChunk chunk, RAGQuery query)
    {
        return chunk.LanguageContext == query.Language ||
               chunk.LanguageContext == ProgrammingLanguage.LanguageAgnostic;
    }

    private bool ValidateDifficultyLevel(DocumentChunk chunk, UserProfile userProfile)
    {
        var userLevel = DetermineDifficultyLevel(userProfile);
        
        return userLevel switch
        {
            DifficultyLevel.BEGINNER => chunk.DifficultyLevel is DifficultyLevel.BEGINNER or DifficultyLevel.INTERMEDIATE,
            DifficultyLevel.INTERMEDIATE => true, // Can access all levels
            DifficultyLevel.ADVANCED => chunk.DifficultyLevel is DifficultyLevel.INTERMEDIATE or DifficultyLevel.ADVANCED,
            _ => false
        };
    }

    private bool ValidateSourceReliability(DocumentChunk chunk)
    {
        // Check quality score and recency
        return chunk.Document?.QualityScore >= 0.7 &&
               chunk.Document?.Status == DocumentStatus.INDEXED;
    }

    private List<DocumentChunk> RankAndSelect(List<DocumentChunk> chunks, int maxChunks)
    {
        return chunks
            .OrderByDescending(c => c.RelevanceScore)
            .Take(maxChunks)
            .ToList();
    }

    private List<DocumentChunk> AssembleContext(List<DocumentChunk> chunks)
    {
        // 1. Prioritize source diversity
        var bySource = chunks.GroupBy(c => c.DocumentId).ToList();
        var selected = new List<DocumentChunk>();

        // Max 2 chunks per source
        foreach (var sourceGroup in bySource)
        {
            selected.AddRange(sourceGroup.Take(2));
            if (selected.Count >= 5) break;
        }

        // 2. Remove semantic redundancy
        var final = RemoveSemanticRedundancy(selected.Take(5).ToList());

        // 3. Ensure token limits
        return EnsureTokenLimits(final, 2000);
    }

    private List<DocumentChunk> RemoveSemanticRedundancy(List<DocumentChunk> chunks)
    {
        if (!chunks.Any()) return chunks;

        var selected = new List<DocumentChunk> { chunks[0] }; // Always include highest ranked

        foreach (var chunk in chunks.Skip(1))
        {
            if (!IsSemanticallySimilar(chunk, selected))
            {
                selected.Add(chunk);
                if (selected.Count >= 5) break;
            }
        }

        return selected;
    }

    private bool IsSemanticallySimilar(DocumentChunk chunk, List<DocumentChunk> existing)
    {
        foreach (var existingChunk in existing)
        {
            var similarity = CalculateCosineSimilarity(chunk.Embedding, existingChunk.Embedding);
            if (similarity > 0.85) return true;
        }
        return false;
    }

    private List<DocumentChunk> EnsureTokenLimits(List<DocumentChunk> chunks, int maxTokens)
    {
        var totalTokens = 0;
        var result = new List<DocumentChunk>();

        foreach (var chunk in chunks)
        {
            if (totalTokens + chunk.TokenCount <= maxTokens)
            {
                result.Add(chunk);
                totalTokens += chunk.TokenCount;
            }
            else
            {
                break;
            }
        }

        return result;
    }

    private QualityMetrics CalculateQualityMetrics(List<DocumentChunk> chunks, RAGQuery query)
    {
        if (!chunks.Any())
        {
            return new QualityMetrics();
        }

        return new QualityMetrics
        {
            RetrievalPrecision = CalculatePrecision(chunks, query),
            ContextRelevance = chunks.Average(c => c.RelevanceScore),
            SourceDiversity = chunks.Select(c => c.DocumentId).Distinct().Count(),
            AverageRelevanceScore = chunks.Average(c => c.RelevanceScore)
        };
    }

    private double CalculatePrecision(List<DocumentChunk> chunks, RAGQuery query)
    {
        var relevantChunks = chunks.Count(c => 
            c.Concepts.Intersect(query.TargetConcepts).Any() && 
            c.RelevanceScore >= 0.7);
        
        return chunks.Count > 0 ? (double)relevantChunks / chunks.Count : 0;
    }

    private RAGResult CreateFallbackResult(string scenario, RAGQuery query)
    {
        var message = scenario switch
        {
            "NO_RELEVANT_CHUNKS" => $"Não encontrei informações específicas sobre {string.Join(", ", query.TargetConcepts)} em {query.Language}.",
            "INSUFFICIENT_LEVEL" => "Não tenho conteúdo adequado ao seu nível atual para este conceito.",
            "LANGUAGE_NOT_SUPPORTED" => $"Ainda não tenho informações suficientes sobre {string.Join(", ", query.TargetConcepts)} em {query.Language}.",
            "RETRIEVAL_ERROR" => "Ocorreu um erro ao recuperar informações. Tente novamente.",
            _ => "Não foi possível encontrar informações relevantes."
        };

        return new RAGResult
        {
            Chunks = new List<DocumentChunk>(),
            HasSufficientContext = false,
            FallbackMessage = message,
            Quality = new QualityMetrics()
        };
    }

    private DifficultyLevel DetermineDifficultyLevel(UserProfile userProfile)
    {
        // Simplified logic - should be based on user's mastery levels
        var avgMastery = userProfile.ConceptMasteries.Any() ? 
            userProfile.ConceptMasteries.Average(cm => (double)cm.Status) / 3.0 : 0.5;
        
        return avgMastery switch
        {
            >= 0.8 => DifficultyLevel.ADVANCED,
            >= 0.5 => DifficultyLevel.INTERMEDIATE,
            _ => DifficultyLevel.BEGINNER
        };
    }

    private double CalculateCosineSimilarity(float[] vector1, float[] vector2)
    {
        if (vector1.Length != vector2.Length) return 0;

        var dotProduct = vector1.Zip(vector2, (a, b) => a * b).Sum();
        var magnitude1 = Math.Sqrt(vector1.Sum(x => x * x));
        var magnitude2 = Math.Sqrt(vector2.Sum(x => x * x));

        if (magnitude1 == 0 || magnitude2 == 0) return 0;

        return dotProduct / (magnitude1 * magnitude2);
    }
}