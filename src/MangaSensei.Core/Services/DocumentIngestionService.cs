using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.RegularExpressions;

namespace MangaSensei.Core.Services;

public class DocumentIngestionService : IDocumentIngestionService
{
    private readonly IVectorIndexService _vectorService;
    private readonly ILogger<DocumentIngestionService> _logger;

    public DocumentIngestionService(IVectorIndexService vectorService, ILogger<DocumentIngestionService> logger)
    {
        _vectorService = vectorService;
        _logger = logger;
    }

    public async Task<Document> IngestDocumentAsync(Stream documentStream, string fileName, string author, string? sourceUrl = null)
    {
        // Step 1: Document Upload Validation
        ValidateUpload(documentStream, fileName);

        var document = new Document
        {
            Id = Guid.NewGuid(),
            Title = ExtractTitleFromFileName(fileName),
            Author = author,
            OriginalFileName = fileName,
            SourceUrl = sourceUrl,
            UploadedAt = DateTime.UtcNow,
            Status = DocumentStatus.UPLOADED
        };

        // Step 2: Text Extraction
        var rawText = await ExtractTextAsync(documentStream, fileName);
        
        // Step 3: Semantic Cleaning
        var cleanText = CleanSemanticContent(rawText);
        
        // Step 4: Chunking
        var chunks = CreateChunks(cleanText, document.Id);
        
        // Step 5: Metadata Enrichment
        await EnrichMetadataAsync(chunks, document);
        
        // Step 6: Quality Gates
        if (!await ValidateDocumentAsync(document))
        {
            document.Status = DocumentStatus.REJECTED;
            return document;
        }

        document.Chunks = chunks;
        document.Status = DocumentStatus.PROCESSED;
        document.ProcessedAt = DateTime.UtcNow;

        // Step 7: Vector Indexing
        await _vectorService.IndexChunksAsync(chunks);
        document.Status = DocumentStatus.INDEXED;

        return document;
    }

    public async Task<bool> ValidateDocumentAsync(Document document)
    {
        var qualityScore = CalculateQualityScore(document);
        document.QualityScore = qualityScore;

        if (qualityScore < 0.7)
        {
            document.RejectionReason = "Quality score below threshold";
            return false;
        }

        if (await ContainsObsoletePractices(document))
        {
            document.RejectionReason = "Contains obsolete practices without context";
            return false;
        }

        if (await HasStructuralIssues(document))
        {
            document.RejectionReason = "Lacks clear structure";
            return false;
        }

        return true;
    }

    public async Task<List<DocumentChunk>> ProcessDocumentAsync(Document document)
    {
        return document.Chunks;
    }

    private void ValidateUpload(Stream stream, string fileName)
    {
        if (stream.Length > 50 * 1024 * 1024) // 50MB
            throw new ArgumentException("File size exceeds 50MB limit");

        var allowedExtensions = new[] { ".pdf", ".html", ".md", ".txt" };
        var extension = Path.GetExtension(fileName).ToLower();
        
        if (!allowedExtensions.Contains(extension))
            throw new ArgumentException($"File type {extension} not supported");
    }

    private async Task<string> ExtractTextAsync(Stream stream, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLower();
        
        return extension switch
        {
            ".txt" => await ExtractFromTextAsync(stream),
            ".md" => await ExtractFromMarkdownAsync(stream),
            ".pdf" => await ExtractFromPdfAsync(stream),
            ".html" => await ExtractFromHtmlAsync(stream),
            _ => throw new NotSupportedException($"Extraction for {extension} not implemented")
        };
    }

    private async Task<string> ExtractFromTextAsync(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }

    private async Task<string> ExtractFromMarkdownAsync(Stream stream)
    {
        return await ExtractFromTextAsync(stream); // Simplified for now
    }

    private async Task<string> ExtractFromPdfAsync(Stream stream)
    {
        // TODO: Implement PDF extraction using PyMuPDF or similar
        throw new NotImplementedException("PDF extraction not yet implemented");
    }

    private async Task<string> ExtractFromHtmlAsync(Stream stream)
    {
        // TODO: Implement HTML extraction using HtmlAgilityPack
        throw new NotImplementedException("HTML extraction not yet implemented");
    }

    private string CleanSemanticContent(string rawText)
    {
        // Remove headers, footers, page numbers
        var cleaned = Regex.Replace(rawText, @"Page \d+", "", RegexOptions.IgnoreCase);
        cleaned = Regex.Replace(cleaned, @"^\s*Header.*$", "", RegexOptions.Multiline);
        cleaned = Regex.Replace(cleaned, @"^\s*Footer.*$", "", RegexOptions.Multiline);
        
        // Normalize whitespace
        cleaned = Regex.Replace(cleaned, @"\s+", " ");
        cleaned = Regex.Replace(cleaned, @"\n\s*\n", "\n\n");
        
        return cleaned.Trim();
    }

