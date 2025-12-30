# MangaSensei — User Profile

Este documento define o modelo canônico do desenvolvedor dentro do MangaSensei.

O perfil representa o **estado técnico-cognitivo** do usuário ao longo do tempo, baseado exclusivamente em evidências observáveis.

---

## Purpose

- Definir o modelo canônico do desenvolvedor dentro do MangaSensei
- Representar o estado técnico-cognitivo do usuário ao longo do tempo
- Fornecer base para personalização de exercícios e feedback
- Permitir acompanhamento de evolução técnica mensurável

---

## Core Principles

- **O perfil é inferido, não declarado**  
  Nenhuma informação é aceita por autodeclaração do usuário

- **Todo dado deve ter origem rastreável**  
  Cada atributo do perfil deve referenciar evidências específicas

- **O perfil é evolutivo, nunca estático**  
  Todos os dados têm timestamp e podem ser atualizados

- **O sistema prefere ausência de dado a inferência frágil**  
  Melhor não ter informação do que ter informação incorreta

---

## Concept Mastery Map

Para cada conceito técnico identificado:

```json
{
  "concept_id": "uuid-v4",
  "name": "async_await_usage",
  "language": "csharp",
  "category": "LANGUAGE_FEATURE",
  "status": "learning|practicing|stable|unknown",
  "confidence": 0.75,
  "evidence_count": 8,
  "first_observed_at": "2024-01-15T10:30:00Z",
  "last_observed_at": "2024-02-10T14:20:00Z",
  "trend": "improving|stagnated|regressing",
  "trend_confidence": 0.68,
  "mastery_indicators": {
    "correct_usage_rate": 0.80,
    "complexity_handled": "intermediate",
    "consistency_score": 0.75,
    "improvement_velocity": 0.15
  }
}
```

### Status Definitions

**unknown (0.0-0.3 confidence)**
- Conceito não observado ou evidência insuficiente
- < 3 evidências relacionadas
- Nenhum exercício relacionado completado

**learning (0.3-0.6 confidence)**
- Conceito identificado mas uso inconsistente
- 3-7 evidências com padrões mistos
- Exercícios relacionados com taxa de sucesso < 60%

**practicing (0.6-0.8 confidence)**
- Uso correto na maioria dos casos
- ≥ 8 evidências com padrão consistente
- Taxa de sucesso em exercícios 60-85%

**stable (0.8-1.0 confidence)**
- Domínio consistente demonstrado
- ≥ 15 evidências positivas
- Taxa de sucesso em exercícios > 85%
- Sem gaps relacionados ativos há > 60 dias

### Trend Calculation

```
trend_score = (recent_performance - historical_performance) / time_window
trend = {
  improving: trend_score > 0.1,
  stagnated: -0.1 ≤ trend_score ≤ 0.1,
  regressing: trend_score < -0.1
}
```

---

## Gap History

Histórico completo de gaps detectados para o usuário:

```json
{
  "gap_id": "uuid-v4",
  "concept_id": "uuid-v4",
  "gap_type": "ERROR_HANDLING",
  "language": "csharp",
  "first_detected_at": "2024-01-15T10:30:00Z",
  "last_detected_at": "2024-02-05T16:45:00Z",
  "occurrence_count": 5,
  "current_severity": "MEDIUM",
  "status": "ACTIVE|MITIGATED|RESOLVED",
  "last_activity_at": "2024-02-10T09:15:00Z",
  "resolution_method": "EXERCISE_COMPLETION|NATURAL_IMPROVEMENT|MANUAL_OVERRIDE",
  "related_exercises": ["kata-uuid-1", "kata-uuid-2"],
  "evidence_timeline": [
    {
      "evidence_id": "uuid-v4",
      "detected_at": "2024-01-15T10:30:00Z",
      "confidence": 0.78
    }
  ]
}
```

### Gap Status Transitions

- **ACTIVE → MITIGATED**: Confidence < 0.7 por > 30 dias
- **ACTIVE → RESOLVED**: Critérios de resolução atendidos
- **MITIGATED → RESOLVED**: Sem recorrência por > 90 dias
- **RESOLVED → ACTIVE**: Nova evidência similar detectada

---

## Learning Signals

Métricas derivadas do comportamento do usuário:

```json
{
  "user_id": "uuid-v4",
  "calculated_at": "2024-02-10T12:00:00Z",
  "learning_metrics": {
    "avg_kata_completion_time": {
      "overall": "28.5 minutes",
      "by_difficulty": {
        "beginner": "15.2 minutes",
        "intermediate": "32.8 minutes", 
        "advanced": "48.1 minutes"
      },
      "trend": "improving"
    },
    "correction_rate_without_feedback": {
      "overall": 0.72,
      "by_concept": {
        "async_await": 0.85,
        "error_handling": 0.65,
        "data_structures": 0.78
      }
    },
    "recurrence_post_correction": {
      "overall": 0.23,
      "by_gap_type": {
        "ERROR_HANDLING": 0.18,
        "LANGUAGE_FEATURE": 0.28,
        "CODE_STRUCTURE": 0.21
      }
    },
    "challenge_abandonment_rate": {
      "overall": 0.15,
      "by_difficulty": {
        "beginner": 0.08,
        "intermediate": 0.18,
        "advanced": 0.25
      }
    }
  }
}
```

