namespace MangaSensei.Core.Domain;

public class Gap
{
    public Guid Id { get; set; }
    public ConceptType Concept { get; set; }
    public ProgrammingLanguage Language { get; set; }
    public string UserId { get; set; } = string.Empty;
    public GapStatus Status { get; set; }
    public GapSeverity Severity { get; set; }
    public double Confidence { get; set; }
    public int Recurrence { get; set; }
    public DateTime FirstDetectedAt { get; set; }
    public DateTime LastDetectedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public List<Guid> EvidenceIds { get; set; } = new();
    public List<Guid> RelatedKataIds { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public enum GapStatus
{
    Detected,
    Confirmed,
    Active,
    Improving,
    Resolved,
    Reopened
}

public enum GapSeverity
{
    Low,
    Medium,
    High
}