    private List<DocumentChunk> CreateChunks(string text, Guid documentId)
    {
        var chunks = new List<DocumentChunk>();
        var paragraphs = text.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
        
        var currentChunk = new StringBuilder();
        var chunkIndex = 0;
        
        foreach (var paragraph in paragraphs)
        {
            if (currentChunk.Length + paragraph.Length > 600) // Target 300-600 tokens
            {
                if (currentChunk.Length > 0)
                {
                    chunks.Add(CreateChunk(currentChunk.ToString(), documentId, chunkIndex++));
                    currentChunk.Clear();
                }
            }
            
            currentChunk.AppendLine(paragraph);
        }
        
        if (currentChunk.Length > 0)
        {
            chunks.Add(CreateChunk(currentChunk.ToString(), documentId, chunkIndex));
        }
        
        return chunks;
    }

    private DocumentChunk CreateChunk(string content, Guid documentId, int index)
    {
        return new DocumentChunk
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            Content = content,
            ChunkIndex = index,
            TokenCount = EstimateTokenCount(content),
            CreatedAt = DateTime.UtcNow
        };
    }

    private async Task EnrichMetadataAsync(List<DocumentChunk> chunks, Document document)
    {
        foreach (var chunk in chunks)
        {
            // Extract section from content
            chunk.Section = ExtractSection(chunk.Content);
            
            // Map concepts (simplified - should use ML model)
            chunk.Concepts = await MapConceptsAsync(chunk.Content);
            
            // Determine language context
            chunk.LanguageContext = DetermineLanguageContext(chunk.Content);
            
            // Assess difficulty level
            chunk.DifficultyLevel = AssessDifficultyLevel(chunk.Content);
            
            // Generate embedding
            chunk.Embedding = await _vectorService.GenerateEmbeddingAsync(chunk.Content);
        }
    }

    private string ExtractSection(string content)
    {
        // Look for headers or use first line
        var lines = content.Split('\n');
        var firstLine = lines[0].Trim();
        
        if (firstLine.StartsWith("#") || firstLine.Length < 100)
            return firstLine.Substring(0, Math.Min(firstLine.Length, 150));
        
        return "Content Section";
    }

    private async Task<List<ConceptType>> MapConceptsAsync(string content)
    {
        var concepts = new List<ConceptType>();
        
        // Simple keyword-based mapping (should be ML-based)
        if (content.Contains("async") || content.Contains("await"))
            concepts.Add(ConceptType.ASYNC_FLOW);
        
        if (content.Contains("exception") || content.Contains("try") || content.Contains("catch"))
            concepts.Add(ConceptType.ERROR_HANDLING);
        
        if (content.Contains("class") || content.Contains("interface"))
            concepts.Add(ConceptType.OBJECT_DESIGN);
        
        return concepts.Any() ? concepts : new List<ConceptType> { ConceptType.GENERAL_PROGRAMMING };
    }

    private ProgrammingLanguage DetermineLanguageContext(string content)
    {
        if (content.Contains("public class") || content.Contains("namespace"))
            return ProgrammingLanguage.CSharp;
        
        if (content.Contains("def ") || content.Contains("import "))
            return ProgrammingLanguage.Python;
        
        if (content.Contains("function") || content.Contains("const "))
            return ProgrammingLanguage.JavaScript;
        
        return ProgrammingLanguage.LanguageAgnostic;
    }

    private DifficultyLevel AssessDifficultyLevel(string content)
    {
        var complexityScore = 0;
        
        // Simple heuristics
        if (content.Contains("advanced") || content.Contains("complex"))
            complexityScore += 2;
        
        if (content.Contains("pattern") || content.Contains("architecture"))
            complexityScore += 1;
        
        if (content.Contains("basic") || content.Contains("introduction"))
            complexityScore -= 1;
        
        return complexityScore switch
        {
            >= 2 => DifficultyLevel.ADVANCED,
            >= 1 => DifficultyLevel.INTERMEDIATE,
            _ => DifficultyLevel.BEGINNER
        };
    }

    private double CalculateQualityScore(Document document)
    {
        var score = 0.8; // Base score
        
        // Author credibility (simplified)
        if (!string.IsNullOrEmpty(document.Author))
            score += 0.1;
        
        // Content structure
        if (document.Chunks.Count > 0)
            score += 0.1;
        
        return Math.Min(1.0, score);
    }

    private async Task<bool> ContainsObsoletePractices(Document document)
    {
        // Simplified check - should be more sophisticated
        return document.Chunks.Any(c => 
            c.Content.Contains(".NET Framework 2.0") ||
            c.Content.Contains("Python 2") ||
            c.Content.Contains("Internet Explorer"));
    }

    private async Task<bool> HasStructuralIssues(Document document)
    {
        // Check for minimum structure requirements
        return document.Chunks.Count < 2 || 
               document.Chunks.All(c => c.Content.Length < 100);
    }

    private string ExtractTitleFromFileName(string fileName)
    {
        return Path.GetFileNameWithoutExtension(fileName)
            .Replace("_", " ")
            .Replace("-", " ");
    }

    private int EstimateTokenCount(string text)
    {
        // Rough estimation: 1 token ≈ 4 characters
        return text.Length / 4;
    }
}