using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using System.Text.RegularExpressions;

namespace MangaSensei.Core.Services;

public class PythonPatternDetector : IPatternDetector
{
    public ProgrammingLanguage SupportedLanguage => ProgrammingLanguage.Python;

    public async Task<List<Evidence>> DetectPatternsAsync(string code, string fileName = "")
    {
        var evidences = new List<Evidence>();
        
        try
        {
            var lines = code.Split('\n');
            
            // 1. Missing try/except em operações de risco
            evidences.AddRange(DetectMissingErrorHandling(lines, fileName));
            
            // 2. Funções longas (> 50 linhas)
            evidences.AddRange(DetectLongFunctions(lines, fileName));
            
            // 3. Aninhamento profundo
            evidences.AddRange(DetectDeepNesting(lines, fileName));
            
            // 4. Uso de except genérico
            evidences.AddRange(DetectGenericExcept(lines, fileName));
            
            // 5. Loops desnecessários (list comprehension)
            evidences.AddRange(DetectUnnecessaryLoops(lines, fileName));
        }
        catch (Exception ex)
        {
            evidences.Add(CreateErrorEvidence(ex.Message, fileName));
        }

        return evidences;
    }

    private List<Evidence> DetectMissingErrorHandling(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        var riskyOperations = new[] { "open(", "requests.", "json.loads", "int(", "float(" };
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            if (riskyOperations.Any(op => line.Contains(op)))
            {
                // Check if within try block (simplified)
                var inTryBlock = false;
                for (int j = Math.Max(0, i - 10); j < i; j++)
                {
                    if (lines[j].Trim().StartsWith("try:"))
                    {
                        inTryBlock = true;
                        break;
                    }
                }
                
                if (!inTryBlock)
                {
                    evidences.Add(new Evidence
                    {
                        Id = Guid.NewGuid(),
                        Type = "MISSING_ERROR_HANDLING",
                        Language = ProgrammingLanguage.Python,
                        Description = $"Risky operation without try/except: {line}",
                        Confidence = 0.75,
                        Timestamp = DateTime.UtcNow,
                        Location = new EvidenceLocation
                        {
                            File = fileName,
                            StartLine = i + 1,
                            EndLine = i + 1
                        },
                        Metadata = new Dictionary<string, object>
                        {
                            ["concept"] = ConceptType.ErrorHandling.ToString(),
                            ["operation"] = line
                        }
                    });
                }
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectLongFunctions(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        var functionPattern = new Regex(@"^\s*def\s+(\w+)\s*\(");
        
        for (int i = 0; i < lines.Length; i++)
        {
            var match = functionPattern.Match(lines[i]);
            if (match.Success)
            {
                var functionName = match.Groups[1].Value;
                var functionEnd = FindFunctionEnd(lines, i);
                var functionLength = functionEnd - i;
                
                if (functionLength > 50)
                {
                    evidences.Add(new Evidence
                    {
                        Id = Guid.NewGuid(),
                        Type = "LONG_FUNCTION",
                        Language = ProgrammingLanguage.Python,
                        Description = $"Function '{functionName}' has {functionLength} lines (>50)",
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
                            ["function_name"] = functionName,
                            ["line_count"] = functionLength
                        }
                    });
                }
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectDeepNesting(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        
        for (int i = 0; i < lines.Length; i++)
        {
            var indentLevel = GetIndentLevel(lines[i]);
            
            if (indentLevel > 16) // 4 spaces * 4 levels
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "DEEP_NESTING",
                    Language = ProgrammingLanguage.Python,
                    Description = $"Deep nesting detected at level {indentLevel / 4}",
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
                        ["concept"] = ConceptType.NestingDepth.ToString(),
                        ["nesting_level"] = indentLevel / 4
                    }
                });
            }
        }
        
        return evidences;
    }

    private List<Evidence> DetectGenericExcept(string[] lines, string fileName)
    {
        var evidences = new List<Evidence>();
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            if (line == "except:" || line.StartsWith("except Exception:"))
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "GENERIC_EXCEPTION",
                    Language = ProgrammingLanguage.Python,
                    Description = "Generic exception handling - consider specific exceptions",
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
                        ["concept"] = ConceptType.ErrorHandling.ToString()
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
            
            // Simple pattern: for item in list: result.append(transform(item))
            if (line.StartsWith("for ") && line.EndsWith(":"))
            {
                if (i + 1 < lines.Length)
                {
                    var nextLine = lines[i + 1].Trim();
                    if (nextLine.Contains(".append(") && GetIndentLevel(lines[i + 1]) > GetIndentLevel(lines[i]))
                    {
                        evidences.Add(new Evidence
                        {
                            Id = Guid.NewGuid(),
                            Type = "UNNECESSARY_LOOP",
                            Language = ProgrammingLanguage.Python,
                            Description = "Loop could potentially be replaced with list comprehension",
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

    private int FindFunctionEnd(string[] lines, int startIndex)
    {
        var baseIndent = GetIndentLevel(lines[startIndex]);
        
        for (int i = startIndex + 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;
            
            var currentIndent = GetIndentLevel(lines[i]);
            if (currentIndent <= baseIndent && !line.StartsWith("#"))
            {
                return i - 1;
            }
        }
        
        return lines.Length - 1;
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
            Language = ProgrammingLanguage.Python,
            Description = $"Analysis error: {error}",
            Confidence = 0.0,
            Timestamp = DateTime.UtcNow,
            Location = new EvidenceLocation { File = fileName },
            Metadata = new Dictionary<string, object> { ["error"] = error }
        };
    }
}