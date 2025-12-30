using FluentAssertions;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Services;

namespace MangaSensei.Tests;

public class CSharpPatternDetectorTests
{
    private readonly CSharpPatternDetector _detector = new();

    [Fact]
    public async Task DetectPatternsAsync_ShouldDetectMissingAsyncErrorHandling()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public async Task<string> GetDataAsync()
    {
        var result = await SomeAsyncOperation();
        return result;
    }
}";

        // Act
        var evidences = await _detector.DetectPatternsAsync(code, "test.cs");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "MISSING_ASYNC_ERROR_HANDLING");
        var evidence = evidences.First(e => e.Type == "MISSING_ASYNC_ERROR_HANDLING");
        evidence.Confidence.Should().Be(0.8);
        evidence.Language.Should().Be(ProgrammingLanguage.CSharp);
        evidence.Metadata["concept"].Should().Be("ErrorHandling");
    }

    [Fact]
    public async Task DetectPatternsAsync_ShouldDetectLongMethods()
    {
        // Arrange - Create a method with > 50 lines
        var lines = new List<string>
        {
            "public class TestClass",
            "{",
            "    public void LongMethod()",
            "    {"
        };
        
        // Add 50+ lines of code
        for (int i = 0; i < 52; i++)
        {
            lines.Add($"        Console.WriteLine(\"Line {i}\");");
        }
        
        lines.Add("    }");
        lines.Add("}");
        
        var code = string.Join("\n", lines);

        // Act
        var evidences = await _detector.DetectPatternsAsync(code, "test.cs");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "LONG_METHOD");
        var evidence = evidences.First(e => e.Type == "LONG_METHOD");
        evidence.Confidence.Should().Be(0.9);
        evidence.Metadata["concept"].Should().Be("MethodLength");
    }

    [Fact]
    public async Task DetectPatternsAsync_ShouldDetectAsyncResultUsage()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public string GetData()
    {
        var result = GetDataAsync().Result;
        return result;
    }
}";

        // Act
        var evidences = await _detector.DetectPatternsAsync(code, "test.cs");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "ASYNC_RESULT_USAGE");
        var evidence = evidences.First(e => e.Type == "ASYNC_RESULT_USAGE");
        evidence.Confidence.Should().Be(0.9);
        evidence.Metadata["concept"].Should().Be("AsyncFlow");
    }

    [Fact]
    public async Task DetectPatternsAsync_ShouldDetectDeepNesting()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public void DeepMethod()
    {
        if (condition1)
        {
            if (condition2)
            {
                if (condition3)
                {
                    if (condition4)
                    {
                        if (condition5)
                        {
                            DoSomething();
                        }
                    }
                }
            }
        }
    }
}";

        // Act
        var evidences = await _detector.DetectPatternsAsync(code, "test.cs");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "DEEP_NESTING");
        var evidence = evidences.First(e => e.Type == "DEEP_NESTING");
        evidence.Confidence.Should().Be(0.85);
        evidence.Metadata["concept"].Should().Be("NestingDepth");
    }

    [Fact]
    public async Task DetectPatternsAsync_ShouldHandleInvalidCode()
    {
        // Arrange
        var invalidCode = "this is not valid C# code {{{";

        // Act
        var evidences = await _detector.DetectPatternsAsync(invalidCode, "test.cs");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "ANALYSIS_ERROR");
        var evidence = evidences.First(e => e.Type == "ANALYSIS_ERROR");
        evidence.Confidence.Should().Be(0.0);
    }
}