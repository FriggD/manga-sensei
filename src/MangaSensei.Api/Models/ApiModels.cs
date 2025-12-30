using MangaSensei.Core.Domain;

namespace MangaSensei.Api.Models;

public class AnalyzeCodeRequest
{
    public string Code { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string? FileName { get; set; }
}

public class AnalyzeCodeResponse
{
    public Guid AnalysisId { get; set; }
    public string Language { get; set; } = string.Empty;
    public int LinesOfCode { get; set; }
    public DateTime AnalyzedAt { get; set; }
    public List<EvidenceDto> Evidences { get; set; } = new();
    public AnalysisMetricsDto Metrics { get; set; } = new();
}

public class EvidenceDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public EvidenceLocationDto Location { get; set; } = new();
    public string Concept { get; set; } = string.Empty;
}

public class EvidenceLocationDto
{
    public string? File { get; set; }
    public int StartLine { get; set; }
    public int EndLine { get; set; }
    public int? StartColumn { get; set; }
    public int? EndColumn { get; set; }
}

public class AnalysisMetricsDto
{
    public int TotalPatterns { get; set; }
    public double AverageConfidence { get; set; }
    public double ProcessingTimeMs { get; set; }
    public Dictionary<string, int> ConceptCounts { get; set; } = new();
}

public class UserProfileResponse
{
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ConceptMasteryDto> ConceptMasteries { get; set; } = new();
    public int TotalAnalyses { get; set; }
}

public class ConceptMasteryDto
{
    public string Concept { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public int EvidenceCount { get; set; }
    public DateTime FirstObservedAt { get; set; }
    public DateTime LastObservedAt { get; set; }
}