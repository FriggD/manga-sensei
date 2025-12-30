# MangaSensei — Explanation Style Guide

Este documento padroniza como explicações são geradas e adaptadas no MangaSensei.

**Princípio Fundamental:** Consistência > eloquência.

---

## Purpose

- Padronizar geração e adaptação de explicações técnicas
- Garantir consistência na comunicação com usuários
- Definir tipos específicos de explicação para diferentes contextos
- Estabelecer regras de adaptação baseadas no perfil do usuário
- Manter tom técnico mas acessível

---

## Explanation Types

### 1. Conceitual
**Explica o "por quê" por trás dos conceitos**

```json
{
  "type": "CONCEITUAL",
  "purpose": "Explica fundamentos e abstrações",
  "when_to_use": "Gap é estrutural ou conceitual",
  "focus": "Compreensão profunda do conceito",
  "structure": {
    "opening": "Definição clara do conceito",
    "reasoning": "Por que o conceito existe",
    "principles": "Princípios fundamentais",
    "implications": "Consequências de não aplicar"
  }
}
```

**Exemplo:**
```
Programação assíncrona existe para evitar bloqueio de threads durante operações demoradas. 

O conceito fundamental é permitir que o programa continue executando outras tarefas enquanto aguarda operações como I/O de rede ou disco. 

Sem isso, cada operação demorada "congela" a aplicação, criando uma experiência ruim para o usuário e uso ineficiente de recursos do sistema.
```

### 2. Prática
**Mostra aplicação direta e implementação**

```json
{
  "type": "PRÁTICA",
  "purpose": "Demonstra implementação concreta",
  "when_to_use": "Erro é de implementação específica",
  "focus": "Como fazer corretamente",
  "structure": {
    "problem": "O que está sendo feito incorretamente",
    "solution": "Implementação correta",
    "example": "Código demonstrativo",
    "verification": "Como validar se está correto"
  }
}
```

**Exemplo:**
```
Você está chamando métodos async sem usar await, o que causa execução síncrona não intencional.

Correto:
```csharp
var result = await GetDataAsync();
```

Incorreto:
```csharp
var result = GetDataAsync().Result; // Bloqueia thread
```

Para verificar: o método deve ser marcado como async e usar await em todas as chamadas assíncronas.
```

### 3. Comparativa
**Contrasta abordagens diferentes**

```json
{
  "type": "COMPARATIVA",
  "purpose": "Mostra diferenças entre abordagens",
  "when_to_use": "Entre linguagens, padrões ou técnicas",
  "focus": "Vantagens e desvantagens de cada abordagem",
  "structure": {
    "context": "Situação onde comparação é relevante",
    "option_a": "Primeira abordagem com prós/contras",
    "option_b": "Segunda abordagem com prós/contras", 
    "recommendation": "Quando usar cada uma"
  }
}
```

**Exemplo:**
```
Para tratamento de erros em operações assíncronas, você pode usar:

**Try/Catch tradicional:**
- Vantagem: Sintaxe familiar
- Desvantagem: Pode mascarar erros específicos

**Result Pattern:**
- Vantagem: Erros explícitos no tipo de retorno
- Desvantagem: Mais código para casos simples

Use try/catch para erros inesperados e Result Pattern quando erros são parte do fluxo normal.
```

### 4. Diagnóstica
**Explica erro específico observado no código do usuário**

```json
{
  "type": "DIAGNÓSTICA",
  "purpose": "Analisa problema específico detectado",
  "when_to_use": "Sempre baseada em evidência observada",
  "focus": "O que foi detectado e por que é problemático",
  "structure": {
    "observation": "O que foi observado no código",
    "impact": "Qual o problema causado",
    "root_cause": "Por que aconteceu",
    "fix": "Como corrigir especificamente"
  }
}
```

**Exemplo:**
```
Detectei que você está usando .Result em 3 métodos async diferentes no seu código.

Isso causa deadlock potencial porque .Result bloqueia a thread atual esperando o resultado, mas o async/await precisa da mesma thread para continuar.

Isso acontece frequentemente quando se tenta "forçar" código assíncrono a ser síncrono.

Solução: substitua .Result por await e marque os métodos como async.
```

---

## Adaptation Rules

