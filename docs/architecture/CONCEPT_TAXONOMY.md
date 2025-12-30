# MangaSensei — Concept Taxonomy

Este documento define o vocabulário comum de conceitos técnicos usado pelo MangaSensei para raciocinar sobre código independentemente da linguagem de programação.

---

## Purpose

- Criar um vocabulário comum de conceitos técnicos independente de linguagem
- Permitir que agentes raciocinem em conceitos abstratos, não em sintaxe específica
- Facilitar transferência de conhecimento entre linguagens
- Padronizar detecção de gaps e geração de exercícios

**Princípio fundamental:** Agentes não raciocinam em sintaxe, mas em conceitos.

---

## Concept Definition

Um conceito é:

- **Abstrato**: Representa uma ideia técnica, não implementação específica
- **Observável via código**: Pode ser detectado através de análise de código
- **Transferível entre linguagens**: Aplica-se a múltiplas linguagens de programação

### Exemplos Válidos vs. Inválidos

**✅ Exemplo válido:**
```
ASYNC_FLOW - Conceito de programação assíncrona
```

**❌ Exemplo inválido:**
```
Task.Run() - Sintaxe específica do C#
```

---

## Concept Hierarchy

### ASYNC_FLOW
Programação assíncrona e controle de fluxo não-bloqueante

**Sub-conceitos:**
- `EVENT_LOOP` - Gerenciamento de loop de eventos
- `AWAIT_SEMANTICS` - Semântica de espera assíncrona
- `DEADLOCK_RISK` - Riscos de deadlock em código assíncrono
- `CALLBACK_HELL` - Aninhamento excessivo de callbacks
- `PROMISE_CHAINING` - Encadeamento de operações assíncronas

### ERROR_HANDLING
Tratamento e propagação de erros

**Sub-conceitos:**
- `EXCEPTION_PROPAGATION` - Propagação de exceções através da call stack
- `RETRY_STRATEGY` - Estratégias de retry para operações falhíveis
- `FAIL_FAST` - Falha rápida vs. recuperação graceful
- `ERROR_BOUNDARIES` - Isolamento de erros em componentes
- `RESOURCE_CLEANUP` - Limpeza de recursos em cenários de erro

### DATA_STRUCTURES
Estruturas de dados e seu uso apropriado

**Sub-conceitos:**
- `MUTABILITY` - Gerenciamento de estado mutável vs. imutável
- `COMPLEXITY_AWARENESS` - Consciência de complexidade algorítmica
- `COLLECTION_CHOICE` - Escolha apropriada de coleções
- `MEMORY_EFFICIENCY` - Uso eficiente de memória
- `LAZY_EVALUATION` - Avaliação preguiçosa de dados

### CONTROL_FLOW
Estruturas de controle e lógica de programa

**Sub-conceitos:**
- `EARLY_RETURN` - Uso de retornos antecipados
- `GUARD_CLAUSES` - Cláusulas de guarda para validação
- `LOOP_OPTIMIZATION` - Otimização de estruturas de repetição
- `CONDITIONAL_COMPLEXITY` - Complexidade de estruturas condicionais
- `STATE_MACHINE` - Máquinas de estado explícitas

### ABSTRACTION_DESIGN
Design de abstrações e interfaces

**Sub-conceitos:**
- `SINGLE_RESPONSIBILITY` - Princípio da responsabilidade única
- `DEPENDENCY_INVERSION` - Inversão de dependências
- `INTERFACE_SEGREGATION` - Segregação de interfaces
- `COMPOSITION_OVER_INHERITANCE` - Composição vs. herança
- `ENCAPSULATION` - Encapsulamento de dados e comportamento

### RESOURCE_MANAGEMENT
Gerenciamento de recursos do sistema

**Sub-conceitos:**
- `LIFECYCLE_MANAGEMENT` - Gerenciamento de ciclo de vida de objetos
- `CONNECTION_POOLING` - Pool de conexões
- `MEMORY_LEAKS` - Prevenção de vazamentos de memória
- `DISPOSAL_PATTERNS` - Padrões de liberação de recursos
- `THREAD_SAFETY` - Segurança em ambientes multi-thread

---

## Language Mapping Rules

Cada conceito pode ter múltiplas manifestações sintáticas:

### ASYNC_FLOW
```json
{
  "concept": "ASYNC_FLOW",
  "manifestations": {
    "csharp": ["async", "await", "Task", "Task<T>", "ConfigureAwait"],
    "python": ["async", "await", "asyncio", "coroutine"],
    "java": ["CompletableFuture", "Future", "async", "Executor"],
    "javascript": ["async", "await", "Promise", "then", "catch"]
  }
}
```

### ERROR_HANDLING
```json
{
  "concept": "ERROR_HANDLING",
  "manifestations": {
    "csharp": ["try", "catch", "finally", "throw", "Exception"],
    "python": ["try", "except", "finally", "raise", "Exception"],
    "java": ["try", "catch", "finally", "throw", "Exception"],
    "javascript": ["try", "catch", "finally", "throw", "Error"]
  }
}
```

