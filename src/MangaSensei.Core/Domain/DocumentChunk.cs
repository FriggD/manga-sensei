using System.ComponentModel.DataAnnotations;

namespace MangaSensei.Core.Domain;

public class DocumentChunk
{
    public Guid Id { get; set; }
    
    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [Required, MaxLength(150)]
    public string Section { get; set; } = string.Empty;
    
    public List<ConceptType> Concepts { get; set; } = new();
    
    [Required]
    public ProgrammingLanguage LanguageContext { get; set; }
    
    [Required]
    public DifficultyLevel DifficultyLevel { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public int TokenCount { get; set; }
    
    public int ChunkIndex { get; set; }
    
    public float[] Embedding { get; set; } = Array.Empty<float>();
    
    public double RelevanceScore { get; set; }
}

public enum DifficultyLevel
{
    BEGINNER,
    INTERMEDIATE,
    ADVANCED
}