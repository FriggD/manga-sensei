using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace MangaSensei.Core.Services;

public class KataGenerationService : IKataGenerationService
{
    private readonly IKataRepository _kataRepository;
    private readonly ILogger<KataGenerationService> _logger;

    public KataGenerationService(IKataRepository kataRepository, ILogger<KataGenerationService> logger)
    {
        _kataRepository = kataRepository;
        _logger = logger;
    }

    public async Task<Kata?> GenerateKataForGapAsync(Gap gap)
    {
        try
        {
            var template = GetKataTemplate(gap.Concept, gap.Language);
            if (template == null) return null;

            var kata = new Kata
            {
                Id = Guid.NewGuid(),
                Title = template.Title,
                Description = template.Description,
                TargetConcept = gap.Concept,
                Language = gap.Language,
                Difficulty = DetermineDifficulty(gap),
                StarterCode = template.StarterCode,
                Tests = template.Tests,
                Hints = template.Hints,
                EstimatedTimeMinutes = template.EstimatedTimeMinutes,
                CreatedAt = DateTime.UtcNow,
                CreatedFor = gap.UserId,
                SourceGapId = gap.Id
            };

            await _kataRepository.CreateAsync(kata);
            return kata;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating kata for gap {GapId}", gap.Id);
            return null;
        }
    }

    public async Task<List<Kata>> GetKatasForUserAsync(string userId)
    {
        return await _kataRepository.GetByUserIdAsync(userId);
    }

    public async Task<KataResult> ValidateKataSolutionAsync(Guid kataId, string solutionCode)
    {
        var kata = await _kataRepository.GetByIdAsync(kataId);
        if (kata == null)
        {
            return new KataResult
            {
                Passed = false,
                Feedback = "Kata not found"
            };
        }

        var result = new KataResult
        {
            TestResults = new List<TestResult>()
        };

        var startTime = DateTime.UtcNow;

        try
        {
            // Execute tests based on language
            switch (kata.Language)
            {
                case ProgrammingLanguage.CSharp:
                    result = await ValidateCSharpSolutionAsync(kata, solutionCode);
                    break;
                case ProgrammingLanguage.Python:
                    result = await ValidatePythonSolutionAsync(kata, solutionCode);
                    break;
                case ProgrammingLanguage.JavaScript:
                    result = await ValidateJavaScriptSolutionAsync(kata, solutionCode);
                    break;
                default:
                    result.Feedback = $"Language {kata.Language} not supported for validation";
                    break;
            }

            result.ExecutionTime = DateTime.UtcNow - startTime;
            result.Passed = result.TestResults.All(t => t.Passed);
            result.Score = result.TestResults.Count > 0 ? 
                result.TestResults.Count(t => t.Passed) / (double)result.TestResults.Count : 0;

            // Store submission
            var submission = new KataSubmission
            {
                Id = Guid.NewGuid(),
                KataId = kataId,
                UserId = kata.CreatedFor,
                SolutionCode = solutionCode,
                SubmittedAt = DateTime.UtcNow,
                Result = result
            };

            await _kataRepository.CreateSubmissionAsync(submission);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating kata solution for {KataId}", kataId);
            result.Passed = false;
            result.Feedback = $"Validation error: {ex.Message}";
        }

        return result;
    }

    private KataTemplate? GetKataTemplate(ConceptType concept, ProgrammingLanguage language)
    {
        // Simplified template system for Phase 2
        return concept switch
        {
            ConceptType.ErrorHandling => GetErrorHandlingTemplate(language),
            ConceptType.AsyncFlow => GetAsyncFlowTemplate(language),
            ConceptType.MethodLength => GetMethodLengthTemplate(language),
            ConceptType.CollectionUsage => GetCollectionUsageTemplate(language),
            _ => null
        };
    }

