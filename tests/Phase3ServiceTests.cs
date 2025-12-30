using Xunit;
using Microsoft.Extensions.Logging;
using Moq;
using MangaSensei.Core.Services;
using MangaSensei.Core.Interfaces;
using MangaSensei.Core.Domain;

namespace MangaSensei.Tests;

public class RAGServiceTests
{
    private readonly Mock<IVectorIndexService> _mockVectorService;
    private readonly Mock<IDocumentChunkRepository> _mockChunkRepository;
    private readonly Mock<ILogger<RAGService>> _mockLogger;
    private readonly RAGService _ragService;

    public RAGServiceTests()
    {
        _mockVectorService = new Mock<IVectorIndexService>();
        _mockChunkRepository = new Mock<IDocumentChunkRepository>();
        _mockLogger = new Mock<ILogger<RAGService>>();
        _ragService = new RAGService(_mockVectorService.Object, _mockChunkRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task RetrieveContextAsync_WithMatchingConcepts_ReturnsRelevantChunks()
    {
        // Arrange
        var query = new RAGQuery
        {
            TargetConcepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
            Language = ProgrammingLanguage.CSharp,
            QueryText = "async await pattern",
            UserLevel = DifficultyLevel.INTERMEDIATE
        };

        var userProfile = new UserProfile
        {
            UserId = "test-user",
            ConceptMasteries = new Dictionary<ConceptType, double>
            {
                { ConceptType.ASYNC_FLOW, 0.6 }
            }
        };

        var mockChunks = new List<DocumentChunk>
        {
            new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Content = "Async/await allows non-blocking operations...",
                Concepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
                LanguageContext = ProgrammingLanguage.CSharp,
                DifficultyLevel = DifficultyLevel.INTERMEDIATE,
                RelevanceScore = 0.85,
                Document = new Document { QualityScore = 0.8, Status = DocumentStatus.INDEXED }
            }
        };

        _mockVectorService.Setup(x => x.GenerateEmbeddingAsync(It.IsAny<string>()))
            .ReturnsAsync(new float[1536]);
        
        _mockVectorService.Setup(x => x.SearchSimilarAsync(It.IsAny<float[]>(), It.IsAny<int>()))
            .ReturnsAsync(mockChunks);

        // Act
        var result = await _ragService.RetrieveContextAsync(query, userProfile);

        // Assert
        Assert.True(result.HasSufficientContext);
        Assert.Single(result.Chunks);
        Assert.True(result.Quality.RetrievalPrecision > 0);
    }

    [Fact]
    public async Task RetrieveContextAsync_WithNoMatchingConcepts_ReturnsFallback()
    {
        // Arrange
        var query = new RAGQuery
        {
            TargetConcepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
            Language = ProgrammingLanguage.CSharp,
            QueryText = "async await pattern",
            UserLevel = DifficultyLevel.INTERMEDIATE
        };

        var userProfile = new UserProfile
        {
            UserId = "test-user",
            ConceptMasteries = new Dictionary<ConceptType, double>()
        };

        _mockVectorService.Setup(x => x.GenerateEmbeddingAsync(It.IsAny<string>()))
            .ReturnsAsync(new float[1536]);
        
        _mockVectorService.Setup(x => x.SearchSimilarAsync(It.IsAny<float[]>(), It.IsAny<int>()))
            .ReturnsAsync(new List<DocumentChunk>());

        // Act
        var result = await _ragService.RetrieveContextAsync(query, userProfile);

        // Assert
        Assert.False(result.HasSufficientContext);
        Assert.Empty(result.Chunks);
        Assert.NotNull(result.FallbackMessage);
        Assert.Contains("Não encontrei informações", result.FallbackMessage);
    }

    [Fact]
    public async Task RetrieveContextAsync_FiltersIncompatibleLanguage()
    {
        // Arrange
        var query = new RAGQuery
        {
            TargetConcepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
            Language = ProgrammingLanguage.CSharp,
            QueryText = "async await pattern",
            UserLevel = DifficultyLevel.INTERMEDIATE
        };

        var userProfile = new UserProfile
        {
            UserId = "test-user",
            ConceptMasteries = new Dictionary<ConceptType, double>
            {
                { ConceptType.ASYNC_FLOW, 0.6 }
            }
        };

        var mockChunks = new List<DocumentChunk>
        {
            new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Content = "Python async/await...",
                Concepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
                LanguageContext = ProgrammingLanguage.Python, // Different language
                DifficultyLevel = DifficultyLevel.INTERMEDIATE,
                RelevanceScore = 0.85,
                Document = new Document { QualityScore = 0.8, Status = DocumentStatus.INDEXED }
            }
        };

        _mockVectorService.Setup(x => x.GenerateEmbeddingAsync(It.IsAny<string>()))
            .ReturnsAsync(new float[1536]);
        
        _mockVectorService.Setup(x => x.SearchSimilarAsync(It.IsAny<float[]>(), It.IsAny<int>()))
            .ReturnsAsync(mockChunks);

        // Act
        var result = await _ragService.RetrieveContextAsync(query, userProfile);

        // Assert
        Assert.False(result.HasSufficientContext);
        Assert.Empty(result.Chunks);
    }
}