### RESOURCE_CLEANUP
```json
{
  "concept": "RESOURCE_CLEANUP",
  "manifestations": {
    "csharp": ["using", "IDisposable", "Dispose", "finally"],
    "python": ["with", "__enter__", "__exit__", "finally"],
    "java": ["try-with-resources", "AutoCloseable", "finally"],
    "javascript": ["finally", "cleanup callbacks"]
  }
}
```

**Importante:** Mapeamento é descritivo, nunca normativo. Não prescreve como implementar, apenas identifica manifestações.

---

## Concept Relationships

### Hierarchical Relationships
```
ERROR_HANDLING
├── EXCEPTION_PROPAGATION
├── RETRY_STRATEGY
└── RESOURCE_CLEANUP
    ├── LIFECYCLE_MANAGEMENT
    └── DISPOSAL_PATTERNS
```

### Cross-Cutting Relationships
```
ASYNC_FLOW + ERROR_HANDLING = ASYNC_ERROR_HANDLING
MUTABILITY + THREAD_SAFETY = CONCURRENT_DATA_ACCESS
COMPLEXITY_AWARENESS + COLLECTION_CHOICE = PERFORMANCE_OPTIMIZATION
```

---

## Adding New Concepts

### Requisitos para Novos Conceitos

**Critérios obrigatórios:**
- Deve aparecer em pelo menos 2 linguagens suportadas
  **OU**
- Ser fundamental para raciocínio técnico (ex: COMPLEXITY_AWARENESS)

**Documentação obrigatória:**
- Descrição clara e objetiva
- Exemplos de manifestação em código
- Contraexemplos (o que NÃO é o conceito)
- Relacionamentos com conceitos existentes

### Processo de Adição

1. **Proposta**: Definir conceito e justificativa
2. **Validação**: Verificar critérios e evitar duplicação
3. **Mapeamento**: Identificar manifestações em linguagens
4. **Documentação**: Criar exemplos e contraexemplos
5. **Integração**: Atualizar hierarquia e relacionamentos

### Exemplo de Nova Adição

```json
{
  "concept": "CACHING_STRATEGY",
  "description": "Estratégias de cache para otimização de performance",
  "parent": "PERFORMANCE_OPTIMIZATION",
  "manifestations": {
    "csharp": ["MemoryCache", "IMemoryCache", "CacheItemPolicy"],
    "python": ["functools.lru_cache", "cachetools"],
    "java": ["@Cacheable", "CacheManager", "Ehcache"]
  },
  "examples": [
    "Memoization de resultados computacionalmente caros",
    "Cache de consultas de banco de dados",
    "Cache de objetos frequentemente acessados"
  ],
  "counter_examples": [
    "Variáveis temporárias simples",
    "Otimizações de compilador",
    "Buffer de I/O do sistema operacional"
  ]
}
```

---

## Anti-Patterns

### ❌ Conceitos Duplicados
```
// Evitar:
ASYNC_PROGRAMMING + ASYNCHRONOUS_FLOW
// Usar:
ASYNC_FLOW (único conceito)
```

### ❌ Conceitos Puramente Sintáticos
```
// Evitar:
FOREACH_LOOP (sintaxe específica)
// Usar:
ITERATION_PATTERNS (conceito abstrato)
```

### ❌ Conceitos Dependentes de Framework
```
// Evitar:
SPRING_DEPENDENCY_INJECTION (framework específico)
// Usar:
DEPENDENCY_INVERSION (princípio geral)
```

---

## Concept Validation Rules

### Critérios de Qualidade

**Abstração apropriada:**
- Não muito específico (sintaxe)
- Não muito genérico (programação)
- Nível certo de abstração para detecção

**Observabilidade:**
- Detectável via análise estática
- Padrões identificáveis no código
- Métricas mensuráveis

**Transferibilidade:**
- Aplica-se a múltiplas linguagens
- Conceito universal de programação
- Não dependente de paradigma específico

### Métricas de Validação

```json
{
  "concept_metrics": {
    "language_coverage": "> 2 linguagens",
    "detection_confidence": "> 0.7",
    "false_positive_rate": "< 15%",
    "gap_generation_rate": "> 60%"
  }
}
```

---

## Versioning and Evolution

### Concept Versioning

- Conceitos são versionados (v1.0, v1.1, etc.)
- Mudanças breaking geram nova versão major
- Adições de manifestações geram versão minor
- Correções geram versão patch

### Evolution Process

**Mensal:** Revisão de conceitos com baixa detecção
**Trimestral:** Análise de novos conceitos necessários
**Semestral:** Revisão completa da taxonomia

Este documento define o vocabulário técnico fundamental para o raciocínio dos agentes do MangaSensei.