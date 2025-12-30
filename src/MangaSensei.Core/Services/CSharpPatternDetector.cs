using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;

namespace MangaSensei.Core.Services;

public class CSharpPatternDetector : IPatternDetector
{
    public ProgrammingLanguage SupportedLanguage => ProgrammingLanguage.CSharp;

    public async Task<List<Evidence>> DetectPatternsAsync(string code, string fileName = "")
    {
        var evidences = new List<Evidence>();
        
        try
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = await tree.GetRootAsync();

            // 1. Missing try/catch em métodos async
            evidences.AddRange(DetectMissingAsyncErrorHandling(root, fileName));
            
            // 2. Métodos > 50 linhas
            evidences.AddRange(DetectLongMethods(root, fileName));
            
            // 3. Aninhamento > 4 níveis
            evidences.AddRange(DetectDeepNesting(root, fileName));
            
            // 4. Uso de .Result em async
            evidences.AddRange(DetectAsyncResultUsage(root, fileName));
            
            // 5. Loops desnecessários
            evidences.AddRange(DetectUnnecessaryLoops(root, fileName));
        }
        catch (Exception ex)
        {
            // Log error but don't fail analysis
            evidences.Add(CreateErrorEvidence(ex.Message, fileName));
        }

        return evidences;
    }

    private List<Evidence> DetectMissingAsyncErrorHandling(SyntaxNode root, string fileName)
    {
        var evidences = new List<Evidence>();
        
        var asyncMethods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .Where(m => m.Modifiers.Any(SyntaxKind.AsyncKeyword));

        foreach (var method in asyncMethods)
        {
            var hasAwait = method.DescendantNodes().OfType<AwaitExpressionSyntax>().Any();
            var hasTryCatch = method.DescendantNodes().OfType<TryStatementSyntax>().Any();
            
            if (hasAwait && !hasTryCatch)
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "MISSING_ASYNC_ERROR_HANDLING",
                    Language = ProgrammingLanguage.CSharp,
                    Description = $"Async method '{method.Identifier}' uses await but lacks try/catch",
                    Confidence = 0.8,
                    Timestamp = DateTime.UtcNow,
                    Location = GetLocation(method, fileName),
                    Metadata = new Dictionary<string, object>
                    {
                        ["method_name"] = method.Identifier.ToString(),
                        ["concept"] = ConceptType.ErrorHandling.ToString()
                    }
                });
            }
        }

        return evidences;
    }

    private List<Evidence> DetectLongMethods(SyntaxNode root, string fileName)
    {
        var evidences = new List<Evidence>();
        
        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        foreach (var method in methods)
        {
            var lineCount = method.GetText().Lines.Count;
            if (lineCount > 50)
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "LONG_METHOD",
                    Language = ProgrammingLanguage.CSharp,
                    Description = $"Method '{method.Identifier}' has {lineCount} lines (>50)",
                    Confidence = 0.9,
                    Timestamp = DateTime.UtcNow,
                    Location = GetLocation(method, fileName),
                    Metadata = new Dictionary<string, object>
                    {
                        ["method_name"] = method.Identifier.ToString(),
                        ["line_count"] = lineCount,
                        ["concept"] = ConceptType.MethodLength.ToString()
                    }
                });
            }
        }

        return evidences;
    }

    private List<Evidence> DetectDeepNesting(SyntaxNode root, string fileName)
    {
        var evidences = new List<Evidence>();
        
        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        foreach (var method in methods)
        {
            var maxDepth = CalculateNestingDepth(method);
            if (maxDepth > 4)
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "DEEP_NESTING",
                    Language = ProgrammingLanguage.CSharp,
                    Description = $"Method '{method.Identifier}' has nesting depth of {maxDepth} (>4)",
                    Confidence = 0.85,
                    Timestamp = DateTime.UtcNow,
                    Location = GetLocation(method, fileName),
                    Metadata = new Dictionary<string, object>
                    {
                        ["method_name"] = method.Identifier.ToString(),
                        ["nesting_depth"] = maxDepth,
                        ["concept"] = ConceptType.NestingDepth.ToString()
                    }
                });
            }
        }

        return evidences;
    }

    private List<Evidence> DetectAsyncResultUsage(SyntaxNode root, string fileName)
    {
        var evidences = new List<Evidence>();
        
        var resultAccesses = root.DescendantNodes()
            .OfType<MemberAccessExpressionSyntax>()
            .Where(m => m.Name.Identifier.ValueText == "Result");

        foreach (var resultAccess in resultAccesses)
        {
            evidences.Add(new Evidence
            {
                Id = Guid.NewGuid(),
                Type = "ASYNC_RESULT_USAGE",
                Language = ProgrammingLanguage.CSharp,
                Description = "Using .Result on async operation can cause deadlock",
                Confidence = 0.9,
                Timestamp = DateTime.UtcNow,
                Location = GetLocation(resultAccess, fileName),
                Metadata = new Dictionary<string, object>
                {
                    ["concept"] = ConceptType.AsyncFlow.ToString()
                }
            });
        }

        return evidences;
    }

    private List<Evidence> DetectUnnecessaryLoops(SyntaxNode root, string fileName)
    {
        var evidences = new List<Evidence>();
        
        var forEachLoops = root.DescendantNodes().OfType<ForEachStatementSyntax>();

        foreach (var loop in forEachLoops)
        {
            // Simple heuristic: single statement loops that could be LINQ
            var statements = loop.Statement is BlockSyntax block ? 
                block.Statements : new SyntaxList<StatementSyntax> { loop.Statement };
            
            if (statements.Count == 1)
            {
                evidences.Add(new Evidence
                {
                    Id = Guid.NewGuid(),
                    Type = "UNNECESSARY_LOOP",
                    Language = ProgrammingLanguage.CSharp,
                    Description = "Simple loop could potentially be replaced with LINQ",
                    Confidence = 0.6,
                    Timestamp = DateTime.UtcNow,
                    Location = GetLocation(loop, fileName),
                    Metadata = new Dictionary<string, object>
                    {
                        ["concept"] = ConceptType.LinqUsage.ToString()
                    }
                });
            }
        }

        return evidences;
    }

    private int CalculateNestingDepth(SyntaxNode node)
    {
        var maxDepth = 0;
        var currentDepth = 0;

        foreach (var descendant in node.DescendantNodes())
        {
            if (IsNestingNode(descendant))
            {
                currentDepth++;
                maxDepth = Math.Max(maxDepth, currentDepth);
            }
        }

        return maxDepth;
    }

    private bool IsNestingNode(SyntaxNode node)
    {
        return node is IfStatementSyntax ||
               node is ForStatementSyntax ||
               node is ForEachStatementSyntax ||
               node is WhileStatementSyntax ||
               node is TryStatementSyntax ||
               node is SwitchStatementSyntax;
    }

    private EvidenceLocation GetLocation(SyntaxNode node, string fileName)
    {
        var span = node.GetLocation().GetLineSpan();
        return new EvidenceLocation
        {
            File = fileName,
            StartLine = span.StartLinePosition.Line + 1,
            EndLine = span.EndLinePosition.Line + 1,
            StartColumn = span.StartLinePosition.Character,
            EndColumn = span.EndLinePosition.Character
        };
    }

    private Evidence CreateErrorEvidence(string error, string fileName)
    {
        return new Evidence
        {
            Id = Guid.NewGuid(),
            Type = "ANALYSIS_ERROR",
            Language = ProgrammingLanguage.CSharp,
            Description = $"Analysis error: {error}",
            Confidence = 0.0,
            Timestamp = DateTime.UtcNow,
            Location = new EvidenceLocation { File = fileName },
            Metadata = new Dictionary<string, object> { ["error"] = error }
        };
    }
}