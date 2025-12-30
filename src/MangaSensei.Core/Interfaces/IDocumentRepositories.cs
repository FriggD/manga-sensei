using MangaSensei.Core.Domain;

namespace MangaSensei.Core.Interfaces;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id);
    Task<List<Document>> GetAllAsync();
    Task<List<Document>> GetByStatusAsync(DocumentStatus status);
    Task<Document> AddAsync(Document document);
    Task UpdateAsync(Document document);
    Task DeleteAsync(Guid id);
}

public interface IDocumentChunkRepository
{
    Task<DocumentChunk?> GetByIdAsync(Guid id);
    Task<List<DocumentChunk>> GetAllAsync();
    Task<List<DocumentChunk>> GetByDocumentIdAsync(Guid documentId);
    Task<List<DocumentChunk>> GetByConceptsAsync(List<ConceptType> concepts);
    Task<List<DocumentChunk>> GetByLanguageAsync(ProgrammingLanguage language);
    Task<DocumentChunk> AddAsync(DocumentChunk chunk);
    Task AddRangeAsync(List<DocumentChunk> chunks);
    Task UpdateAsync(DocumentChunk chunk);
    Task DeleteAsync(Guid id);
}