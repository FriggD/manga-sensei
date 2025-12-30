# MangaSensei — RAG Strategy

Este documento define como o sistema recupera conhecimento sem permitir alucinação do LLM.

**Princípio Fundamental:** RAG aqui é restritivo por design. Mais contexto ≠ melhor contexto.

---

## Purpose

- Definir estratégia restritiva de recuperação de conhecimento
- Prevenir alucinações através de contexto controlado
- Garantir que apenas informações validadas sejam utilizadas
- Estabelecer regras claras de fallback quando contexto é insuficiente
- Manter rastreabilidade completa das fontes utilizadas

---

## Retrieval Rules

### Critérios Obrigatórios de Recuperação

O sistema **SÓ** recupera chunks que atendam **TODOS** os critérios:

**1. Associados ao Conceito Alvo**
```json
{
  "rule": "CONCEPT_ASSOCIATION",
  "validation": {
    "concept_mapping": "chunk.concepts INTERSECT query.target_concepts",
    "minimum_overlap": "≥ 1 conceito em comum",
    "concept_relevance": "score ≥ 0.7"
  },
  "example": {
    "query_concepts": ["ASYNC_FLOW", "ERROR_HANDLING"],
    "valid_chunk": "concepts: ['ASYNC_FLOW', 'EXCEPTION_PROPAGATION']",
    "invalid_chunk": "concepts: ['DATA_STRUCTURES', 'ALGORITHMS']"
  }
}
```

**2. Compatíveis com a Linguagem Usada**
```json
{
  "rule": "LANGUAGE_COMPATIBILITY",
  "validation": {
    "exact_match": "chunk.language_context == query.language",
    "language_agnostic": "chunk.language_context == 'language_agnostic'",
    "cross_language": "only if explicitly requested"
  },
  "priority_order": [
    "exact language match",
    "language agnostic content", 
    "related language family (if configured)"
  ]
}
```

**3. Compatíveis com o Nível do Usuário**
```json
{
  "rule": "DIFFICULTY_COMPATIBILITY",
  "validation": {
    "user_level": "from user profile",
    "chunk_level": "from chunk metadata",
    "tolerance": "±1 level maximum"
  },
  "matching_rules": {
    "BEGINNER": ["BEGINNER", "INTERMEDIATE"],
    "INTERMEDIATE": ["BEGINNER", "INTERMEDIATE", "ADVANCED"],
    "ADVANCED": ["INTERMEDIATE", "ADVANCED"]
  }
}
```

**4. Fonte Confiável Verificada**
```json
{
  "rule": "SOURCE_RELIABILITY",
  "validation": {
    "source_whitelist": "only approved sources",
    "quality_score": "≥ 0.7",
    "recency_check": "not obsolete",
    "author_credibility": "verified credentials"
  },
  "rejection_criteria": [
    "source not in whitelist",
    "quality score < 0.7",
    "flagged as obsolete",
    "author credentials invalid"
  ]
}
```

### Filtering Pipeline

```python
class RAGRetrieval:
    def retrieve_chunks(self, query, user_profile):
        # 1. Semantic similarity search
        candidates = self.vector_search(query.embedding, top_k=50)
        
        # 2. Apply mandatory filters
        filtered = self.apply_filters(candidates, query, user_profile)
        
        # 3. Rank and select final chunks
        selected = self.rank_and_select(filtered, max_chunks=5)
        
        return selected
    
    def apply_filters(self, candidates, query, user_profile):
        return [
            chunk for chunk in candidates
            if self.validate_concept_association(chunk, query) and
               self.validate_language_compatibility(chunk, query) and
               self.validate_difficulty_level(chunk, user_profile) and
               self.validate_source_reliability(chunk)
        ]
```

---

## Context Assembly

### Fixed Context Limits

```json
{
  "context_limits": {
    "max_chunks": 5,
    "max_tokens": 2000,
    "max_sources": 3,
    "chunk_size_range": "300-600 tokens each"
  },
  "hard_limits": {
    "never_exceed": "2500 tokens total",
    "minimum_viable": "1 chunk minimum",
    "timeout": "5 seconds retrieval max"
  }
}
```

### Assembly Strategy

**1. Priorizar Diversidade de Fontes**
```python
def assemble_context(chunks):
    # Group by source
    by_source = group_by_source(chunks)
    
    # Select max 2 chunks per source
    selected = []
    for source, source_chunks in by_source.items():
        selected.extend(source_chunks[:2])
    
    # Ensure diversity while respecting limits
    return balance_sources(selected, max_chunks=5)
```

