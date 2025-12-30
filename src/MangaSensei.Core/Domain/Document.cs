using System.ComponentModel.DataAnnotations;

namespace MangaSensei.Core.Domain;

public class Document
{
    public Guid Id { get; set; }
    
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required, MaxLength(100)]
    public string Author { get; set; } = string.Empty;
    
    [Required]
    public string OriginalFileName { get; set; } = string.Empty;
    
    public string? SourceUrl { get; set; }
    
    public DateTime UploadedAt { get; set; }
    
    public DateTime ProcessedAt { get; set; }
    
    public DocumentStatus Status { get; set; }
    
    public double QualityScore { get; set; }
    
    public string? RejectionReason { get; set; }
    
    public List<DocumentChunk> Chunks { get; set; } = new();
}

public enum DocumentStatus
{
    UPLOADED,
    PROCESSING,
    PROCESSED,
    REJECTED,
    INDEXED
}