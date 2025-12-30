using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using System.Text.RegularExpressions;

namespace MangaSensei.Core.Services;

public class JavaScriptPatternDetector : IPatternDetector
{
    public ProgrammingLanguage SupportedLanguage => ProgrammingLanguage.JavaScript;

    public async Task<List<Evidence>> DetectPatternsAsync(string code, string fileName = "")
    {
        var evidences = new List<Evidence>();
        
        try
        {
            var lines = code.Split('\n');
            
            // 1. Missing await em Promises
            evidences.AddRange(DetectMissingAwait(lines, fileName));
            
            // 2. Funções longas
            evidences.AddRange(DetectLongFunctions(lines, fileName));
            
            // 3. Callback hell
            evidences.AddRange(DetectCallbackHell(lines, fileName));
            
            // 4. Uso de var em vez de let/const
            evidences.AddRange(DetectVarUsage(lines, fileName));
            
            // 5. Loops que poderiam ser métodos de array
            evidences.AddRange(DetectUnnecessaryLoops(lines, fileName));
        }
        catch (Exception ex)
        {
            evidences.Add(CreateErrorEvidence(ex.Message, fileName));
        }

        return evidences;
    }

    private List<Evidence> DetectMissingAwait(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        var asyncPatterns = new[] { ".then(", "fetch(", "axios.", "Promise." };
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            if (asyncPatterns.Any(pattern => line.Contains(pattern)) && 
                !line.Contains("await") && 
                IsInAsyncFunction(lines, i))
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "MISSING_AWAIT",
                    Language = ProgrammingLanguage.JavaScript,
                    Description = "Async operation without await in async function",
                    Confidence = 0.8,
                    Timestamp = DateTime.UtcNow,
                    Location = new EvidenceLocation
                    {
                        File = fileName,
                        StartLine = i + 1,
                        EndLine = i + 1
                    },
                    Metadata = new Dictionary<string, object>
                    {
                        ["concept"] = ConceptType.AsyncFlow.ToString()
                    }
                });
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectLongFunctions(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        var functionPattern = new Regex(@"^\s*(function\s+\w+|const\s+\w+\s*=\s*.*=>|async\s+function)");
        
        for (int i = 0; i < lines.Length; i++)
        {
            if (functionPattern.IsMatch(lines[i]))
            {
                var functionEnd = FindFunctionEnd(lines, i);
                var functionLength = functionEnd - i;
                
                if (functionLength > 50)
                {
                    evidences.Add(new Evidence
                    {
                        Id = Guid.NewGuid(),
                        Type = "LONG_FUNCTION",
                        Language = ProgrammingLanguage.JavaScript,
                        Description = $"Function has {functionLength} lines (>50)",
                        Confidence = 0.9,
                        Timestamp = DateTime.UtcNow,
                        Location = new EvidenceLocation
                        {
                            File = fileName,
                            StartLine = i + 1,
                            EndLine = functionEnd + 1
                        },
                        Metadata = new Dictionary<string, object>
                        {
                            ["concept"] = ConceptType.MethodLength.ToString(),
                            ["line_count"] = functionLength
                        }
                    });
                }
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectCallbackHell(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var indentLevel = GetIndentLevel(line);
            
            // Look for nested callbacks (simplified heuristic)
            if (line.Contains("function(") && indentLevel > 12) // 3+ levels of nesting
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "CALLBACK_HELL",
                    Language = ProgrammingLanguage.JavaScript,
                    Description = "Deep callback nesting detected - consider async/await",
                    Confidence = 0.7,
                    Timestamp = DateTime.UtcNow,
                    Location = new EvidenceLocation
                    {
                        File = fileName,
                        StartLine = i + 1,
                        EndLine = i + 1
                    },
                    Metadata = new Dictionary<string, object>
                    {
                        ["concept"] = ConceptType.AsyncFlow.ToString(),
                        ["nesting_level"] = indentLevel / 4
                    }
                });
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectVarUsage(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        var varPattern = new Regex(@"^\s*var\s+\w+");
        
        for (int i = 0; i < lines.Length; i++)
        {
            if (varPattern.IsMatch(lines[i]))
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "VAR_USAGE",
                    Language = ProgrammingLanguage.JavaScript,
                    Description = "Use 'let' or 'const' instead of 'var' for better scoping",
                    Confidence = 0.8,
                    Timestamp = DateTime.UtcNow,
                    Location = new EvidenceLocation
                    {
                        File = fileName,
                        StartLine = i + 1,
                        EndLine = i + 1
                    },
                    Metadata = new Dictionary<string, object>
                    {
                        ["concept"] = ConceptType.NullHandling.ToString() // Best practices
                    }
                });
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectUnnecessaryLoops(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            // Simple pattern: for loop that could be map/filter/reduce
            if (line.StartsWith("for (") && line.Contains("length"))
            {
                if (i + 1 < lines.Length)
                {
                    var nextLine = lines[i + 1].Trim();
                    if (nextLine.Contains(".push(") || nextLine.Contains("result"))
                    {
                        evidences.Add(new Evidence
                        {
                            Id = Guid.NewGuid(),
                            Type = "UNNECESSARY_LOOP",
                            Language = ProgrammingLanguage.JavaScript,
                            Description = "Loop could potentially be replaced with array methods (map/filter/reduce)",
                            Confidence = 0.6,
                            Timestamp = DateTime.UtcNow,
                            Location = new EvidenceLocation
                            {
                                File = fileName,
                                StartLine = i + 1,
                                EndLine = i + 2
                            },
                            Metadata = new Dictionary<string, object>
                            {
                                ["concept"] = ConceptType.CollectionUsage.ToString()
                            }
                        });
                    }
                }
            }
        }
        
        return evidences;
    }

    private bool IsInAsyncFunction(string[] lines, int currentIndex)
    {
        // Look backwards for async function declaration
        for (int i = Math.Max(0, currentIndex - 20); i < currentIndex; i++)
        {
            if (lines[i].Contains("async function") || lines[i].Contains("async "))
            {
                return true;
            }
        }
        return false;
    }

    private int FindFunctionEnd(string[] lines, int startIndex)
    {
        var braceCount = 0;
        var started = false;
        
        for (int i = startIndex; i < lines.Length; i++)
        {
            var line = lines[i];
            
            foreach (char c in line)
            {
                if (c == '{')
                {
                    braceCount++;
                    started = true;
                }
                else if (c == '}')
                {
                    braceCount--;
                    if (started && braceCount == 0)
                    {
                        return i;
                    }
                }
            }
        }
        
        return Math.Min(startIndex + 50, lines.Length - 1); // Fallback
    }

    private int GetIndentLevel(string line)
    {
        return line.Length - line.TrimStart().Length;
    }

    private Evidence CreateErrorEvidence(string error, string fileName)
    {
        return new Evidence
        {
            Id = Guid.NewGuid(),
            Type = "ANALYSIS_ERROR",
            Language = ProgrammingLanguage.JavaScript,
            Description = $"Analysis error: {error}",
            Confidence = 0.0,
            Timestamp = DateTime.UtcNow,
            Location = new EvidenceLocation { File = fileName },
            Metadata = new Dictionary<string, object> { ["error"] = error }
        };
    }
}