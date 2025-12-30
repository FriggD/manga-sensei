using FluentAssertions;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Services;

namespace MangaSensei.Tests;

public class MultiLanguageDetectorTests
{
    [Fact]
    public async Task PythonDetector_ShouldDetectMissingErrorHandling()
    {
        // Arrange
        var detector = new PythonPatternDetector();
        var code = @"
def read_file(filename):
    file = open(filename, 'r')
    content = file.read()
    file.close()
    return content
";

        // Act
        var evidences = await detector.DetectPatternsAsync(code, "test.py");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "MISSING_ERROR_HANDLING");
        var evidence = evidences.First(e => e.Type == "MISSING_ERROR_HANDLING");
        evidence.Language.Should().Be(ProgrammingLanguage.Python);
        evidence.Confidence.Should().Be(0.75);
    }

    [Fact]
    public async Task PythonDetector_ShouldDetectLongFunction()
    {
        // Arrange
        var detector = new PythonPatternDetector();
        var lines = new List<string>
        {
            "def long_function():"
        };
        
        // Add 52 lines to make it long
        for (int i = 0; i < 52; i++)
        {
            lines.Add($"    print('Line {i}')");
        }
        
        var code = string.Join("\n", lines);

        // Act
        var evidences = await detector.DetectPatternsAsync(code, "test.py");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "LONG_FUNCTION");
        var evidence = evidences.First(e => e.Type == "LONG_FUNCTION");
        evidence.Confidence.Should().Be(0.9);
        evidence.Metadata["concept"].Should().Be("MethodLength");
    }

    [Fact]
    public async Task JavaScriptDetector_ShouldDetectMissingAwait()
    {
        // Arrange
        var detector = new JavaScriptPatternDetector();
        var code = @"
async function fetchData() {
    const response = fetch('/api/data');
    return response.json();
}
";

        // Act
        var evidences = await detector.DetectPatternsAsync(code, "test.js");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "MISSING_AWAIT");
        var evidence = evidences.First(e => e.Type == "MISSING_AWAIT");
        evidence.Language.Should().Be(ProgrammingLanguage.JavaScript);
        evidence.Confidence.Should().Be(0.8);
    }

    [Fact]
    public async Task JavaScriptDetector_ShouldDetectVarUsage()
    {
        // Arrange
        var detector = new JavaScriptPatternDetector();
        var code = @"
function processData() {
    var result = [];
    var count = 0;
    return result;
}
";

        // Act
        var evidences = await detector.DetectPatternsAsync(code, "test.js");

        // Assert
        evidences.Should().Contain(e => e.Type == "VAR_USAGE");
        var varEvidences = evidences.Where(e => e.Type == "VAR_USAGE").ToList();
        varEvidences.Should().HaveCount(2); // Two var declarations
        varEvidences.All(e => e.Confidence == 0.8).Should().BeTrue();
    }

    [Fact]
    public async Task JavaScriptDetector_ShouldDetectCallbackHell()
    {
        // Arrange
        var detector = new JavaScriptPatternDetector();
        var code = @"
function processData() {
    getData(function(data1) {
        processData1(data1, function(data2) {
            processData2(data2, function(data3) {
                processData3(data3, function(result) {
                    console.log(result);
                });
            });
        });
    });
}
";

        // Act
        var evidences = await detector.DetectPatternsAsync(code, "test.js");

        // Assert
        evidences.Should().Contain(e => e.Type == "CALLBACK_HELL");
        var evidence = evidences.First(e => e.Type == "CALLBACK_HELL");
        evidence.Confidence.Should().Be(0.7);
        evidence.Metadata["concept"].Should().Be("AsyncFlow");
    }

    [Fact]
    public async Task PythonDetector_ShouldDetectGenericException()
    {
        // Arrange
        var detector = new PythonPatternDetector();
        var code = @"
def process_data():
    try:
        risky_operation()
    except:
        print('Error occurred')
";

        // Act
        var evidences = await detector.DetectPatternsAsync(code, "test.py");

        // Assert
        evidences.Should().ContainSingle(e => e.Type == "GENERIC_EXCEPTION");
        var evidence = evidences.First(e => e.Type == "GENERIC_EXCEPTION");
        evidence.Confidence.Should().Be(0.7);
        evidence.Metadata["concept"].Should().Be("ErrorHandling");
    }

    [Fact]
    public async Task AllDetectors_ShouldHandleInvalidCode()
    {
        // Arrange
        var detectors = new List<IPatternDetector>
        {
            new CSharpPatternDetector(),
            new PythonPatternDetector(),
            new JavaScriptPatternDetector()
        };
        
        var invalidCode = "this is not valid code in any language {{{";

        // Act & Assert
        foreach (var detector in detectors)
        {
            var evidences = await detector.DetectPatternsAsync(invalidCode, "test");
            evidences.Should().ContainSingle(e => e.Type == "ANALYSIS_ERROR");
            var evidence = evidences.First(e => e.Type == "ANALYSIS_ERROR");
            evidence.Confidence.Should().Be(0.0);
        }
    }
}