using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using MangaSensei.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MangaSensei.Infrastructure.Repositories;

public class DocumentChunkRepository : IDocumentChunkRepository
{
    private readonly MangaSenseiDbContext _context;

    public DocumentChunkRepository(MangaSenseiDbContext context)
    {
        _context = context;
    }

    public async Task<DocumentChunk?> GetByIdAsync(Guid id)
    {
        return await _context.DocumentChunks
            .Include(c => c.Document)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<DocumentChunk>> GetAllAsync()
    {
        return await _context.DocumentChunks
            .Include(c => c.Document)
            .ToListAsync();
    }

    public async Task<List<DocumentChunk>> GetByDocumentIdAsync(Guid documentId)
    {
        return await _context.DocumentChunks
            .Where(c => c.DocumentId == documentId)
            .Include(c => c.Document)
            .OrderBy(c => c.ChunkIndex)
            .ToListAsync();
    }

    public async Task<List<DocumentChunk>> GetByConceptsAsync(List<ConceptType> concepts)
    {
        return await _context.DocumentChunks
            .Where(c => c.Concepts.Any(concept => concepts.Contains(concept)))
            .Include(c => c.Document)
            .ToListAsync();
    }

    public async Task<List<DocumentChunk>> GetByLanguageAsync(ProgrammingLanguage language)
    {
        return await _context.DocumentChunks
            .Where(c => c.LanguageContext == language || c.LanguageContext == ProgrammingLanguage.LanguageAgnostic)
            .Include(c => c.Document)
            .ToListAsync();
    }

    public async Task<DocumentChunk> AddAsync(DocumentChunk chunk)
    {
        _context.DocumentChunks.Add(chunk);
        await _context.SaveChangesAsync();
        return chunk;
    }

    public async Task AddRangeAsync(List<DocumentChunk> chunks)
    {
        _context.DocumentChunks.AddRange(chunks);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DocumentChunk chunk)
    {
        _context.DocumentChunks.Update(chunk);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var chunk = await _context.DocumentChunks.FindAsync(id);
        if (chunk != null)
        {
            _context.DocumentChunks.Remove(chunk);
            await _context.SaveChangesAsync();
        }
    }
}