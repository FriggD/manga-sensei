namespace MangaSensei.Core.Domain;

public enum ConceptType
{
    // Language Features (5 conceitos)
    AsyncFlow,
    ErrorHandling,
    ResourceManagement,
    NullHandling,
    CollectionUsage,

    // Code Structure (5 conceitos)
    MethodLength,
    NestingDepth,
    SingleResponsibility,
    ControlFlow,
    CodeDuplication,

    // Performance (3 conceitos)
    LoopOptimization,
    StringConcatenation,
    LinqUsage,

    // Best Practices (2 conceitos)
    NamingConventions,
    CommentUsage,

    // Aliases for backward compatibility
    ASYNC_FLOW = AsyncFlow,
    ERROR_HANDLING = ErrorHandling,
    OBJECT_DESIGN = SingleResponsibility,
    GENERAL_PROGRAMMING = NamingConventions
}