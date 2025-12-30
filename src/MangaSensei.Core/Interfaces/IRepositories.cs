using MangaSensei.Core.Domain;

namespace MangaSensei.Core.Interfaces;

public interface IGapRepository
{
    Task<Gap?> GetByIdAsync(Guid id);
    Task<Gap?> GetByConceptAndLanguageAsync(string userId, ConceptType concept, ProgrammingLanguage language);
    Task<List<Gap>> GetByUserIdAsync(string userId);
    Task<List<Gap>> GetByUserAndStatusAsync(string userId, GapStatus[] statuses);
    Task<List<Gap>> GetResolvedSinceAsync(string userId, DateTime since);
    Task<Gap> CreateAsync(Gap gap);
    Task<Gap> UpdateAsync(Gap gap);
    Task DeleteAsync(Guid id);
}

public interface IKataRepository
{
    Task<Kata?> GetByIdAsync(Guid id);
    Task<List<Kata>> GetByUserIdAsync(string userId);
    Task<List<Kata>> GetByConceptAsync(ConceptType concept);
    Task<Kata> CreateAsync(Kata kata);
    Task<Kata> UpdateAsync(Kata kata);
    Task<KataSubmission> CreateSubmissionAsync(KataSubmission submission);
    Task<List<KataSubmission>> GetSubmissionsByUserAsync(string userId);
    Task<List<KataSubmission>> GetSubmissionsByKataAsync(Guid kataId);
}