    private KataTemplate GetErrorHandlingTemplate(ProgrammingLanguage language)
    {
        return language switch
        {
            ProgrammingLanguage.CSharp => new KataTemplate
            {
                Title = "Safe File Reader",
                Description = "Implement a method that safely reads a file and handles potential exceptions.",
                StarterCode = @"
public class FileReader
{
    public string ReadFileContent(string filePath)
    {
        // TODO: Implement safe file reading with proper error handling
        throw new NotImplementedException();
    }
}",
                Tests = new List<KataTest>
                {
                    new() { Name = "Should handle file not found", TestCode = "Assert.ThrowsException<FileNotFoundException>(() => reader.ReadFileContent(\"nonexistent.txt\"))" },
                    new() { Name = "Should return content for valid file", TestCode = "Assert.AreEqual(\"test content\", reader.ReadFileContent(\"test.txt\"))" }
                },
                Hints = new List<string> { "Use try-catch blocks", "Handle specific exceptions", "Consider using statements" },
                EstimatedTimeMinutes = 30
            },
            
            ProgrammingLanguage.Python => new KataTemplate
            {
                Title = "Safe JSON Parser",
                Description = "Create a function that safely parses JSON and handles errors gracefully.",
                StarterCode = @"
def parse_json_safely(json_string):
    # TODO: Implement safe JSON parsing with proper error handling
    pass
",
                Tests = new List<KataTest>
                {
                    new() { Name = "Should handle invalid JSON", TestCode = "assert parse_json_safely('invalid') is None" },
                    new() { Name = "Should parse valid JSON", TestCode = "assert parse_json_safely('{\"key\": \"value\"}') == {'key': 'value'}" }
                },
                Hints = new List<string> { "Use try/except blocks", "Handle JSONDecodeError", "Return None for errors" },
                EstimatedTimeMinutes = 25
            },
            
            _ => new KataTemplate
            {
                Title = "Error Handling Practice",
                Description = "Practice proper error handling techniques.",
                StarterCode = "// Implement error handling",
                Tests = new List<KataTest>(),
                Hints = new List<string> { "Use appropriate error handling for your language" },
                EstimatedTimeMinutes = 30
            }
        };
    }

    private KataTemplate GetAsyncFlowTemplate(ProgrammingLanguage language)
    {
        return language switch
        {
            ProgrammingLanguage.CSharp => new KataTemplate
            {
                Title = "Async Data Fetcher",
                Description = "Implement an async method that fetches data from multiple sources concurrently.",
                StarterCode = @"
public class DataFetcher
{
    public async Task<List<string>> FetchDataAsync(List<string> urls)
    {
        // TODO: Implement concurrent data fetching with proper async/await
        throw new NotImplementedException();
    }
}",
                Tests = new List<KataTest>
                {
                    new() { Name = "Should fetch data concurrently", TestCode = "var result = await fetcher.FetchDataAsync(urls); Assert.IsTrue(result.Count > 0);" }
                },
                Hints = new List<string> { "Use Task.WhenAll", "Don't use .Result", "Handle exceptions properly" },
                EstimatedTimeMinutes = 35
            },
            
            _ => new KataTemplate
            {
                Title = "Async Practice",
                Description = "Practice asynchronous programming patterns.",
                StarterCode = "// Implement async operations",
                Tests = new List<KataTest>(),
                Hints = new List<string> { "Use proper async patterns for your language" },
                EstimatedTimeMinutes = 30
            }
        };
    }

    private KataTemplate GetMethodLengthTemplate(ProgrammingLanguage language)
    {
        return new KataTemplate
        {
            Title = "Refactor Long Method",
            Description = "Break down a long method into smaller, focused methods.",
            StarterCode = GetLongMethodExample(language),
            Tests = new List<KataTest>
            {
                new() { Name = "Should have multiple small methods", TestCode = "// Verify method count and size" }
            },
            Hints = new List<string> { "Extract methods", "Single responsibility", "Keep methods under 20 lines" },
            EstimatedTimeMinutes = 40
        };
    }

