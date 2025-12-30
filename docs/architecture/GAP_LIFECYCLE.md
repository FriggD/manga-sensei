# MangaSensei — Gap Lifecycle

Este documento define o ciclo de vida formal de um gap de conhecimento no MangaSensei.

**Princípio fundamental:** O sistema deve distinguir entre erro ocasional e lacuna estrutural de conhecimento.

---

## Purpose

- Definir o ciclo de vida formal de um gap de conhecimento
- Evitar confusão entre erros ocasionais e lacunas estruturais
- Estabelecer critérios objetivos para transições de estado
- Garantir que gaps sejam tratados de forma consistente e auditável

---

## Gap States

### DETECTED
**Primeira ocorrência observada**

```json
{
  "state": "DETECTED",
  "criteria": {
    "evidence_count": 1,
    "confidence": "0.3-0.5",
    "severity": "LOW",
    "time_window": "single session"
  },
  "actions": {
    "generate_kata": false,
    "monitor": true,
    "collect_evidence": true
  }
}
```

**Características:**
- Primeira evidência de possível gap
- Severidade automaticamente baixa
- Não gera exercícios ainda
- Sistema coleta mais evidências

**Duração máxima:** 30 dias sem confirmação → descartado

### CONFIRMED
**Ocorrência recorrente identificada**

```json
{
  "state": "CONFIRMED",
  "criteria": {
    "evidence_count": "≥ 2 (mesmo contexto) ou ≥ 3 (contextos diferentes)",
    "confidence": "0.5-0.7",
    "pattern_consistency": "> 0.6",
    "time_span": "≥ 7 dias entre evidências"
  },
  "actions": {
    "generate_kata": false,
    "priority_monitoring": true,
    "severity_calculation": true
  }
}
```

**Características:**
- Mesmo conceito, contextos similares ou diferentes
- Padrão consistente identificado
- Cálculo de severidade ativado
- Ainda não gera exercícios

**Transições:**
- → ACTIVE: Confidence ≥ 0.7 e severity ≥ MEDIUM
- → DETECTED: Sem novas evidências por 45 dias

### ACTIVE
**Impacta qualidade do código**

```json
{
  "state": "ACTIVE",
  "criteria": {
    "confidence": "≥ 0.7",
    "severity": "MEDIUM ou HIGH",
    "evidence_count": "≥ 3",
    "impact_score": "> 0.5"
  },
  "actions": {
    "generate_kata": true,
    "priority": "calculated based on severity",
    "user_notification": true,
    "progress_tracking": true
  }
}
```

**Características:**
- Gera katas direcionados
- Prioridade baseada em severidade
- Usuário é notificado
- Progresso é acompanhado ativamente

**Métricas monitoradas:**
- Taxa de resolução de exercícios relacionados
- Tempo médio de resolução
- Recorrência de evidências similares
- Melhoria na qualidade do código

### IMPROVING
**Ocorrências diminuem, correções mais rápidas**

```json
{
  "state": "IMPROVING",
  "criteria": {
    "evidence_trend": "decreasing",
    "correction_speed": "improving",
    "exercise_success_rate": "> 0.7",
    "time_between_occurrences": "increasing"
  },
  "actions": {
    "generate_kata": "reduced frequency",
    "monitor_regression": true,
    "positive_feedback": true
  }
}
```

**Características:**
- Evidências diminuem em frequência
- Correções ficam mais rápidas
- Exercícios ainda gerados, mas menos frequentes
- Monitoramento de possível regressão

**Critérios de entrada:**
- Redução de 30% na frequência de evidências
- Melhoria de 25% no tempo de correção
- Taxa de sucesso em exercícios > 70%

### RESOLVED
**Evidência consistente de domínio**

```json
{
  "state": "RESOLVED",
  "criteria": {
    "no_evidence_period": "60-120 dias (baseado em severidade)",
    "exercise_mastery": "≥ 85% success rate",
    "concept_application": "demonstrated in new contexts",
    "confidence_decay": "< 0.4"
  },
  "actions": {
    "generate_kata": false,
    "historical_tracking": true,
    "passive_monitoring": true,
    "success_notification": true
  }
}
```

**Características:**
- Mantido apenas como histórico
- Monitoramento passivo por 180 dias
- Usuário recebe notificação de sucesso
- Pode ser reativado se necessário

**Critérios por severidade:**
- HIGH: 120 dias sem evidência
- MEDIUM: 90 dias sem evidência  
- LOW: 60 dias sem evidência

### REOPENED
**Reaparece após período de estabilidade**

```json
{
  "state": "REOPENED",
  "criteria": {
    "previous_state": "RESOLVED",
    "new_evidence": "similar pattern detected",
    "stability_period": "< 180 dias desde resolução",
    "confidence": "≥ 0.6"
  },
  "actions": {
    "priority_boost": true,
    "root_cause_analysis": true,
    "enhanced_monitoring": true
  }
}
```

**Características:**
- Prioridade aumentada (gap regressivo)
- Análise de causa raiz ativada
- Monitoramento aprimorado
- Pode indicar gap mais profundo

---

## State Transition Rules

### Transition Matrix

