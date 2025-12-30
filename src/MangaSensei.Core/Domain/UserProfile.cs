namespace MangaSensei.Core.Domain;

public class UserProfile
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ProgrammingLanguage PrimaryLanguage { get; set; } = ProgrammingLanguage.CSharp;
    public List<ConceptMastery> ConceptMasteries { get; set; } = new();
    public List<CodeAnalysis> AnalysisHistory { get; set; } = new();
}

public class ConceptMastery
{
    public Guid Id { get; set; }
    public ConceptType Concept { get; set; }
    public ProgrammingLanguage Language { get; set; }
    public MasteryLevel Status { get; set; }
    public double Confidence { get; set; }
    public int EvidenceCount { get; set; }
    public DateTime FirstObservedAt { get; set; }
    public DateTime LastObservedAt { get; set; }
}

public enum MasteryLevel
{
    Unknown,
    Learning,
    Practicing,
    Stable
}