using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace MangaSensei.Core.Services;

public class GapManagementService : IGapManagementService
{
    private readonly IGapRepository _gapRepository;
    private readonly ILogger<GapManagementService> _logger;

    public GapManagementService(IGapRepository gapRepository, ILogger<GapManagementService> logger)
    {
        _gapRepository = gapRepository;
        _logger = logger;
    }

    public async Task<List<Gap>> DetectGapsFromEvidencesAsync(string userId, List<Evidence> evidences)
    {
        var detectedGaps = new List<Gap>();
        
        // Group evidences by concept and language
        var conceptGroups = evidences
            .Where(e => e.Metadata.ContainsKey("concept"))
            .GroupBy(e => new { 
                Concept = Enum.Parse<ConceptType>(e.Metadata["concept"].ToString()!),
                Language = e.Language 
            });

        foreach (var group in conceptGroups)
        {
            var existingGap = await _gapRepository.GetByConceptAndLanguageAsync(
                userId, group.Key.Concept, group.Key.Language);

            if (existingGap != null)
            {
                // Update existing gap
                existingGap.Recurrence += group.Count();
                existingGap.LastDetectedAt = DateTime.UtcNow;
                existingGap.EvidenceIds.AddRange(group.Select(e => e.Id));
                
                // Recalculate confidence and status
                existingGap.Confidence = CalculateConfidence(existingGap);
                existingGap.Status = DetermineStatus(existingGap);
                existingGap.Severity = CalculateSeverity(group.ToList());

                await _gapRepository.UpdateAsync(existingGap);
                detectedGaps.Add(existingGap);
            }
            else if (ShouldCreateNewGap(group.ToList()))
            {
                // Create new gap
                var newGap = new Gap
                {
                    Id = Guid.NewGuid(),
                    Concept = group.Key.Concept,
                    Language = group.Key.Language,
                    UserId = userId,
                    Status = GapStatus.Detected,
                    Severity = CalculateSeverity(group.ToList()),
                    Confidence = CalculateInitialConfidence(group.ToList()),
                    Recurrence = group.Count(),
                    FirstDetectedAt = DateTime.UtcNow,
                    LastDetectedAt = DateTime.UtcNow,
                    EvidenceIds = group.Select(e => e.Id).ToList()
                };

                await _gapRepository.CreateAsync(newGap);
                detectedGaps.Add(newGap);
            }
        }

        return detectedGaps;
    }

    public async Task<Gap?> UpdateGapStatusAsync(Guid gapId, GapStatus newStatus)
    {
        var gap = await _gapRepository.GetByIdAsync(gapId);
        if (gap == null) return null;

        gap.Status = newStatus;
        if (newStatus == GapStatus.Resolved)
        {
            gap.ResolvedAt = DateTime.UtcNow;
        }

        await _gapRepository.UpdateAsync(gap);
        return gap;
    }

    public async Task<List<Gap>> GetActiveGapsAsync(string userId)
    {
        return await _gapRepository.GetByUserAndStatusAsync(userId, 
            new[] { GapStatus.Active, GapStatus.Confirmed, GapStatus.Improving });
    }

    public async Task<List<Gap>> GetResolvedGapsAsync(string userId, int days = 90)
    {
        var since = DateTime.UtcNow.AddDays(-days);
        return await _gapRepository.GetResolvedSinceAsync(userId, since);
    }