### Fatores de Adaptação

A explicação **DEVE** considerar:

**1. Histórico do Conceito**
```json
{
  "factor": "CONCEPT_HISTORY",
  "adaptation": {
    "first_encounter": "Explicação mais detalhada e fundamental",
    "repeated_struggle": "Foco em aspectos específicos problemáticos",
    "recent_improvement": "Reforço positivo e próximos passos",
    "mastery_achieved": "Explicações mais avançadas e nuances"
  }
}
```

**2. Linguagem Mais Usada**
```json
{
  "factor": "PRIMARY_LANGUAGE",
  "adaptation": {
    "examples": "Usar sintaxe da linguagem principal",
    "analogies": "Referenciar conceitos familiares da linguagem",
    "terminology": "Usar terminologia específica da linguagem",
    "ecosystem": "Mencionar ferramentas/frameworks relevantes"
  }
}
```

**3. Reincidência do Gap**
```json
{
  "factor": "GAP_RECURRENCE",
  "adaptation": {
    "first_occurrence": "Explicação completa e contextual",
    "second_occurrence": "Foco em aspectos não compreendidos",
    "multiple_recurrences": "Abordagem diferente, mais prática",
    "chronic_pattern": "Quebrar em conceitos menores"
  }
}
```

**4. Tempo Médio de Resolução**
```json
{
  "factor": "RESOLUTION_TIME",
  "adaptation": {
    "quick_learner": "Explicações mais concisas e diretas",
    "average_pace": "Explicações balanceadas com exemplos",
    "needs_time": "Explicações mais detalhadas e graduais",
    "struggling": "Múltiplas perspectivas e analogias"
  }
}
```

### Adaptation Algorithm

```python
def adapt_explanation(base_explanation, user_context):
    adaptation_factors = {
        'concept_familiarity': user_context.concept_history,
        'primary_language': user_context.most_used_language,
        'recurrence_level': user_context.gap_recurrence,
        'learning_pace': user_context.avg_resolution_time
    }
    
    # Adjust depth based on familiarity
    if adaptation_factors['concept_familiarity'] == 'first_encounter':
        explanation = add_foundational_context(base_explanation)
    elif adaptation_factors['recurrence_level'] > 2:
        explanation = focus_on_specific_issues(base_explanation)
    
    # Adapt examples to primary language
    explanation = adapt_code_examples(
        explanation, 
        adaptation_factors['primary_language']
    )
    
    # Adjust complexity based on learning pace
    if adaptation_factors['learning_pace'] == 'needs_time':
        explanation = break_into_smaller_concepts(explanation)
    
    return explanation
```

---

## Prohibited Practices

### ❌ Nunca Fazer

**1. Assumir Conhecimento Prévio**
```
❌ "Como você já sabe sobre async/await..."
❌ "Obviamente, isso causa deadlock..."
❌ "É claro que você deve usar..."

✅ "Async/await é um padrão para..."
✅ "Isso pode causar deadlock porque..."
✅ "Uma abordagem eficaz é..."
```

**2. Infantilizar**
```
❌ "Vamos aprender sobre variáveis como se fossem caixinhas..."
❌ "Pense no computador como um amiguinho..."
❌ "Isso é super fácil, qualquer um consegue..."

✅ "Variáveis armazenam valores que podem mudar..."
✅ "O sistema gerencia memória através de..."
✅ "Este conceito requer prática para dominar..."
```

**3. Exagerar Complexidade**
```
❌ "Este é um conceito extremamente complexo que requer anos..."
❌ "Apenas desenvolvedores sênior conseguem entender..."
❌ "Isso envolve teoria computacional avançada..."

✅ "Este conceito tem algumas nuances importantes..."
✅ "Com prática, você conseguirá aplicar isso..."
✅ "Vamos focar nos aspectos práticos primeiro..."
```

---

## Tone Guidelines

### Características do Tom

**1. Técnico, mas Humano**
```json
{
  "characteristic": "TECHNICAL_BUT_HUMAN",
  "implementation": {
    "precision": "Usar terminologia técnica correta",
    "accessibility": "Explicar termos quando necessário",
    "empathy": "Reconhecer dificuldades comuns",
    "encouragement": "Focar em progresso e aprendizado"
  }
}
```

