using Microsoft.EntityFrameworkCore;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using MangaSensei.Infrastructure.Data;

namespace MangaSensei.Infrastructure.Repositories;

public class KataRepository : IKataRepository
{
    private readonly MangaSenseiDbContext _context;

    public KataRepository(MangaSenseiDbContext context)
    {
        _context = context;
    }

    public async Task<Kata?> GetByIdAsync(Guid id)
    {
        return await _context.Katas
            .Include(k => k.Tests)
            .FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<List<Kata>> GetByUserIdAsync(string userId)
    {
        return await _context.Katas
            .Where(k => k.CreatedFor == userId)
            .OrderByDescending(k => k.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Kata>> GetByConceptAsync(ConceptType concept)
    {
        return await _context.Katas
            .Where(k => k.TargetConcept == concept)
            .ToListAsync();
    }

    public async Task<Kata> CreateAsync(Kata kata)
    {
        _context.Katas.Add(kata);
        await _context.SaveChangesAsync();
        return kata;
    }

    public async Task<Kata> UpdateAsync(Kata kata)
    {
        _context.Katas.Update(kata);
        await _context.SaveChangesAsync();
        return kata;
    }

    public async Task<KataSubmission> CreateSubmissionAsync(KataSubmission submission)
    {
        _context.KataSubmissions.Add(submission);
        await _context.SaveChangesAsync();
        return submission;
    }

    public async Task<List<KataSubmission>> GetSubmissionsByUserAsync(string userId)
    {
        return await _context.KataSubmissions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();
    }

    public async Task<List<KataSubmission>> GetSubmissionsByKataAsync(Guid kataId)
    {
        return await _context.KataSubmissions
            .Where(s => s.KataId == kataId)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();
    }
}