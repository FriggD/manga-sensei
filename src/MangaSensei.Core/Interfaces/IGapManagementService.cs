using MangaSensei.Core.Domain;

namespace MangaSensei.Core.Interfaces;

public interface IGapManagementService
{
    Task<List<Gap>> DetectGapsFromEvidencesAsync(string userId, List<Evidence> evidences);
    Task<Gap?> UpdateGapStatusAsync(Guid gapId, GapStatus newStatus);
    Task<List<Gap>> GetActiveGapsAsync(string userId);
    Task<List<Gap>> GetResolvedGapsAsync(string userId, int days = 90);
    Task ProcessGapLifecycleAsync(string userId);
}

public interface IKataGenerationService
{
    Task<Kata?> GenerateKataForGapAsync(Gap gap);
    Task<List<Kata>> GetKatasForUserAsync(string userId);
    Task<KataResult> ValidateKataSolutionAsync(Guid kataId, string solutionCode);
}