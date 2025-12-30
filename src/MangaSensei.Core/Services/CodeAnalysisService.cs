using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;

namespace MangaSensei.Core.Services;

public class CodeAnalysisService : ICodeAnalysisService
{
    private readonly Dictionary<ProgrammingLanguage, IPatternDetector> _detectors;

    public CodeAnalysisService(IEnumerable<IPatternDetector> detectors)
    {
        _detectors = detectors.ToDictionary(d => d.SupportedLanguage, d => d);
    }

    public async Task<CodeAnalysis> AnalyzeCodeAsync(string code, ProgrammingLanguage language, string userId, string fileName = "")
    {
        var startTime = DateTime.UtcNow;
        var analysis = new CodeAnalysis
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Language = language,
            FileName = fileName,
            LinesOfCode = code.Split('\n').Length,
            AnalyzedAt = startTime
        };

        try
        {
            if (_detectors.TryGetValue(language, out var detector))
            {
                analysis.Evidences = await detector.DetectPatternsAsync(code, fileName);
            }
            else
            {
                throw new NotSupportedException($"Language {language} is not supported");
            }

            // Calculate metrics
            analysis.Metrics = CalculateMetrics(analysis.Evidences, DateTime.UtcNow - startTime);
        }
        catch (Exception ex)
        {
            // Add error evidence
            analysis.Evidences.Add(new Evidence
            {
                Id = Guid.NewGuid(),
                Type = "ANALYSIS_FAILURE",
                Language = language,
                Description = $"Analysis failed: {ex.Message}",
                Confidence = 0.0,
                Timestamp = DateTime.UtcNow,
                Location = new EvidenceLocation { File = fileName }
            });

            analysis.Metrics = new AnalysisMetrics
            {
                ProcessingTime = DateTime.UtcNow - startTime
            };
        }

        return analysis;
    }

    private AnalysisMetrics CalculateMetrics(List<Evidence> evidences, TimeSpan processingTime)
    {
        var validEvidences = evidences.Where(e => e.Confidence > 0).ToList();
        
        var conceptCounts = new Dictionary<ConceptType, int>();
        
        foreach (var evidence in validEvidences)
        {
            if (evidence.Metadata.TryGetValue("concept", out var conceptObj) &&
                Enum.TryParse<ConceptType>(conceptObj.ToString(), out var concept))
            {
                conceptCounts[concept] = conceptCounts.GetValueOrDefault(concept, 0) + 1;
            }
        }

        return new AnalysisMetrics
        {
            TotalPatterns = validEvidences.Count,
            AverageConfidence = validEvidences.Any() ? validEvidences.Average(e => e.Confidence) : 0,
            ProcessingTime = processingTime,
            ConceptCounts = conceptCounts
        };
    }
}