public class DocumentIngestionServiceTests
{
    private readonly Mock<IVectorIndexService> _mockVectorService;
    private readonly Mock<ILogger<DocumentIngestionService>> _mockLogger;
    private readonly DocumentIngestionService _ingestionService;

    public DocumentIngestionServiceTests()
    {
        _mockVectorService = new Mock<IVectorIndexService>();
        _mockLogger = new Mock<ILogger<DocumentIngestionService>>();
        _ingestionService = new DocumentIngestionService(_mockVectorService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task IngestDocumentAsync_ValidMarkdown_ProcessesSuccessfully()
    {
        // Arrange
        var content = "# Test Document\n\nThis is about async/await in C#.\n\n```csharp\nasync Task Method() { }\n```";
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        
        _mockVectorService.Setup(x => x.GenerateEmbeddingAsync(It.IsAny<string>()))
            .ReturnsAsync(new float[1536]);

        // Act
        var result = await _ingestionService.IngestDocumentAsync(stream, "test.md", "Test Author");

        // Assert
        Assert.Equal(DocumentStatus.INDEXED, result.Status);
        Assert.True(result.QualityScore >= 0.7);
        Assert.NotEmpty(result.Chunks);
        Assert.All(result.Chunks, chunk => 
        {
            Assert.NotEmpty(chunk.Content);
            Assert.NotEmpty(chunk.Section);
            Assert.NotEmpty(chunk.Concepts);
        });
    }

    [Fact]
    public void ValidateUpload_OversizedFile_ThrowsException()
    {
        // Arrange
        var largeContent = new string('x', 51 * 1024 * 1024); // 51MB
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(largeContent));

        // Act & Assert
        var exception = Assert.ThrowsAsync<ArgumentException>(
            () => _ingestionService.IngestDocumentAsync(stream, "large.txt", "Author"));
        
        Assert.Contains("50MB limit", exception.Result.Message);
    }

    [Fact]
    public void ValidateUpload_UnsupportedFileType_ThrowsException()
    {
        // Arrange
        var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        // Act & Assert
        var exception = Assert.ThrowsAsync<ArgumentException>(
            () => _ingestionService.IngestDocumentAsync(stream, "test.exe", "Author"));
        
        Assert.Contains("not supported", exception.Result.Message);
    }
}

public class LLMServiceTests
{
    private readonly Mock<IRAGService> _mockRagService;
    private readonly Mock<ILogger<LLMService>> _mockLogger;
    private readonly Mock<HttpClient> _mockHttpClient;
    private readonly LLMService _llmService;

    public LLMServiceTests()
    {
        _mockRagService = new Mock<IRAGService>();
        _mockLogger = new Mock<ILogger<LLMService>>();
        _mockHttpClient = new Mock<HttpClient>();
        _llmService = new LLMService(_mockRagService.Object, _mockLogger.Object, _mockHttpClient.Object);
    }

    [Fact]
    public async Task GenerateResponseAsync_WithValidContext_ReturnsGroundedResponse()
    {
        // Arrange
        var request = new LLMRequest
        {
            TargetConcepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
            DidacticObjective = "Explain async/await",
            Context = new List<DocumentChunk>
            {
                new DocumentChunk
                {
                    Id = Guid.NewGuid(),
                    Content = "Async/await enables non-blocking operations in C#...",
                    Document = new Document { Title = "C# Guide" }
                }
            },
            UserProfile = new UserProfile { UserId = "test" },
            ExpectedFormat = new ResponseFormat { Type = "explanation" }
        };

        // Act
        var result = await _llmService.GenerateResponseAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Content);
        // Note: In real implementation, this would test actual LLM integration
    }

    [Fact]
    public async Task GenerateResponseAsync_WithoutContext_ReturnsFallback()
    {
        // Arrange
        var request = new LLMRequest
        {
            TargetConcepts = new List<ConceptType> { ConceptType.ASYNC_FLOW },
            DidacticObjective = "Explain async/await",
            Context = new List<DocumentChunk>(), // Empty context
            UserProfile = new UserProfile { UserId = "test" },
            ExpectedFormat = new ResponseFormat { Type = "explanation" }
        };

        // Act
        var result = await _llmService.GenerateResponseAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("insuficiente", result.Content);
        Assert.False(result.IsGrounded);
    }

    [Fact]
    public void ValidateInput_MissingRequiredFields_ThrowsException()
    {
        // Arrange
        var invalidRequest = new LLMRequest
        {
            // Missing required fields
            TargetConcepts = new List<ConceptType>(),
            DidacticObjective = "",
            UserProfile = null!,
            ExpectedFormat = null!
        };

        // Act & Assert
        Assert.ThrowsAsync<ArgumentException>(
            () => _llmService.GenerateResponseAsync(invalidRequest));
    }
}