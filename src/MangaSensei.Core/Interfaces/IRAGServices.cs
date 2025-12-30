using MangaSensei.Core.Domain;

namespace MangaSensei.Core.Interfaces;

public interface IDocumentIngestionService
{
    Task<Document> IngestDocumentAsync(Stream documentStream, string fileName, string author, string? sourceUrl = null);
    Task<bool> ValidateDocumentAsync(Document document);
    Task<List<DocumentChunk>> ProcessDocumentAsync(Document document);
}

public interface IRAGService
{
    Task<RAGResult> RetrieveContextAsync(RAGQuery query, UserProfile userProfile);
}

public interface ILLMService
{
    Task<LLMResponse> GenerateResponseAsync(LLMRequest request);
}

public interface IVectorIndexService
{
    Task IndexChunksAsync(List<DocumentChunk> chunks);
    Task<List<DocumentChunk>> SearchSimilarAsync(float[] queryEmbedding, int maxResults = 50);
    Task<float[]> GenerateEmbeddingAsync(string text);
}

public class RAGQuery
{
    public List<ConceptType> TargetConcepts { get; set; } = new();
    public ProgrammingLanguage Language { get; set; }
    public string QueryText { get; set; } = string.Empty;
    public DifficultyLevel UserLevel { get; set; }
}

public class RAGResult
{
    public List<DocumentChunk> Chunks { get; set; } = new();
    public bool HasSufficientContext { get; set; }
    public string? FallbackMessage { get; set; }
    public QualityMetrics Quality { get; set; } = new();
}

public class QualityMetrics
{
    public double RetrievalPrecision { get; set; }
    public double ContextRelevance { get; set; }
    public int SourceDiversity { get; set; }
    public double AverageRelevanceScore { get; set; }
}

public class LLMRequest
{
    public List<ConceptType> TargetConcepts { get; set; } = new();
    public string DidacticObjective { get; set; } = string.Empty;
    public List<DocumentChunk> Context { get; set; } = new();
    public UserProfile UserProfile { get; set; } = null!;
    public ResponseFormat ExpectedFormat { get; set; } = new();
}

public class LLMResponse
{
    public string Content { get; set; } = string.Empty;
    public List<string> ChunkReferences { get; set; } = new();
    public bool IsGrounded { get; set; }
    public double ConfidenceScore { get; set; }
}

public class ResponseFormat
{
    public string Type { get; set; } = "explanation";
    public int MaxLength { get; set; } = 500;
    public bool IncludeExamples { get; set; } = true;
}