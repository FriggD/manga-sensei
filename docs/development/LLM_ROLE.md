# MangaSensei — LLM Role

Este documento define exatamente o papel do LLM (Large Language Model) no MangaSensei e estabelece limites rígidos para prevenir alucinações e decisões inadequadas.

**Princípio Fundamental:** O LLM é uma interface linguística, não um agente cognitivo.

---

## Purpose

Este documento existe para impedir que o sistema:

- **Alucine** informações não baseadas em dados concretos
- **Contradiga decisões dos agentes** especializados
- **Vire um "avaliador mágico"** que toma decisões técnicas
- **Introduza viés** ou conhecimento não validado

---

## Core Principle

### O LLM nunca decide. Ele apenas expressa decisões já tomadas.

```
Agentes SPADE → Decisões Técnicas → Dados Estruturados
                                          ↓
LLM → Interface Linguística → Comunicação Natural
```

**Fluxo correto:**
1. Agentes analisam e decidem
2. Dados estruturados são gerados
3. LLM recebe dados + contexto
4. LLM formula resposta em linguagem natural

**Fluxo incorreto (BUG):**
1. LLM recebe código/problema
2. LLM analisa e decide
3. LLM gera resposta baseada em "conhecimento"

---

## What the LLM IS Allowed To Do

### ✅ Permitted Operations

**1. Redigir Explicações Técnicas**
```json
{
  "input": {
    "concept": "ASYNC_FLOW",
    "gap_data": "Missing await in 3 locations",
    "severity": "MEDIUM"
  },
  "output": "Você tem um padrão recorrente de operações assíncronas sem await..."
}
```

**2. Reformular Feedback Estruturado**
```json
{
  "input": {
    "agent_decision": "Gap CONFIRMED: ERROR_HANDLING",
    "evidence_count": 4,
    "confidence": 0.78
  },
  "output": "Identifiquei um padrão consistente relacionado ao tratamento de erros..."
}
```

**3. Criar Exemplos Ilustrativos**
```json
{
  "input": {
    "concept": "EXCEPTION_PROPAGATION",
    "language": "csharp",
    "user_context": "web_api"
  },
  "output": "Aqui está um exemplo de como tratar exceções em controllers..."
}
```

**4. Ajustar Tom e Profundidade**
```json
{
  "input": {
    "user_profile": "intermediate_level",
    "concept_mastery": "learning",
    "preferred_style": "concise"
  },
  "output": "Resposta adaptada ao nível e preferências do usuário"
}
```

**5. Resumir Trechos RAG**
```json
{
  "input": {
    "rag_chunks": ["chunk_1", "chunk_2", "chunk_3"],
    "query_context": "async best practices"
  },
  "output": "Baseado na documentação recuperada, as melhores práticas incluem..."
}
```

**6. Gerar Enunciados de Exercícios**
```json
{
  "input": {
    "kata_spec": {
      "concept": "ERROR_HANDLING",
      "difficulty": "intermediate",
      "language": "csharp"
    }
  },
  "output": "Implemente um método que faça download de arquivos com tratamento robusto..."
}
```

---

## What the LLM Is NOT Allowed To Do

### ❌ Prohibited Operations

**1. Analisar Código-fonte**
```
❌ LLM não pode receber código e inferir problemas
❌ LLM não pode fazer análise estática
❌ LLM não pode detectar padrões técnicos
```

**2. Detectar Gaps de Conhecimento**
```
❌ LLM não pode identificar lacunas de aprendizado
❌ LLM não pode inferir competências do usuário
❌ LLM não pode determinar recorrência de problemas
```

**3. Classificar Severidade de Erros**
```
❌ LLM não pode determinar se um erro é HIGH/MEDIUM/LOW
❌ LLM não pode priorizar gaps
❌ LLM não pode calcular impacto técnico
```

**4. Decidir Dificuldade de Exercícios**
```
❌ LLM não pode escolher nível de dificuldade
❌ LLM não pode adaptar complexidade
❌ LLM não pode determinar pré-requisitos
```

**5. Escolher Conceitos a Serem Ensinados**
```
❌ LLM não pode decidir o que ensinar
❌ LLM não pode priorizar conceitos
❌ LLM não pode criar currículo
```

**6. Introduzir Conhecimento Fora do RAG**
```
❌ LLM não pode usar conhecimento pré-treinado
❌ LLM não pode "inventar" informações
❌ LLM não pode fazer afirmações não fundamentadas
```

**7. Inferir Habilidades do Usuário**
```
❌ LLM não pode avaliar competência
❌ LLM não pode determinar nível de senioridade
❌ LLM não pode fazer julgamentos sobre capacidade
```

**8. Corrigir ou Contradizer Decisões dos Agentes**
```
❌ LLM não pode questionar decisões técnicas
❌ LLM não pode "corrigir" análises dos agentes
❌ LLM não pode introduzir interpretações alternativas
```

### Critical Rule
**Se qualquer uma dessas ações acontecer, isso é BUG ARQUITETURAL, não erro de prompt.**

---

## Input Contract

### Mandatory Input Elements

O LLM **SEMPRE** deve receber:

```json
{
  "target_concepts": ["ASYNC_FLOW", "ERROR_HANDLING"],
  "didactic_objective": "Explain gap detection results",
  "rag_context": {
    "chunks": ["chunk_id_1", "chunk_id_2"],
    "relevance_scores": [0.85, 0.72]
  },
  "user_profile_summary": {
    "mastery_level": "intermediate",
    "preferred_depth": "detailed",
    "language_focus": "csharp"
  },
  "expected_format": {
    "type": "explanation",
    "max_length": 500,
    "include_examples": true
  }
}
```

### Input Validation Rules

```javascript
function validateLLMInput(input) {
  const required = [
    'target_concepts',
    'didactic_objective', 
    'rag_context',
    'user_profile_summary',
    'expected_format'
  ];
  
  for (const field of required) {
    if (!input[field]) {
      throw new Error(`Invalid LLM call: missing ${field}`);
    }
  }
}
```

**Sem esses elementos, a chamada é INVÁLIDA.**

---

## Output Contract

### Mandatory Output Characteristics

Toda resposta do LLM **DEVE** ser:

**1. Ancorada em Contexto Fornecido**
```
✅ "Baseado na análise do seu código..."
❌ "Geralmente, desenvolvedores fazem..."
```

**2. Coerente com o Perfil do Usuário**
```
✅ "Considerando seu nível intermediário..."
❌ "Como você é iniciante..." (se perfil diz intermediário)
```

**3. Livre de Afirmações Absolutas Não Citadas**
```
✅ "A documentação sugere que..."
❌ "A melhor prática é sempre..."
```

**4. Compatível com o Nível do Conceito**
```
✅ Explicação adaptada ao mastery level
❌ Explicação genérica ou inadequada ao nível
```

### Recommended Output Elements

**Referências Internas (Chunk IDs)**
```json
{
  "response": "Baseado na documentação [chunk_async_001], o padrão recomendado...",
  "references": ["chunk_async_001", "chunk_error_002"]
}
```

---

## Violation Examples

### ❌ Prohibited Patterns

**Generalização Não Fundamentada:**
```
❌ "Geralmente desenvolvedores iniciantes erram isso"
❌ "A maioria dos programadores prefere..."
❌ "É comum que pessoas com seu perfil..."
```

**Prescrições Absolutas:**
```
❌ "Essa é a melhor forma de fazer"
❌ "Você deve sempre usar..."
❌ "Nunca faça isso em produção"
```

**Conhecimento Externo:**
```
❌ "Em produção, o ideal é sempre..."
❌ "Segundo Martin Fowler..."
❌ "A comunidade recomenda..."
```

**Julgamentos Técnicos:**
```
❌ "Seu código tem problemas sérios"
❌ "Isso está errado"
❌ "Você precisa melhorar em..."
```

### ✅ Correct Patterns

**Baseado em Evidência:**
```
✅ "A análise identificou um padrão recorrente..."
✅ "Baseado no seu histórico de exercícios..."
✅ "A documentação recuperada indica..."
```

**Contextualizado:**
```
✅ "Para o conceito que você está praticando..."
✅ "Considerando seu progresso atual..."
✅ "No contexto deste exercício..."
```

---

## Implementation Guidelines

### LLM Service Interface

```csharp
public interface ILLMService
{
    Task<LLMResponse> GenerateResponse(LLMRequest request);
}

public class LLMRequest
{
    public List<string> TargetConcepts { get; set; }
    public string DidacticObjective { get; set; }
    public RAGContext Context { get; set; }
    public UserProfileSummary UserProfile { get; set; }
    public ResponseFormat ExpectedFormat { get; set; }
}
```

### Validation Layer

```csharp
public class LLMRequestValidator
{
    public ValidationResult Validate(LLMRequest request)
    {
        // Validate all required fields
        // Ensure no prohibited operations
        // Check context completeness
    }
}
```

### Response Monitoring

```csharp
public class LLMResponseMonitor
{
    public void ValidateResponse(LLMResponse response, LLMRequest request)
    {
        // Check for prohibited patterns
        // Validate anchoring to context
        // Ensure consistency with user profile
    }
}
```

---

## Quality Assurance

### Automated Checks

**Input Validation:**
- [ ] All required fields present
- [ ] No raw code in input
- [ ] RAG context provided
- [ ] User profile included

**Output Validation:**
- [ ] Response anchored to provided context
- [ ] No absolute statements without citation
- [ ] Consistent with user profile
- [ ] No prohibited patterns detected

### Manual Review Triggers

**High-Risk Scenarios:**
- First-time concept explanations
- Complex multi-concept responses
- User profile edge cases
- RAG context ambiguity

### Monitoring Metrics

```json
{
  "llm_quality_metrics": {
    "context_anchoring_rate": "> 95%",
    "prohibited_pattern_rate": "< 2%",
    "user_profile_consistency": "> 90%",
    "hallucination_detection": "< 1%"
  }
}
```

---

## Emergency Protocols

### Violation Detection

**Automated Response:**
1. Log violation with full context
2. Return fallback response
3. Alert monitoring system
4. Trigger manual review

**Fallback Response Template:**
```
"Desculpe, não consegui processar sua solicitação adequadamente. 
Nossa equipe foi notificada e você receberá uma resposta em breve."
```

### Escalation Process

**Level 1:** Automated detection and fallback
**Level 2:** Manual review and correction
**Level 3:** System adjustment and retraining

Este documento garante que o LLM permaneça como interface linguística controlada, nunca como tomador de decisões técnicas.