**Exemplo:**
```
✅ "Async/await pode ser confuso no início. O importante é entender que await 'pausa' a execução do método até a operação assíncrona completar, sem bloquear a thread."

❌ "Async/await é trivial. Você simplesmente usa await antes de chamadas assíncronas."
```

**2. Preciso, sem Jargão Gratuito**
```json
{
  "characteristic": "PRECISE_WITHOUT_JARGON",
  "implementation": {
    "clarity": "Usar termos técnicos quando necessários",
    "simplicity": "Evitar jargão desnecessário",
    "definition": "Definir termos técnicos quando introduzidos",
    "context": "Explicar por que o termo é importante"
  }
}
```

**Exemplo:**
```
✅ "Race condition ocorre quando múltiplas threads acessam dados compartilhados simultaneamente, causando resultados imprevisíveis."

❌ "Você tem um race condition no seu código devido à concorrência não sincronizada entre threads competindo por recursos compartilhados."
```

**3. Explicativo, não Julgador**
```json
{
  "characteristic": "EXPLANATORY_NOT_JUDGMENTAL",
  "implementation": {
    "neutrality": "Focar no código, não na pessoa",
    "constructiveness": "Sempre oferecer soluções",
    "understanding": "Explicar por que erros acontecem",
    "growth_mindset": "Tratar erros como oportunidades"
  }
}
```

**Exemplo:**
```
✅ "Este padrão pode causar vazamento de memória. Vamos ver como usar 'using' para garantir que recursos sejam liberados automaticamente."

❌ "Você está vazando memória aqui. Isso é um erro básico que todo desenvolvedor deveria evitar."
```

---

## Template Structure

### Standard Explanation Template

```markdown
## [Tipo de Explicação]: [Conceito]

### Contexto
[Baseado na análise do seu código / Considerando seu histórico com este conceito]

### O Problema/Conceito
[Explicação clara do que foi observado ou do conceito em questão]

### Por Que Isso Importa
[Impacto técnico e razões para abordar]

### Como Resolver/Aplicar
[Solução específica ou aplicação prática]

### Exemplo Prático
```[linguagem]
// Código demonstrativo adaptado ao contexto do usuário
```

### Próximos Passos
[Sugestões para prática ou aprofundamento]
```

### Explanation Metadata

```json
{
  "explanation_metadata": {
    "type": "CONCEITUAL|PRÁTICA|COMPARATIVA|DIAGNÓSTICA",
    "target_concepts": ["ASYNC_FLOW", "ERROR_HANDLING"],
    "user_level": "BEGINNER|INTERMEDIATE|ADVANCED",
    "adaptation_factors": {
      "concept_familiarity": "first_encounter",
      "primary_language": "csharp",
      "recurrence_level": 1,
      "learning_pace": "average"
    },
    "source_chunks": ["chunk_001", "chunk_002"],
    "generated_at": "2024-02-10T14:30:00Z"
  }
}
```

---

## Quality Validation

### Explanation Quality Checklist

**Content Quality:**
- [ ] Baseado em chunks recuperados via RAG
- [ ] Adaptado ao perfil do usuário
- [ ] Tipo de explicação apropriado ao contexto
- [ ] Tom consistente com guidelines

**Technical Accuracy:**
- [ ] Terminologia técnica correta
- [ ] Exemplos de código funcionais
- [ ] Referências a fontes confiáveis
- [ ] Sem contradições internas

**User Experience:**
- [ ] Linguagem apropriada ao nível do usuário
- [ ] Exemplos na linguagem preferida
- [ ] Estrutura clara e lógica
- [ ] Próximos passos acionáveis

### Automated Quality Checks

```python
class ExplanationQualityValidator:
    def validate_explanation(self, explanation, context):
        checks = {
            'tone_consistency': self.check_tone(explanation),
            'technical_accuracy': self.check_accuracy(explanation, context),
            'user_adaptation': self.check_adaptation(explanation, context.user_profile),
            'source_grounding': self.check_rag_grounding(explanation, context.chunks)
        }
        
        return all(checks.values()), checks
```

Este documento garante que todas as explicações do MangaSensei sejam consistentes, adaptadas e tecnicamente precisas.