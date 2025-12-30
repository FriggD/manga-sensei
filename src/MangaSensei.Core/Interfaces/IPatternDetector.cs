using MangaSensei.Core.Domain;

namespace MangaSensei.Core.Interfaces;

public interface IPatternDetector
{
    ProgrammingLanguage SupportedLanguage { get; }
    Task<List<Evidence>> DetectPatternsAsync(string code, string fileName = "");
}

public interface ICodeAnalysisService
{
    Task<CodeAnalysis> AnalyzeCodeAsync(string code, ProgrammingLanguage language, string userId, string fileName = "");
}