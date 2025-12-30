using Microsoft.EntityFrameworkCore;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using MangaSensei.Infrastructure.Data;

namespace MangaSensei.Infrastructure.Repositories;

public class GapRepository : IGapRepository
{
    private readonly MangaSenseiDbContext _context;

    public GapRepository(MangaSenseiDbContext context)
    {
        _context = context;
    }

    public async Task<Gap?> GetByIdAsync(Guid id)
    {
        return await _context.Gaps.FindAsync(id);
    }

    public async Task<Gap?> GetByConceptAndLanguageAsync(string userId, ConceptType concept, ProgrammingLanguage language)
    {
        return await _context.Gaps
            .FirstOrDefaultAsync(g => g.UserId == userId && 
                                     g.Concept == concept && 
                                     g.Language == language &&
                                     g.Status != GapStatus.Resolved);
    }

    public async Task<List<Gap>> GetByUserIdAsync(string userId)
    {
        return await _context.Gaps
            .Where(g => g.UserId == userId)
            .OrderByDescending(g => g.LastDetectedAt)
            .ToListAsync();
    }

    public async Task<List<Gap>> GetByUserAndStatusAsync(string userId, GapStatus[] statuses)
    {
        return await _context.Gaps
            .Where(g => g.UserId == userId && statuses.Contains(g.Status))
            .OrderByDescending(g => g.LastDetectedAt)
            .ToListAsync();
    }

    public async Task<List<Gap>> GetResolvedSinceAsync(string userId, DateTime since)
    {
        return await _context.Gaps
            .Where(g => g.UserId == userId && 
                       g.Status == GapStatus.Resolved && 
                       g.ResolvedAt >= since)
            .OrderByDescending(g => g.ResolvedAt)
            .ToListAsync();
    }

    public async Task<Gap> CreateAsync(Gap gap)
    {
        _context.Gaps.Add(gap);
        await _context.SaveChangesAsync();
        return gap;
    }

    public async Task<Gap> UpdateAsync(Gap gap)
    {
        _context.Gaps.Update(gap);
        await _context.SaveChangesAsync();
        return gap;
    }

    public async Task DeleteAsync(Guid id)
    {
        var gap = await GetByIdAsync(id);
        if (gap != null)
        {
            _context.Gaps.Remove(gap);
            await _context.SaveChangesAsync();
        }
    }
}