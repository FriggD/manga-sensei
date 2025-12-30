namespace MangaSensei.Core.Domain;

public class CodeAnalysis
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ProgrammingLanguage Language { get; set; }
    public string FileName { get; set; } = string.Empty;
    public int LinesOfCode { get; set; }
    public DateTime AnalyzedAt { get; set; }
    public List<Evidence> Evidences { get; set; } = new();
    public AnalysisMetrics Metrics { get; set; } = new();
}

public class AnalysisMetrics
{
    public int TotalPatterns { get; set; }
    public double AverageConfidence { get; set; }
    public TimeSpan ProcessingTime { get; set; }
    public Dictionary<ConceptType, int> ConceptCounts { get; set; } = new();
}