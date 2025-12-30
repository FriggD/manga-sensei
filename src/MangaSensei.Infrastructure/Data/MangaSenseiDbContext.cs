using Microsoft.EntityFrameworkCore;
using MangaSensei.Core.Domain;
using System.Text.Json;

namespace MangaSensei.Infrastructure.Data;

public class MangaSenseiDbContext : DbContext
{
    public MangaSenseiDbContext(DbContextOptions<MangaSenseiDbContext> options) : base(options) { }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<CodeAnalysis> CodeAnalyses { get; set; }
    public DbSet<Evidence> Evidences { get; set; }
    public DbSet<ConceptMastery> ConceptMasteries { get; set; }
    public DbSet<Gap> Gaps { get; set; }
    public DbSet<Kata> Katas { get; set; }
    public DbSet<KataTest> KataTests { get; set; }
    public DbSet<KataSubmission> KataSubmissions { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentChunk> DocumentChunks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // UserProfile configuration
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.UserId).IsUnique();
            
            entity.HasMany(e => e.ConceptMasteries)
                  .WithOne()
                  .HasForeignKey("UserProfileId")
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasMany(e => e.AnalysisHistory)
                  .WithOne()
                  .HasForeignKey("UserProfileId")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // CodeAnalysis configuration
        modelBuilder.Entity<CodeAnalysis>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.Language).HasConversion<string>();
            
            entity.HasMany(e => e.Evidences)
                  .WithOne()
                  .HasForeignKey("CodeAnalysisId")
                  .OnDelete(DeleteBehavior.Cascade);

            // Store metrics as JSON
            entity.OwnsOne(e => e.Metrics, metrics =>
            {
                metrics.Property(m => m.TotalPatterns);
                metrics.Property(m => m.AverageConfidence);
                metrics.Property(m => m.ProcessingTime);
                metrics.Property(m => m.ConceptCounts)
                       .HasConversion(
                           v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                           v => JsonSerializer.Deserialize<Dictionary<ConceptType, int>>(v, (JsonSerializerOptions?)null) ?? new()
                       );
            });
        });

        // Evidence configuration
        modelBuilder.Entity<Evidence>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Language).HasConversion<string>();
            entity.Property(e => e.Description).HasMaxLength(1000);
            
            entity.OwnsOne(e => e.Location, location =>
            {
                location.Property(l => l.File).HasMaxLength(500);
                location.Property(l => l.StartLine);
                location.Property(l => l.EndLine);
                location.Property(l => l.StartColumn);
                location.Property(l => l.EndColumn);
            });

            // Store metadata as JSON
            entity.Property(e => e.Metadata)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new()
                  );
        });

        // ConceptMastery configuration
        modelBuilder.Entity<ConceptMastery>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Concept).HasConversion<string>();
            entity.Property(e => e.Language).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();
        });

        // Gap configuration
        modelBuilder.Entity<Gap>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Concept).HasConversion<string>();
            entity.Property(e => e.Language).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.Severity).HasConversion<string>();
            
            entity.Property(e => e.EvidenceIds)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions?)null) ?? new()
                  );
                  
            entity.Property(e => e.RelatedKataIds)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions?)null) ?? new()
                  );
                  
            entity.Property(e => e.Metadata)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new()
                  );
        });

        // Kata configuration
        modelBuilder.Entity<Kata>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.TargetConcept).HasConversion<string>();
            entity.Property(e => e.Language).HasConversion<string>();
            entity.Property(e => e.Difficulty).HasConversion<string>();
            entity.Property(e => e.CreatedFor).IsRequired().HasMaxLength(100);
            
            entity.Property(e => e.Hints)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new()
                  );
                  
            entity.HasMany(e => e.Tests)
                  .WithOne()
                  .HasForeignKey("KataId")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // KataTest configuration
        modelBuilder.Entity<KataTest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.TestCode).HasMaxLength(2000);
            entity.Property(e => e.ExpectedOutput).HasMaxLength(1000);
            
            entity.Property(e => e.Input)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null) ?? new()
                  );
        });

        // KataSubmission configuration
        modelBuilder.Entity<KataSubmission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SolutionCode).HasMaxLength(10000);
            
            entity.OwnsOne(e => e.Result, result =>
            {
                result.Property(r => r.Passed);
                result.Property(r => r.Score);
                result.Property(r => r.ExecutionTime);
                result.Property(r => r.Feedback).HasMaxLength(2000);
                result.Property(r => r.TestResults)
                      .HasConversion(
                          v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                          v => JsonSerializer.Deserialize<List<TestResult>>(v, (JsonSerializerOptions?)null) ?? new()
                      );
            });
        });

        // Document configuration
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Title).IsRequired().HasMaxLength(200);
            entity.Property(d => d.Author).IsRequired().HasMaxLength(100);
            entity.Property(d => d.OriginalFileName).IsRequired();
            entity.Property(d => d.SourceUrl);
            entity.Property(d => d.UploadedAt).IsRequired();
            entity.Property(d => d.ProcessedAt);
            entity.Property(d => d.Status).IsRequired();
            entity.Property(d => d.QualityScore);
            entity.Property(d => d.RejectionReason);
            
            entity.HasMany(d => d.Chunks)
                .WithOne(c => c.Document)
                .HasForeignKey(c => c.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // DocumentChunk configuration
        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Content).IsRequired();
            entity.Property(c => c.Section).IsRequired().HasMaxLength(150);
            entity.Property(c => c.LanguageContext).IsRequired();
            entity.Property(c => c.DifficultyLevel).IsRequired();
            entity.Property(c => c.CreatedAt).IsRequired();
            entity.Property(c => c.TokenCount);
            entity.Property(c => c.ChunkIndex);
            entity.Property(c => c.RelevanceScore);
            
            entity.Property(c => c.Concepts)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<ConceptType>>(v, (JsonSerializerOptions?)null) ?? new List<ConceptType>()
                );
            
            entity.Property(c => c.Embedding)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<float[]>(v, (JsonSerializerOptions?)null) ?? Array.Empty<float>()
                );
            
            entity.HasOne(c => c.Document)
                .WithMany(d => d.Chunks)
                .HasForeignKey(c => c.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(c => c.DocumentId);
            entity.HasIndex(c => c.LanguageContext);
            entity.HasIndex(c => c.DifficultyLevel);
        });

        base.OnModelCreating(modelBuilder);
    }
}