using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using MangaSensei.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MangaSensei.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly MangaSenseiDbContext _context;

    public DocumentRepository(MangaSenseiDbContext context)
    {
        _context = context;
    }

    public async Task<Document?> GetByIdAsync(Guid id)
    {
        return await _context.Documents
            .Include(d => d.Chunks)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<List<Document>> GetAllAsync()
    {
        return await _context.Documents
            .Include(d => d.Chunks)
            .ToListAsync();
    }

    public async Task<List<Document>> GetByStatusAsync(DocumentStatus status)
    {
        return await _context.Documents
            .Where(d => d.Status == status)
            .Include(d => d.Chunks)
            .ToListAsync();
    }

    public async Task<Document> AddAsync(Document document)
    {
        _context.Documents.Add(document);
        await _context.SaveChangesAsync();
        return document;
    }

    public async Task UpdateAsync(Document document)
    {
        _context.Documents.Update(document);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var document = await _context.Documents.FindAsync(id);
        if (document != null)
        {
            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
        }
    }
}