### Signal Calculations

**Tempo médio por kata:**
```
avg_time = sum(completion_times) / count(completed_katas)
// Excluindo outliers (> 2 desvios padrão)
```

**Taxa de correção sem feedback:**
```
correction_rate = successful_first_attempts / total_attempts
// Por conceito e período de 30 dias
```

**Reincidência pós-correção:**
```
recurrence_rate = gaps_reactivated / gaps_resolved
// Janela de 90 dias pós-resolução
```

**Abandono de desafios:**
```
abandonment_rate = katas_abandoned / katas_started
// Abandono = sem atividade por > 7 dias
```

---

## Profile Evolution Tracking

### Competency Progression

```json
{
  "language": "csharp",
  "competency_areas": {
    "language_features": {
      "current_level": "intermediate",
      "progression": [
        {"level": "beginner", "achieved_at": "2024-01-10T00:00:00Z"},
        {"level": "intermediate", "achieved_at": "2024-02-01T00:00:00Z"}
      ],
      "concepts_mastered": 12,
      "concepts_in_progress": 5,
      "next_milestone": "advanced",
      "estimated_time_to_milestone": "45-60 days"
    }
  }
}
```

### Learning Velocity

```json
{
  "velocity_metrics": {
    "concepts_per_month": 2.3,
    "gaps_resolved_per_month": 1.8,
    "exercise_completion_rate": 0.78,
    "knowledge_retention_rate": 0.85,
    "skill_transfer_rate": 0.62
  }
}
```

---

## Profile Confidence Levels

### Data Quality Indicators

```json
{
  "profile_confidence": {
    "overall": 0.73,
    "by_area": {
      "concept_mastery": 0.81,
      "gap_detection": 0.78,
      "learning_signals": 0.65,
      "progression_tracking": 0.70
    },
    "data_completeness": {
      "evidence_count": 156,
      "exercise_completions": 23,
      "analysis_sessions": 18,
      "time_span_days": 45
    }
  }
}
```

### Confidence Thresholds

- **High Confidence (0.8-1.0)**: ≥ 100 evidências, ≥ 20 exercícios, ≥ 30 dias
- **Medium Confidence (0.6-0.8)**: ≥ 50 evidências, ≥ 10 exercícios, ≥ 14 dias  
- **Low Confidence (0.3-0.6)**: ≥ 20 evidências, ≥ 5 exercícios, ≥ 7 dias
- **Insufficient Data (< 0.3)**: Dados insuficientes para inferências

---

## Privacy and Data Retention

### Data Lifecycle

- **Active Profile**: Dados atualizados continuamente
- **Dormant Profile**: Sem atividade por > 90 dias, dados preservados
- **Archived Profile**: Sem atividade por > 1 ano, dados anonimizados
- **Deleted Profile**: Solicitação explícita, dados removidos em 30 dias

### Anonymization Rules

- Remover identificadores pessoais
- Manter métricas agregadas para pesquisa
- Preservar padrões de aprendizado anonimizados
- Deletar código-fonte fornecido pelo usuário

---

## Profile API Contracts

### Profile Query

```json
{
  "user_id": "uuid-v4",
  "include": ["concept_mastery", "gap_history", "learning_signals"],
  "time_range": {
    "start": "2024-01-01T00:00:00Z",
    "end": "2024-02-10T23:59:59Z"
  },
  "confidence_threshold": 0.6
}
```

### Profile Update Events

```json
{
  "event_type": "CONCEPT_STATUS_CHANGED",
  "user_id": "uuid-v4",
  "concept_id": "uuid-v4",
  "previous_status": "learning",
  "new_status": "practicing",
  "trigger": "EXERCISE_COMPLETION",
  "evidence_id": "uuid-v4",
  "timestamp": "2024-02-10T14:30:00Z"
}
```

---

## Explicit Non-Goals

O perfil do usuário **explicitamente NÃO**:

- **Não inferir senioridade**  
  O sistema não classifica usuários como "júnior", "pleno", "sênior" ou qualquer rótulo de nível profissional

- **Não inferir nível profissional**  
  Não há tentativa de determinar capacidade para cargos, responsabilidades ou posições hierárquicas

- **Não comparar usuários entre si**  
  Perfis são individuais e não geram rankings, comparações ou métricas relativas entre usuários

- **Não prever carreira ou performance futura**  
  O sistema não faz projeções sobre trajetória profissional, potencial de crescimento ou adequação a funções

**Princípio fundamental:**  
O perfil existe exclusivamente para **personalizar o aprendizado técnico individual**, não para avaliar valor profissional ou capacidade comparativa.

Este documento define a estrutura canônica para representar o estado técnico do desenvolvedor de forma evolutiva e baseada em evidências.