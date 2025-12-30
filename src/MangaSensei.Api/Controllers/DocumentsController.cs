using Microsoft.AspNetCore.Mvc;
using MangaSensei.Core.Interfaces;
using MangaSensei.Core.Domain;

namespace MangaSensei.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentIngestionService _ingestionService;
    private readonly IDocumentRepository _documentRepository;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(
        IDocumentIngestionService ingestionService,
        IDocumentRepository documentRepository,
        ILogger<DocumentsController> logger)
    {
        _ingestionService = ingestionService;
        _documentRepository = documentRepository;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<DocumentUploadResponse>> UploadDocument(
        IFormFile file,
        [FromForm] string author,
        [FromForm] string? sourceUrl = null)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            using var stream = file.OpenReadStream();
            var document = await _ingestionService.IngestDocumentAsync(stream, file.FileName, author, sourceUrl);
            
            await _documentRepository.AddAsync(document);

            return Ok(new DocumentUploadResponse
            {
                DocumentId = document.Id,
                Status = document.Status.ToString(),
                QualityScore = document.QualityScore,
                ChunkCount = document.Chunks.Count,
                RejectionReason = document.RejectionReason
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading document: {FileName}", file?.FileName);
            return StatusCode(500, "Error processing document");
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<DocumentSummary>>> GetDocuments()
    {
        try
        {
            var documents = await _documentRepository.GetAllAsync();
            
            var summaries = documents.Select(d => new DocumentSummary
            {
                Id = d.Id,
                Title = d.Title,
                Author = d.Author,
                Status = d.Status.ToString(),
                QualityScore = d.QualityScore,
                ChunkCount = d.Chunks.Count,
                UploadedAt = d.UploadedAt,
                ProcessedAt = d.ProcessedAt
            }).ToList();

            return Ok(summaries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving documents");
            return StatusCode(500, "Error retrieving documents");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DocumentDetails>> GetDocument(Guid id)
    {
        try
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
                return NotFound();

            return Ok(new DocumentDetails
            {
                Id = document.Id,
                Title = document.Title,
                Author = document.Author,
                OriginalFileName = document.OriginalFileName,
                SourceUrl = document.SourceUrl,
                Status = document.Status.ToString(),
                QualityScore = document.QualityScore,
                RejectionReason = document.RejectionReason,
                UploadedAt = document.UploadedAt,
                ProcessedAt = document.ProcessedAt,
                Chunks = document.Chunks.Select(c => new ChunkSummary
                {
                    Id = c.Id,
                    Section = c.Section,
                    Concepts = c.Concepts.Select(concept => concept.ToString()).ToList(),
                    LanguageContext = c.LanguageContext.ToString(),
                    DifficultyLevel = c.DifficultyLevel.ToString(),
                    TokenCount = c.TokenCount
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving document: {DocumentId}", id);
            return StatusCode(500, "Error retrieving document");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteDocument(Guid id)
    {
        try
        {
            await _documentRepository.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document: {DocumentId}", id);
            return StatusCode(500, "Error deleting document");
        }
    }
}

public class DocumentUploadResponse
{
    public Guid DocumentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public double QualityScore { get; set; }
    public int ChunkCount { get; set; }
    public string? RejectionReason { get; set; }
}

public class DocumentSummary
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double QualityScore { get; set; }
    public int ChunkCount { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public class DocumentDetails
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public double QualityScore { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime ProcessedAt { get; set; }
    public List<ChunkSummary> Chunks { get; set; } = new();
}

public class ChunkSummary
{
    public Guid Id { get; set; }
    public string Section { get; set; } = string.Empty;
    public List<string> Concepts { get; set; } = new();
    public string LanguageContext { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int TokenCount { get; set; }
}