```
DETECTED → CONFIRMED: ≥ 2 evidências + padrão consistente
DETECTED → [EXPIRED]: 30 dias sem confirmação

CONFIRMED → ACTIVE: confidence ≥ 0.7 + severity ≥ MEDIUM
CONFIRMED → DETECTED: 45 dias sem novas evidências

ACTIVE → IMPROVING: tendência de melhoria + success rate > 0.7
ACTIVE → CONFIRMED: confidence < 0.7 por > 30 dias

IMPROVING → RESOLVED: critérios de resolução atendidos
IMPROVING → ACTIVE: regressão detectada

RESOLVED → REOPENED: nova evidência similar
RESOLVED → [ARCHIVED]: 1 ano sem reativação

REOPENED → ACTIVE: confirmação do padrão
REOPENED → RESOLVED: falso positivo identificado
```

### Automatic Transitions

**Diárias:**
- Verificação de critérios de expiração
- Cálculo de tendências de melhoria
- Detecção de regressões

**Semanais:**
- Avaliação de transições IMPROVING → RESOLVED
- Análise de gaps REOPENED
- Limpeza de gaps expirados

---

## Severity Calculation

### Fatores de Severidade

```javascript
severity_score = (
  frequency_factor * 0.3 +
  impact_factor * 0.25 +
  correction_time_factor * 0.2 +
  dependency_factor * 0.15 +
  context_spread_factor * 0.1
)
```

### Frequency Factor
```
frequency_factor = min(1.0, occurrences_per_week / 3.0)
```

### Impact Factor
```javascript
impact_factor = {
  SECURITY_RISK: 1.0,
  PERFORMANCE_ISSUE: 0.8,
  MAINTAINABILITY: 0.6,
  READABILITY: 0.4,
  STYLE: 0.2
}[gap_category]
```

### Correction Time Factor
```
correction_time_factor = min(1.0, avg_correction_time_hours / 24.0)
```

### Dependency Factor
```
dependency_factor = min(1.0, dependent_gaps_count / 5.0)
```

### Context Spread Factor
```
context_spread_factor = min(1.0, unique_contexts / 10.0)
```

### Severity Levels
- **HIGH (0.8-1.0)**: Impacto crítico, correção urgente
- **MEDIUM (0.5-0.8)**: Impacto significativo, correção importante
- **LOW (0.2-0.5)**: Impacto menor, melhoria desejável

---

## Resolution Criteria

### Critérios Obrigatórios

Um gap só é considerado resolvido se **TODOS** os critérios forem atendidos:

**1. Múltiplos Contextos**
- Demonstração de domínio em ≥ 3 contextos diferentes
- Aplicação correta em cenários variados
- Transferência de conhecimento evidenciada

**2. Sem Assistência Direta**
- Resolução de exercícios sem hints
- Aplicação espontânea em código novo
- Correção proativa de problemas similares

**3. Intervalo Temporal Suficiente**
- Período mínimo baseado na severidade original
- Consistência ao longo do tempo
- Ausência de regressões

**4. Qualidade da Resolução**
- Taxa de sucesso ≥ 85% em exercícios relacionados
- Tempo de resolução dentro do esperado
- Qualidade do código demonstrada

### Critérios Adicionais por Tipo

**LANGUAGE_FEATURE:**
- Uso correto em ≥ 5 situações diferentes
- Compreensão de edge cases
- Aplicação de boas práticas relacionadas

**ERROR_HANDLING:**
- Tratamento apropriado de diferentes tipos de erro
- Estratégias de recovery implementadas
- Prevenção proativa de problemas

**CODE_STRUCTURE:**
- Refatoração bem-sucedida de código existente
- Aplicação consistente de princípios
- Melhoria mensurável na qualidade

---

## Explicit Rules

### Regra 1: Persistência Temporal
**Gap não desaparece instantaneamente**
- Mínimo 7 dias entre detecção e possível resolução
- Período de observação obrigatório
- Validação de consistência temporal

### Regra 2: Reversibilidade
**Gap resolvido pode reaparecer**
- Estado RESOLVED não é final
- Monitoramento passivo por 180 dias
- Reativação automática se necessário

### Regra 3: Threshold de Criação
**Um erro isolado não cria gap**
- Mínimo 2 evidências para CONFIRMED
- Padrão consistente obrigatório
- Filtros anti-ruído aplicados

### Regra 4: Auditabilidade
**Todas as transições são rastreadas**
- Log completo de mudanças de estado
- Evidências que motivaram transições
- Timestamps precisos para análise

### Regra 5: Degradação Graceful
**Sistema prefere subestimar a superestimar**
- Em caso de dúvida, manter estado anterior
- Critérios conservadores para transições
- Validação humana em casos ambíguos

---

## Monitoring and Metrics

### Gap Lifecycle Metrics

```json
{
  "lifecycle_metrics": {
    "avg_time_to_confirmation": "14 days",
    "avg_time_to_resolution": "45 days",
    "resolution_success_rate": "78%",
    "reopening_rate": "12%",
    "false_positive_rate": "8%"
  }
}
```

### Quality Indicators

```json
{
  "quality_indicators": {
    "premature_resolution_rate": "< 5%",
    "missed_gap_rate": "< 10%",
    "user_satisfaction_with_gaps": "> 75%",
    "exercise_relevance_score": "> 0.8"
  }
}
```

### Alertas de Qualidade

- **Alta taxa de reopening** (> 20%): Critérios de resolução muito lenientes
- **Baixa taxa de resolução** (< 60%): Critérios muito rigorosos
- **Muitos gaps DETECTED** (> 50% do total): Thresholds de confirmação inadequados

Este documento define o ciclo de vida formal dos gaps, garantindo distinção clara entre erros ocasionais e lacunas estruturais de conhecimento.