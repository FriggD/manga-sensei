# MangaSensei — Quality Gates

Este documento define os critérios de qualidade e thresholds para validar a eficácia do sistema de detecção de gaps e geração de exercícios.

---

## Quality Gates para Evidências

### Critérios de Aceitação

**Precisão da Detecção:**
- Taxa de falsos positivos < 15%
- Taxa de falsos negativos < 20%
- Confiança média das evidências > 0.7

**Performance:**
- Tempo de análise < 30 segundos para 1000 linhas
- Uso de memória < 512MB por análise
- CPU usage < 80% durante análise

**Cobertura:**
- Suporte a pelo menos 4 linguagens principais
- Detecção de pelo menos 15 tipos de padrões diferentes
- Cobertura de casos edge < 5% de falhas

### Métricas de Monitoramento

```json
{
  "evidence_quality": {
    "confidence_distribution": {
      "high_confidence": "> 80%",  // evidências com confidence > 0.8
      "medium_confidence": "15-20%", // evidências com confidence 0.6-0.8
      "low_confidence": "< 5%"     // evidências com confidence < 0.6
    },
    "detection_accuracy": {
      "true_positives": "> 85%",
      "false_positives": "< 15%",
      "false_negatives": "< 20%"
    },
    "processing_metrics": {
      "avg_processing_time": "< 5s per 100 lines",
      "memory_usage": "< 512MB",
      "timeout_rate": "< 2%"
    }
  }
}
```

---

## Quality Gates para Gaps

### Critérios de Inferência

**Qualidade dos Gaps:**
- Confiança mínima: 0.6 para criação
- Confiança mínima: 0.7 para geração de exercícios
- Evidências mínimas: 2 (mesmo contexto) ou 3 (contextos diferentes)
- Taxa de resolução natural: 20-40% em 90 dias

**Relevância:**
- Gaps devem ser acionáveis (podem gerar exercícios)
- Gaps devem ser específicos (não genéricos demais)
- Gaps devem ser mensuráveis (critérios de resolução claros)

### Métricas de Validação

```json
{
  "gap_quality": {
    "inference_accuracy": {
      "user_agreement_rate": "> 70%",    // usuário concorda com gap detectado
      "exercise_completion_rate": "> 60%", // exercícios são completados
      "improvement_rate": "> 30%"        // melhoria observável após exercícios
    },
    "gap_lifecycle": {
      "avg_resolution_time": "60-120 days",
      "reactivation_rate": "< 10%",     // gaps resolvidos que reativam
      "false_resolution_rate": "< 15%"   // gaps marcados como resolvidos incorretamente
    }
  }
}
```

---

## Quality Gates para Exercícios (Katas)

### Critérios de Geração

**Qualidade dos Exercícios:**
- Exercícios devem ser solucionáveis em 15-45 minutos
- Taxa de conclusão > 60%
- Taxa de satisfação do usuário > 70%
- Cobertura do gap alvo > 80%

**Validação Técnica:**
- Testes automatizados devem cobrir casos principais e edge cases
- Código starter deve compilar sem erros
- Instruções devem ser claras e não ambíguas
- Critérios de sucesso devem ser objetivos

### Métricas de Eficácia

```json
{
  "kata_quality": {
    "completion_metrics": {
      "completion_rate": "> 60%",
      "avg_completion_time": "15-45 minutes",
      "retry_rate": "< 30%",
      "abandonment_rate": "< 25%"
    },
    "learning_effectiveness": {
      "skill_improvement": "> 30%",     // melhoria no gap específico
      "knowledge_retention": "> 70%",   // retenção após 30 dias
      "transfer_rate": "> 40%"          // aplicação em código real
    },
    "user_satisfaction": {
      "difficulty_appropriateness": "> 70%",
      "clarity_rating": "> 75%",
      "relevance_rating": "> 80%"
    }
  }
}
```

---

## Quality Gates para Sistema Geral

### Performance e Disponibilidade

**SLA Targets:**
- Uptime: 99.5%
- Response time: < 2 segundos para operações básicas
- Throughput: 100 análises simultâneas
- Error rate: < 1%

**Escalabilidade:**
- Suporte a 1000 usuários ativos simultâneos
- Crescimento linear de recursos com carga
- Degradação graceful sob alta carga
- Recovery time < 5 minutos após falhas

### Qualidade dos Dados

```json
{
  "data_quality": {
    "consistency": {
      "data_integrity": "100%",         // sem corrupção de dados
      "referential_integrity": "100%",  // relações consistentes
      "temporal_consistency": "> 99%"   // timestamps corretos
    },
    "completeness": {
      "required_fields": "100%",        // campos obrigatórios preenchidos
      "optional_fields": "> 80%",       // campos opcionais com dados úteis
      "missing_data_rate": "< 5%"       // dados faltantes
    },
    "accuracy": {
      "duplicate_rate": "< 1%",         // registros duplicados
      "invalid_data_rate": "< 2%",      // dados inválidos
      "outdated_data_rate": "< 10%"     // dados desatualizados
    }
  }
}
```

---

## Alertas e Monitoramento

### Alertas Críticos

**Imediatos (P0):**
- Taxa de erro > 5%
- Tempo de resposta > 60 segundos
- Uso de memória > 90%
- Falhas de segurança

**Urgentes (P1):**
- Taxa de falsos positivos > 20%
- Taxa de conclusão de exercícios < 40%
- Confiança média < 0.6
- Timeout rate > 5%

**Importantes (P2):**
- Satisfação do usuário < 60%
- Taxa de retenção < 50%
- Performance degradation > 20%
- Data quality issues

### Dashboards de Monitoramento

**Métricas em Tempo Real:**
- Análises ativas
- Taxa de sucesso por tipo de gap
- Performance por linguagem
- Distribuição de confiança

**Métricas Históricas:**
- Evolução da qualidade das detecções
- Tendências de uso por usuário
- Eficácia dos exercícios ao longo do tempo
- Padrões de melhoria dos usuários

---

## Processo de Revisão

### Revisão Contínua

**Diária:**
- Verificação de métricas de performance
- Análise de alertas e incidentes
- Revisão de feedback dos usuários

**Semanal:**
- Análise de tendências de qualidade
- Revisão de gaps mais comuns
- Avaliação de eficácia dos exercícios

**Mensal:**
- Revisão completa dos quality gates
- Ajuste de thresholds baseado em dados
- Planejamento de melhorias

### Critérios de Melhoria

**Quando ajustar thresholds:**
- Dados históricos mostram padrão consistente
- Feedback dos usuários indica problemas
- Mudanças na base de usuários
- Evolução das linguagens suportadas

Este documento deve ser revisado mensalmente e atualizado conforme a evolução do sistema.