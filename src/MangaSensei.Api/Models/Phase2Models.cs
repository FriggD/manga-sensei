namespace MangaSensei.Api.Models;

// Gap DTOs
public class GapDto
{
    public Guid Id { get; set; }
    public string Concept { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public int Recurrence { get; set; }
    public DateTime FirstDetectedAt { get; set; }
    public DateTime LastDetectedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public int EvidenceCount { get; set; }
    public int RelatedKataCount { get; set; }
}

public class UpdateGapStatusRequest
{
    public string Status { get; set; } = string.Empty;
}

// Kata DTOs
public class KataDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TargetConcept { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string StarterCode { get; set; } = string.Empty;
    public List<string> Hints { get; set; } = new();
    public int EstimatedTimeMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<KataTestDto> Tests { get; set; } = new();
}

public class KataTestDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TestCode { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
}

public class SubmitSolutionRequest
{
    public string SolutionCode { get; set; } = string.Empty;
}

public class KataResultDto
{
    public bool Passed { get; set; }
    public double Score { get; set; }
    public double ExecutionTimeMs { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public List<TestResultDto> TestResults { get; set; } = new();
}

public class TestResultDto
{
    public string TestName { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public string? Error { get; set; }
    public string? Output { get; set; }
}