using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using MangaSensei.Core.Services;

namespace MangaSensei.Tests;

public class GapManagementServiceTests
{
    private readonly Mock<IGapRepository> _mockGapRepository;
    private readonly Mock<ILogger<GapManagementService>> _mockLogger;
    private readonly GapManagementService _service;

    public GapManagementServiceTests()
    {
        _mockGapRepository = new Mock<IGapRepository>();
        _mockLogger = new Mock<ILogger<GapManagementService>>();
        _service = new GapManagementService(_mockGapRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task DetectGapsFromEvidencesAsync_ShouldCreateNewGap_WhenEvidencesAreSufficient()
    {
        // Arrange
        var userId = "test-user";
        var evidences = new List<Evidence>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Language = ProgrammingLanguage.CSharp,
                Confidence = 0.8,
                Metadata = new Dictionary<string, object> { ["concept"] = "ErrorHandling" }
            },
            new()
            {
                Id = Guid.NewGuid(),
                Language = ProgrammingLanguage.CSharp,
                Confidence = 0.7,
                Metadata = new Dictionary<string, object> { ["concept"] = "ErrorHandling" }
            }
        };

        _mockGapRepository
            .Setup(r => r.GetByConceptAndLanguageAsync(userId, ConceptType.ErrorHandling, ProgrammingLanguage.CSharp))
            .ReturnsAsync((Gap?)null);

        _mockGapRepository
            .Setup(r => r.CreateAsync(It.IsAny<Gap>()))
            .ReturnsAsync((Gap gap) => gap);

        // Act
        var result = await _service.DetectGapsFromEvidencesAsync(userId, evidences);

        // Assert
        result.Should().HaveCount(1);
        var gap = result.First();
        gap.Concept.Should().Be(ConceptType.ErrorHandling);
        gap.Language.Should().Be(ProgrammingLanguage.CSharp);
        gap.Status.Should().Be(GapStatus.Detected);
        gap.Recurrence.Should().Be(2);
        gap.Confidence.Should().BeGreaterThan(0.6);

        _mockGapRepository.Verify(r => r.CreateAsync(It.IsAny<Gap>()), Times.Once);
    }

    [Fact]
    public async Task DetectGapsFromEvidencesAsync_ShouldUpdateExistingGap_WhenGapAlreadyExists()
    {
        // Arrange
        var userId = "test-user";
        var existingGap = new Gap
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Concept = ConceptType.ErrorHandling,
            Language = ProgrammingLanguage.CSharp,
            Status = GapStatus.Detected,
            Recurrence = 1,
            Confidence = 0.6,
            EvidenceIds = new List<Guid>()
        };

        var evidences = new List<Evidence>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Language = ProgrammingLanguage.CSharp,
                Confidence = 0.8,
                Metadata = new Dictionary<string, object> { ["concept"] = "ErrorHandling" }
            }
        };

        _mockGapRepository
            .Setup(r => r.GetByConceptAndLanguageAsync(userId, ConceptType.ErrorHandling, ProgrammingLanguage.CSharp))
            .ReturnsAsync(existingGap);

        _mockGapRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Gap>()))
            .ReturnsAsync((Gap gap) => gap);

        // Act
        var result = await _service.DetectGapsFromEvidencesAsync(userId, evidences);

        // Assert
        result.Should().HaveCount(1);
        var gap = result.First();
        gap.Recurrence.Should().Be(2); // Original 1 + new 1
        gap.EvidenceIds.Should().HaveCount(1);

        _mockGapRepository.Verify(r => r.UpdateAsync(It.IsAny<Gap>()), Times.Once);
        _mockGapRepository.Verify(r => r.CreateAsync(It.IsAny<Gap>()), Times.Never);
    }

    [Fact]
    public async Task DetectGapsFromEvidencesAsync_ShouldNotCreateGap_WhenInsufficientEvidence()
    {
        // Arrange
        var userId = "test-user";
        var evidences = new List<Evidence>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Language = ProgrammingLanguage.CSharp,
                Confidence = 0.5, // Low confidence
                Metadata = new Dictionary<string, object> { ["concept"] = "ErrorHandling" }
            }
        };

        _mockGapRepository
            .Setup(r => r.GetByConceptAndLanguageAsync(userId, ConceptType.ErrorHandling, ProgrammingLanguage.CSharp))
            .ReturnsAsync((Gap?)null);

        // Act
        var result = await _service.DetectGapsFromEvidencesAsync(userId, evidences);

        // Assert
        result.Should().BeEmpty();
        _mockGapRepository.Verify(r => r.CreateAsync(It.IsAny<Gap>()), Times.Never);
    }

    [Fact]
    public async Task UpdateGapStatusAsync_ShouldUpdateStatus_WhenGapExists()
    {
        // Arrange
        var gapId = Guid.NewGuid();
        var gap = new Gap
        {
            Id = gapId,
            Status = GapStatus.Active
        };

        _mockGapRepository
            .Setup(r => r.GetByIdAsync(gapId))
            .ReturnsAsync(gap);

        _mockGapRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Gap>()))
            .ReturnsAsync((Gap g) => g);

        // Act
        var result = await _service.UpdateGapStatusAsync(gapId, GapStatus.Resolved);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(GapStatus.Resolved);
        result.ResolvedAt.Should().NotBeNull();

        _mockGapRepository.Verify(r => r.UpdateAsync(It.IsAny<Gap>()), Times.Once);
    }
}