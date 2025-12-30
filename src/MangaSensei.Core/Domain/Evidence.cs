namespace MangaSensei.Core.Domain;

public class Evidence
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public ProgrammingLanguage Language { get; set; }
    public string Description { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public DateTime Timestamp { get; set; }
    public EvidenceLocation Location { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class EvidenceLocation
{
    public string? File { get; set; }
    public int StartLine { get; set; }
    public int EndLine { get; set; }
    public int? StartColumn { get; set; }
    public int? EndColumn { get; set; }
}