**2. Evitar Redundância Semântica**
```python
def remove_semantic_redundancy(chunks):
    selected = [chunks[0]]  # Always include highest ranked
    
    for chunk in chunks[1:]:
        if not is_semantically_redundant(chunk, selected):
            selected.append(chunk)
            if len(selected) >= 5:
                break
    
    return selected

def is_semantically_redundant(chunk, existing_chunks):
    for existing in existing_chunks:
        similarity = cosine_similarity(chunk.embedding, existing.embedding)
        if similarity > 0.85:  # High similarity threshold
            return True
    return False
```

**3. Contexto Sempre Antes do Prompt**
```json
{
  "context_structure": {
    "order": "CONTEXT → USER_QUERY → INSTRUCTIONS",
    "format": "structured with clear boundaries",
    "chunk_identification": "each chunk has unique ID",
    "source_attribution": "clear source references"
  }
}
```

### Context Template

```
=== RETRIEVED CONTEXT ===

[CHUNK_001] Source: "Clean Code - Chapter 7" | Concepts: ERROR_HANDLING | Level: INTERMEDIATE
{chunk_content_1}

[CHUNK_002] Source: "Microsoft .NET Docs - Async" | Concepts: ASYNC_FLOW | Level: INTERMEDIATE  
{chunk_content_2}

[CHUNK_003] Source: "Effective Java - Item 69" | Concepts: EXCEPTION_PROPAGATION | Level: ADVANCED
{chunk_content_3}

=== END CONTEXT ===

User Query: {user_question}

Instructions: {llm_instructions}
```

---

## Fallback Strategy

### Insufficient Context Scenarios

**Quando não há contexto suficiente:**

**1. O Sistema NÃO Inventa**
```json
{
  "scenario": "NO_RELEVANT_CHUNKS",
  "response": "EXPLICIT_LIMITATION",
  "never_do": [
    "generate content from LLM knowledge",
    "make up examples",
    "provide generic advice",
    "hallucinate information"
  ]
}
```

**2. Feedback Informa Limitação**
```json
{
  "fallback_responses": {
    "no_chunks_found": "Não encontrei informações específicas sobre {concept} em {language} no meu conhecimento atual.",
    "insufficient_level": "Não tenho conteúdo adequado ao seu nível atual para este conceito.",
    "language_not_supported": "Ainda não tenho informações suficientes sobre {concept} em {language}.",
    "concept_not_covered": "Este conceito ainda não está coberto na minha base de conhecimento."
  }
}
```

**3. Sugestão de Ingestão Futura**
```json
{
  "improvement_suggestions": {
    "content_gap_identified": "Identifiquei uma lacuna no conhecimento sobre {concept}",
    "source_recommendation": "Recomendo adicionar documentação oficial sobre {topic}",
    "priority_indication": "Esta é uma área prioritária para expansão do conhecimento"
  }
}
```

### Fallback Implementation

```python
class RAGFallbackHandler:
    def handle_insufficient_context(self, query, retrieved_chunks):
        if len(retrieved_chunks) == 0:
            return self.no_chunks_response(query)
        
        if self.context_quality_too_low(retrieved_chunks):
            return self.low_quality_response(query)
        
        if self.context_size_insufficient(retrieved_chunks):
            return self.insufficient_size_response(query)
        
        # Context is adequate, proceed normally
        return None
    
    def no_chunks_response(self, query):
        return {
            "type": "FALLBACK",
            "message": f"Não encontrei informações específicas sobre {query.concepts} em {query.language}.",
            "suggestion": "Considere adicionar documentação relevante à base de conhecimento.",
            "can_proceed": False
        }
```

---

## Anti-Hallucination Rules

### Strict Information Usage Rules

**1. LLM Só Pode Usar Informações do Contexto**
```json
{
  "rule": "CONTEXT_ONLY_INFORMATION",
  "enforcement": {
    "technical_facts": "must reference specific chunk",
    "code_examples": "must come from retrieved content",
    "best_practices": "must be sourced from context",
    "explanations": "must be grounded in provided material"
  },
  "violations": [
    "citing information not in context",
    "making claims without chunk reference",
    "using external knowledge for technical content"
  ]
}
```