    public async Task ProcessGapLifecycleAsync(string userId)
    {
        var allGaps = await _gapRepository.GetByUserIdAsync(userId);
        
        foreach (var gap in allGaps)
        {
            var daysSinceLastDetection = (DateTime.UtcNow - gap.LastDetectedAt).Days;
            
            // Apply decay and status transitions based on GAP_LIFECYCLE.md rules
            switch (gap.Status)
            {
                case GapStatus.Detected:
                    if (daysSinceLastDetection > 30)
                    {
                        // Expire unconfirmed gaps
                        await _gapRepository.DeleteAsync(gap.Id);
                    }
                    else if (gap.Recurrence >= 2 && gap.Confidence >= 0.6)
                    {
                        gap.Status = GapStatus.Confirmed;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    break;

                case GapStatus.Confirmed:
                    if (gap.Confidence >= 0.7 && gap.Severity >= GapSeverity.Medium)
                    {
                        gap.Status = GapStatus.Active;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    else if (daysSinceLastDetection > 45)
                    {
                        gap.Status = GapStatus.Detected;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    break;

                case GapStatus.Active:
                    // Check for improvement trend
                    if (HasImprovementTrend(gap))
                    {
                        gap.Status = GapStatus.Improving;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    else if (gap.Confidence < 0.7 && daysSinceLastDetection > 30)
                    {
                        gap.Status = GapStatus.Confirmed;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    break;

                case GapStatus.Improving:
                    if (ShouldResolveGap(gap))
                    {
                        gap.Status = GapStatus.Resolved;
                        gap.ResolvedAt = DateTime.UtcNow;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    else if (HasRegression(gap))
                    {
                        gap.Status = GapStatus.Active;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    break;

                case GapStatus.Resolved:
                    // Monitor for reactivation
                    if (gap.ResolvedAt.HasValue && 
                        (DateTime.UtcNow - gap.ResolvedAt.Value).Days < 180 &&
                        daysSinceLastDetection < 7) // New evidence
                    {
                        gap.Status = GapStatus.Reopened;
                        await _gapRepository.UpdateAsync(gap);
                    }
                    break;
            }

            // Apply confidence decay
            if (daysSinceLastDetection > 0)
            {
                var decayRate = 0.05 / 30; // 5% per month
                gap.Confidence = Math.Max(0.3, gap.Confidence - (decayRate * daysSinceLastDetection));
                await _gapRepository.UpdateAsync(gap);
            }
        }
    }

    private bool ShouldCreateNewGap(List<Evidence> evidences)
    {
        // Rule from INFERENCE_RULES.md: minimum 2 evidences same context OR 3 different contexts
        if (evidences.Count < 2) return false;
        
        var avgConfidence = evidences.Average(e => e.Confidence);
        return avgConfidence >= 0.6;
    }

    private double CalculateInitialConfidence(List<Evidence> evidences)
    {
        var avgConfidence = evidences.Average(e => e.Confidence);
        var countFactor = Math.Min(evidences.Count / 5.0, 1.0);
        var dispersalFactor = evidences.Select(e => e.Location.File).Distinct().Count() > 1 ? 1.0 : 0.8;
        
        return Math.Min(0.95, (avgConfidence * 0.5) + (countFactor * 0.3) + (dispersalFactor * 0.2));
    }

    private double CalculateConfidence(Gap gap)
    {
        // Recalculate based on current evidence and recurrence
        var baseFactor = Math.Min(gap.Recurrence / 5.0, 1.0);
        var timeFactor = (DateTime.UtcNow - gap.FirstDetectedAt).Days > 7 ? 1.0 : 0.8;
        
        return Math.Min(0.95, baseFactor * 0.7 + timeFactor * 0.3);
    }

    private GapStatus DetermineStatus(Gap gap)
    {
        if (gap.Confidence >= 0.7 && gap.Severity >= GapSeverity.Medium)
            return GapStatus.Active;
        else if (gap.Confidence >= 0.6)
            return GapStatus.Confirmed;
        else
            return GapStatus.Detected;
    }

    private GapSeverity CalculateSeverity(List<Evidence> evidences)
    {
        var avgConfidence = evidences.Average(e => e.Confidence);
        var frequency = evidences.Count;
        
        // Simple heuristic for Phase 2
        if (avgConfidence > 0.8 && frequency >= 3)
            return GapSeverity.High;
        else if (avgConfidence > 0.6 && frequency >= 2)
            return GapSeverity.Medium;
        else
            return GapSeverity.Low;
    }

    private bool HasImprovementTrend(Gap gap)
    {
        // Simplified: check if no new evidence in last 14 days
        return (DateTime.UtcNow - gap.LastDetectedAt).Days > 14;
    }

    private bool ShouldResolveGap(Gap gap)
    {
        var daysSinceLastEvidence = (DateTime.UtcNow - gap.LastDetectedAt).Days;
        
        return gap.Severity switch
        {
            GapSeverity.High => daysSinceLastEvidence > 120,
            GapSeverity.Medium => daysSinceLastEvidence > 90,
            GapSeverity.Low => daysSinceLastEvidence > 60,
            _ => false
        };
    }

    private bool HasRegression(Gap gap)
    {
        // Simplified: new evidence within last 7 days
        return (DateTime.UtcNow - gap.LastDetectedAt).Days < 7;
    }
}