namespace MangaSensei.Core.Interfaces;

public interface IContext7Service
{
    Task<string> AnalyzeCodeAsync(string code, string language);
    Task<string> GenerateExplanationAsync(string concept, string userLevel);
    Task<string> CreateKataAsync(string gap, string difficulty);
}