**2. Conhecimento Geral Apenas Para Conectar Ideias**
```json
{
  "rule": "GENERAL_KNOWLEDGE_LIMITATION",
  "allowed_uses": {
    "linguistic_connections": "connecting concepts with natural language",
    "structural_organization": "organizing information logically",
    "clarification": "explaining terminology already in context"
  },
  "prohibited_uses": {
    "new_technical_content": "introducing facts not in chunks",
    "code_generation": "creating examples not sourced",
    "best_practice_advice": "recommending practices not referenced"
  }
}
```

**3. Afirmações Técnicas Devem Ser Sustentadas**
```json
{
  "rule": "TECHNICAL_CLAIM_SUBSTANTIATION",
  "requirements": {
    "chunk_reference": "every technical claim must cite chunk ID",
    "direct_quotation": "prefer direct quotes over paraphrasing",
    "source_attribution": "mention original source when relevant"
  },
  "format": {
    "inline_citation": "[CHUNK_001] states that async/await...",
    "reference_list": "Based on information from chunks 001, 002",
    "source_mention": "According to Clean Code (Chapter 7)..."
  }
}
```

### Validation Mechanisms

**Real-time Validation:**
```python
class AntiHallucinationValidator:
    def validate_response(self, llm_response, context_chunks):
        violations = []
        
        # Check for unsourced technical claims
        technical_claims = self.extract_technical_claims(llm_response)
        for claim in technical_claims:
            if not self.is_supported_by_context(claim, context_chunks):
                violations.append(f"Unsourced claim: {claim}")
        
        # Check for external knowledge usage
        if self.contains_external_knowledge(llm_response, context_chunks):
            violations.append("External knowledge detected")
        
        return violations
    
    def is_supported_by_context(self, claim, chunks):
        for chunk in chunks:
            if self.semantic_similarity(claim, chunk.content) > 0.8:
                return True
        return False
```

---

## Quality Assurance

### Retrieval Quality Metrics

```json
{
  "quality_metrics": {
    "retrieval_precision": "> 85%",
    "context_relevance": "> 90%", 
    "source_diversity": "≥ 2 sources when possible",
    "level_appropriateness": "> 80%",
    "response_grounding": "> 95%"
  }
}
```

### Monitoring and Alerting

**Automatic Monitoring:**
```json
{
  "monitoring_triggers": {
    "low_retrieval_success": "< 70% queries find relevant chunks",
    "high_fallback_rate": "> 20% queries trigger fallback",
    "context_quality_degradation": "average relevance < 0.8",
    "hallucination_detection": "any unsourced technical claims"
  }
}
```

**Quality Improvement Loop:**
```python
class RAGQualityImprovement:
    def analyze_retrieval_gaps(self):
        # Identify common query patterns with poor retrieval
        gap_patterns = self.find_retrieval_gaps()
        
        # Suggest content ingestion priorities
        ingestion_priorities = self.prioritize_content_needs(gap_patterns)
        
        # Recommend retrieval parameter adjustments
        parameter_adjustments = self.suggest_parameter_tuning()
        
        return {
            "content_gaps": gap_patterns,
            "ingestion_priorities": ingestion_priorities,
            "parameter_tuning": parameter_adjustments
        }
```

---

## Implementation Architecture

### RAG Service Interface

```csharp
public interface IRAGService
{
    Task<RAGResult> RetrieveContext(RAGQuery query, UserProfile userProfile);
}

public class RAGQuery
{
    public List<string> TargetConcepts { get; set; }
    public string Language { get; set; }
    public string QueryText { get; set; }
    public DifficultyLevel UserLevel { get; set; }
}

public class RAGResult
{
    public List<RetrievedChunk> Chunks { get; set; }
    public bool HasSufficientContext { get; set; }
    public string FallbackMessage { get; set; }
    public QualityMetrics Quality { get; set; }
}
```

### Integration with LLM Service

```csharp
public class LLMService
{
    public async Task<LLMResponse> GenerateResponse(LLMRequest request)
    {
        // 1. Retrieve context via RAG
        var ragResult = await _ragService.RetrieveContext(request.Query, request.UserProfile);
        
        // 2. Check if context is sufficient
        if (!ragResult.HasSufficientContext)
        {
            return CreateFallbackResponse(ragResult.FallbackMessage);
        }
        
        // 3. Assemble context + prompt
        var contextualPrompt = AssembleContextualPrompt(ragResult.Chunks, request);
        
        // 4. Generate response with anti-hallucination validation
        var response = await GenerateWithValidation(contextualPrompt);
        
        return response;
    }
}
```

Este documento garante que o RAG seja restritivo por design, prevenindo alucinações através de contexto controlado e validado.