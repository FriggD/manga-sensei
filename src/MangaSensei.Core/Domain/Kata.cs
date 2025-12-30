namespace MangaSensei.Core.Domain;

public class Kata
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ConceptType TargetConcept { get; set; }
    public ProgrammingLanguage Language { get; set; }
    public KataDifficulty Difficulty { get; set; }
    public string StarterCode { get; set; } = string.Empty;
    public List<KataTest> Tests { get; set; } = new();
    public List<string> Hints { get; set; } = new();
    public int EstimatedTimeMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedFor { get; set; } = string.Empty; // UserId
    public Guid? SourceGapId { get; set; }
}

public class KataTest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TestCode { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public Dictionary<string, object> Input { get; set; } = new();
}

public class KataSubmission
{
    public Guid Id { get; set; }
    public Guid KataId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string SolutionCode { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public KataResult Result { get; set; } = new();
}

public class KataResult
{
    public bool Passed { get; set; }
    public List<TestResult> TestResults { get; set; } = new();
    public double Score { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public string Feedback { get; set; } = string.Empty;
}

public class TestResult
{
    public string TestName { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public string? Error { get; set; }
    public string? Output { get; set; }
}

public enum KataDifficulty
{
    Beginner,
    Intermediate,
    Advanced
}