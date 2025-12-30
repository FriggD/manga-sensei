using Microsoft.EntityFrameworkCore;
using MangaSensei.Core.Domain;
using MangaSensei.Infrastructure.Data;

namespace MangaSensei.Infrastructure.Repositories;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(string userId);
    Task<UserProfile> CreateAsync(UserProfile profile);
    Task<UserProfile> UpdateAsync(UserProfile profile);
    Task AddAnalysisAsync(string userId, CodeAnalysis analysis);
    Task UpdateConceptMasteryAsync(string userId, ConceptMastery mastery);
}

public class UserProfileRepository : IUserProfileRepository
{
    private readonly MangaSenseiDbContext _context;

    public UserProfileRepository(MangaSenseiDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfile?> GetByUserIdAsync(string userId)
    {
        return await _context.UserProfiles
            .Include(p => p.ConceptMasteries)
            .Include(p => p.AnalysisHistory)
                .ThenInclude(a => a.Evidences)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task<UserProfile> CreateAsync(UserProfile profile)
    {
        profile.CreatedAt = DateTime.UtcNow;
        profile.UpdatedAt = DateTime.UtcNow;
        
        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync();
        return profile;
    }

    public async Task<UserProfile> UpdateAsync(UserProfile profile)
    {
        profile.UpdatedAt = DateTime.UtcNow;
        
        _context.UserProfiles.Update(profile);
        await _context.SaveChangesAsync();
        return profile;
    }

    public async Task AddAnalysisAsync(string userId, CodeAnalysis analysis)
    {
        var profile = await GetByUserIdAsync(userId);
        if (profile == null)
        {
            profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.UserProfiles.Add(profile);
        }

        profile.AnalysisHistory.Add(analysis);
        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task UpdateConceptMasteryAsync(string userId, ConceptMastery mastery)
    {
        var profile = await GetByUserIdAsync(userId);
        if (profile == null) return;

        var existing = profile.ConceptMasteries
            .FirstOrDefault(m => m.Concept == mastery.Concept && m.Language == mastery.Language);

        if (existing != null)
        {
            existing.Status = mastery.Status;
            existing.Confidence = mastery.Confidence;
            existing.EvidenceCount = mastery.EvidenceCount;
            existing.LastObservedAt = mastery.LastObservedAt;
        }
        else
        {
            mastery.Id = Guid.NewGuid();
            profile.ConceptMasteries.Add(mastery);
        }

        profile.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}