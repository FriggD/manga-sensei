# MangaSensei — Multi-Language Strategy

Este documento define como o MangaSensei lida com múltiplas linguagens de programação sem confundir conceitos técnicos.

**Core Rule:** O sistema ensina conceitos, não linguagens.

---

## Purpose

- Definir estratégia clara para suporte a múltiplas linguagens
- Evitar confusão entre conceitos universais e especificidades de linguagem
- Estabelecer critérios para generalização vs. especialização
- Garantir transferência eficaz de conhecimento entre linguagens

---

## Fundamental Principles

### 1. Concept-First Approach
O sistema prioriza conceitos técnicos abstratos sobre sintaxe específica:

```
ASYNC_FLOW (conceito) → {
  C#: async/await/Task,
  Python: async/await/asyncio,
  JavaScript: async/await/Promise
}
```

### 2. Language-Agnostic Gap Detection
Gaps são identificados por conceito, não por linguagem:

```json
{
  "gap": "MISSING_ERROR_HANDLING",
  "concept": "ERROR_HANDLING",
  "manifestations": {
    "csharp": "Missing try-catch around async operations",
    "python": "Missing except blocks in async functions",
    "java": "Missing exception handling in CompletableFuture"
  }
}
```

### 3. Transferable Learning
Conhecimento adquirido em uma linguagem deve ser aplicável em outras:

- Gap resolvido em C# → Monitoramento em Python
- Exercício de conceito → Adaptável para múltiplas linguagens
- Progresso conceitual → Independente de linguagem específica

---

## When to Generalize

### Critérios para Generalização

Generalizar quando **TODOS** os critérios forem atendidos:

**1. Conceito é linguisticamente equivalente**
```
✅ ASYNC_FLOW: async/await existe em C#, Python, JavaScript
✅ ERROR_HANDLING: try/catch/finally é universal
✅ LOOP_OPTIMIZATION: estruturas de repetição são similares
```

**2. Erro é estrutural**
```
✅ Esquecer await em operações assíncronas
✅ Não tratar exceções em operações de risco
✅ Usar loops desnecessários para operações simples
```

**3. Comportamento é transferível**
```
✅ Princípios de async/await se aplicam universalmente
✅ Estratégias de error handling são transferíveis
✅ Otimizações de performance têm lógica similar
```

### Exemplos de Generalização Válida

**ASYNC_FLOW - Esquecer await:**
```csharp
// C# - Problemático
public async Task ProcessData()
{
    var result = GetDataAsync(); // Missing await
    return result.ToString();
}
```

```python
# Python - Mesmo conceito
async def process_data():
    result = get_data_async()  # Missing await
    return str(result)
```

**Gap generalizado:** `MISSING_AWAIT_OPERATOR`
**Exercício:** Conceito de await em diferentes linguagens

---

## When NOT to Generalize

### Critérios para NÃO Generalizar

Não generalizar quando **QUALQUER** critério for verdadeiro:

**1. Semântica muda entre linguagens**
```
❌ Gerenciamento de memória: C++ vs Python
❌ Null safety: C# nullable vs Kotlin
❌ Concorrência: Go goroutines vs Java threads
```

**2. Runtime muda comportamento**
```
❌ Garbage collection: diferentes estratégias
❌ Threading models: diferentes implementações
❌ Performance characteristics: JIT vs interpretado
```

**3. Abstração é específica da linguagem**
```
❌ RAII em C++: não existe em linguagens GC
❌ Decorators em Python: conceito específico
❌ Extension methods em C#: não universal
```

### Exemplos de NÃO Generalização

**Gerenciamento de Memória Manual:**
```cpp
// C++ - Específico da linguagem
std::unique_ptr<Data> data = std::make_unique<Data>();
// Conceito não existe em Python/C#/Java
```

**Gap específico:** `CPP_MEMORY_MANAGEMENT`
**Não generalizar:** Conceito não transferível

---

## Language-Specific Feedback

### Tipos de Feedback

**1. Conceitual (Prioridade Alta)**
- Foca no conceito técnico abstrato
- Transferível entre linguagens
- Base para geração de exercícios

```json
{
  "type": "CONCEPTUAL",
  "concept": "ERROR_HANDLING",
  "message": "Consider handling potential exceptions in async operations",
  "transferable": true,
  "priority": "HIGH"
}
```

**2. Sintático (Prioridade Média)**
- Específico da linguagem
- Melhora qualidade do código
- Não transferível diretamente

```json
{
  "type": "SYNTACTIC",
  "language": "csharp",
  "message": "Use 'using' statement for IDisposable resources",
  "transferable": false,
  "priority": "MEDIUM"
}
```

**3. Idiomático (Prioridade Baixa)**
- Convenções da linguagem/comunidade
- Melhora legibilidade
- Específico do ecossistema