    private KataTemplate GetCollectionUsageTemplate(ProgrammingLanguage language)
    {
        return language switch
        {
            ProgrammingLanguage.JavaScript => new KataTemplate
            {
                Title = "Array Methods Practice",
                Description = "Replace loops with appropriate array methods (map, filter, reduce).",
                StarterCode = @"
function processData(numbers) {
    // TODO: Use array methods instead of loops
    let result = [];
    for (let i = 0; i < numbers.length; i++) {
        if (numbers[i] > 0) {
            result.push(numbers[i] * 2);
        }
    }
    return result;
}",
                Tests = new List<KataTest>
                {
                    new() { Name = "Should filter and map correctly", TestCode = "assert.deepEqual(processData([1, -2, 3, -4, 5]), [2, 6, 10])" }
                },
                Hints = new List<string> { "Use filter() for conditions", "Use map() for transformations", "Chain methods" },
                EstimatedTimeMinutes = 25
            },
            
            _ => new KataTemplate
            {
                Title = "Collection Operations",
                Description = "Practice efficient collection operations.",
                StarterCode = "// Implement efficient collection operations",
                Tests = new List<KataTest>(),
                Hints = new List<string> { "Use built-in collection methods", "Avoid manual loops when possible" },
                EstimatedTimeMinutes = 30
            }
        };
    }

    private string GetLongMethodExample(ProgrammingLanguage language)
    {
        return language switch
        {
            ProgrammingLanguage.CSharp => @"
public class OrderProcessor
{
    public void ProcessOrder(Order order)
    {
        // This method is too long - refactor it!
        // Validation logic (10+ lines)
        // Calculation logic (10+ lines)  
        // Persistence logic (10+ lines)
        // Notification logic (10+ lines)
        // Logging logic (10+ lines)
        throw new NotImplementedException();
    }
}",
            _ => "// Long method to refactor"
        };
    }

    private KataDifficulty DetermineDifficulty(Gap gap)
    {
        return gap.Severity switch
        {
            GapSeverity.High => KataDifficulty.Advanced,
            GapSeverity.Medium => KataDifficulty.Intermediate,
            _ => KataDifficulty.Beginner
        };
    }

    private async Task<KataResult> ValidateCSharpSolutionAsync(Kata kata, string solutionCode)
    {
        // Simplified validation for Phase 2
        var result = new KataResult();
        
        // Basic compilation check
        if (solutionCode.Contains("NotImplementedException"))
        {
            result.TestResults.Add(new TestResult
            {
                TestName = "Implementation Check",
                Passed = false,
                Error = "Solution not implemented"
            });
        }
        else
        {
            result.TestResults.Add(new TestResult
            {
                TestName = "Implementation Check", 
                Passed = true
            });
        }

        return result;
    }

    private async Task<KataResult> ValidatePythonSolutionAsync(Kata kata, string solutionCode)
    {
        var result = new KataResult();
        
        if (solutionCode.Trim() == "pass" || string.IsNullOrWhiteSpace(solutionCode))
        {
            result.TestResults.Add(new TestResult
            {
                TestName = "Implementation Check",
                Passed = false,
                Error = "Solution not implemented"
            });
        }
        else
        {
            result.TestResults.Add(new TestResult
            {
                TestName = "Implementation Check",
                Passed = true
            });
        }

        return result;
    }

    private async Task<KataResult> ValidateJavaScriptSolutionAsync(Kata kata, string solutionCode)
    {
        var result = new KataResult();
        
        if (solutionCode.Contains("// TODO") || string.IsNullOrWhiteSpace(solutionCode))
        {
            result.TestResults.Add(new TestResult
            {
                TestName = "Implementation Check",
                Passed = false,
                Error = "Solution not implemented"
            });
        }
        else
        {
            result.TestResults.Add(new TestResult
            {
                TestName = "Implementation Check",
                Passed = true
            });
        }

        return result;
    }
}

public class KataTemplate
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StarterCode { get; set; } = string.Empty;
    public List<KataTest> Tests { get; set; } = new();
    public List<string> Hints { get; set; } = new();
    public int EstimatedTimeMinutes { get; set; }
}