```json
{
  "type": "IDIOMATIC",
  "language": "python",
  "message": "Use list comprehension instead of explicit loop",
  "transferable": false,
  "priority": "LOW"
}
```

### Priorização de Katas

**Katas priorizam feedback conceitual:**

1. **Conceitual** → Gera exercícios multi-linguagem
2. **Sintático** → Gera exercícios específicos da linguagem
3. **Idiomático** → Sugestões, raramente gera exercícios

---

## Cross-Language Gap Correlation

### Gap Linking Strategy

```json
{
  "concept": "ASYNC_FLOW",
  "linked_gaps": {
    "csharp_gap_id": "gap-cs-001",
    "python_gap_id": "gap-py-001",
    "javascript_gap_id": "gap-js-001"
  },
  "correlation_confidence": 0.85,
  "shared_exercises": ["async-basics", "error-in-async"]
}
```

### Benefits of Linking

- **Progresso unificado**: Melhoria em C# beneficia perfil Python
- **Exercícios eficientes**: Um conceito, múltiplas implementações
- **Transferência de conhecimento**: Aprendizado acelerado

---

## Language-Specific Adaptations

### Syntax Adaptation Rules

**Template-Based Generation:**
```json
{
  "concept": "ERROR_HANDLING",
  "template": "Handle {exception_type} in {operation_type}",
  "adaptations": {
    "csharp": {
      "exception_type": "Exception",
      "syntax": "try { ... } catch (Exception ex) { ... }"
    },
    "python": {
      "exception_type": "Exception",
      "syntax": "try: ... except Exception as e: ..."
    }
  }
}
```

### Difficulty Scaling

**Per-Language Complexity:**
```json
{
  "concept": "ASYNC_FLOW",
  "difficulty_by_language": {
    "javascript": "BEGINNER",    // Promises são intuitivos
    "csharp": "INTERMEDIATE",    // Task/async mais complexo
    "python": "INTERMEDIATE"     // asyncio tem curva de aprendizado
  }
}
```

---

## Anti-Goals

### Explicit Prohibitions

**❌ Comparar linguagens entre si**
```
// Nunca fazer:
"Python is better than Java for this task"
"C# handles this more elegantly than C++"
```

**❌ Dizer que uma linguagem é "melhor"**
```
// Evitar julgamentos:
"Use Python instead of Java"
"C# is superior for async programming"
```

**❌ Forçar padrões de outra linguagem**
```
// Não impor:
"Write Java code like C#"
"Use Python patterns in JavaScript"
```

### Neutral Language Stance

O sistema mantém neutralidade absoluta:
- Foca em conceitos, não em linguagens
- Respeita idiomas e convenções específicas
- Não faz recomendações de linguagem
- Evita comparações qualitativas

---

## Implementation Guidelines

### Gap Detection Pipeline

```
1. Code Analysis → Language-Specific Patterns
2. Pattern Mapping → Universal Concepts  
3. Concept Validation → Cross-Language Check
4. Gap Creation → Language-Agnostic Gap
5. Exercise Generation → Multi-Language Katas
```

### Data Model

```json
{
  "gap": {
    "id": "gap-uuid",
    "concept": "ASYNC_FLOW",
    "language_manifestations": {
      "csharp": {
        "patterns": ["missing-await", "sync-over-async"],
        "confidence": 0.85
      },
      "python": {
        "patterns": ["missing-await", "blocking-in-async"],
        "confidence": 0.78
      }
    },
    "generalization_level": "HIGH",
    "transferable": true
  }
}
```

### Exercise Templates

```json
{
  "exercise_template": {
    "concept": "ERROR_HANDLING",
    "description": "Implement proper error handling for {operation}",
    "language_variants": {
      "csharp": {
        "starter_code": "// C# specific template",
        "tests": "// C# specific tests",
        "hints": ["Use try-catch", "Consider specific exceptions"]
      },
      "python": {
        "starter_code": "# Python specific template", 
        "tests": "# Python specific tests",
        "hints": ["Use try-except", "Consider exception types"]
      }
    }
  }
}
```

---

## Quality Metrics

### Cross-Language Effectiveness

```json
{
  "metrics": {
    "concept_transfer_rate": "> 70%",
    "cross_language_improvement": "> 50%", 
    "generalization_accuracy": "> 80%",
    "language_specific_satisfaction": "> 75%"
  }
}
```

### Success Indicators

- **Conceito aprendido em linguagem A** → **Aplicado corretamente em linguagem B**
- **Gap resolvido universalmente** → **Não reaparece em outras linguagens**
- **Exercício conceitual** → **Melhoria em múltiplas linguagens**

Este documento garante que o MangaSensei ensine conceitos universais respeitando especificidades de cada linguagem.