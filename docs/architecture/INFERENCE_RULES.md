# MangaSensei — Inference Rules (v0)

Este documento define as **regras determinísticas iniciais** para inferência de Gaps a partir de Evidências.

Estas regras são:
- explícitas
- versionadas
- revisáveis

Elas não pretendem ser perfeitas, apenas auditáveis.

---

## Regra 1 — Ocorrência mínima

Um Gap **não pode ser inferido** com menos de:
- 2 evidências similares no mesmo contexto (mesmo arquivo/classe)
  **E** pelo menos uma evidência com confiança ≥ 0.7
  **OU**
- 3 evidências similares em contextos distintos (arquivos/classes diferentes)
  **E** confiança média das evidências ≥ 0.6

**Similaridade de evidências:**
- Mesmo tipo de evidência
- Mesma linguagem
- Padrão técnico relacionado (definido por heurísticas específicas)

---

## Regra 2 — Evidência isolada

Evidências únicas:
- não geram Gap
- podem ser armazenadas para análise futura
- não disparam exercícios

---

## Regra 3 — Confiança inicial

A confiança inicial de um Gap é calculada a partir de:

```
confidence_inicial = min(0.95, (
  (confidence_media_evidencias * 0.5) +
  (min(num_ocorrencias / 5, 1.0) * 0.3) +
  (dispersao_temporal_factor * 0.2)
))
```

**Onde:**
- `confidence_media_evidencias`: média das confianças das evidências
- `num_ocorrencias`: número total de evidências
- `dispersao_temporal_factor`: 
  - 1.0 se evidências em ≥ 3 sessões diferentes
  - 0.8 se evidências em 2 sessões diferentes
  - 0.6 se evidências na mesma sessão

**Restrições:**
- Confiança nunca inicia em 1.0
- Confiança mínima para criar Gap: 0.6
- Confiança mínima para gerar exercício: 0.7

---

## Regra 4 — Ajuste de confiança

**Aumento de confiança:**
- Nova evidência similar: +0.1 * confidence_evidencia
- Evidência em novo contexto: +0.15 * confidence_evidencia
- Máximo absoluto: 0.95

**Redução de confiança:**
- Correção explícita (exercício resolvido): -0.2
- Decay temporal (sem recorrência):
  - 30 dias: -0.05
  - 60 dias: -0.10
  - 90 dias: -0.15
- Evidência contraditória: -0.3 * confidence_evidencia_contradictoria

**Limites:**
- Confiança < 0.6: Gap passa para MITIGATED
- Confiança < 0.4: Gap passa para RESOLVED
- Confiança < 0.7: Não gera novos exercícios

---

## Regra 5 — Severidade

Severidade é calculada baseada no impacto técnico local:

**HIGH (0.8-1.0):**
- Problemas de segurança ou performance críticos
- Vazamentos de recursos
- Lógica incorreta que pode causar falhas

**MEDIUM (0.5-0.7):**
- Problemas de manutenção ou legibilidade
- Uso subotimizado de recursos da linguagem
- Estruturas que dificultam evolução do código

**LOW (0.2-0.4):**
- Questões de estilo ou convenção
- Oportunidades de otimização menores
- Melhorias de expressividade

**Cálculo:**
- Baseado no tipo de evidência e contexto
- Independente da confiança
- Usado apenas para priorização de exercícios
- Pode ser ajustado por feedback do usuário

---

## Regra 6 — Conflito de interpretação

Se evidências suportarem interpretações conflitantes:

**Critérios de conflito:**
- Evidências do mesmo tipo apontam para gaps diferentes
- Evidências contraditórias no mesmo contexto
- Confiança similar (± 0.2) entre interpretações conflitantes

**Ações:**
- O Gap **não é inferido**
- O caso é marcado como ambíguo
- Evidências são mantidas para análise futura
- Sistema aguarda evidências adicionais para desempate
- Log de auditoria registra o conflito para revisão

---

## Regra 7 — Resolução de Gap

Um Gap pode ser marcado como resolvido quando:

**Critérios automáticos:**
- Evidências deixam de ocorrer por período significativo:
  - HIGH severity: 60 dias sem recorrência
  - MEDIUM severity: 90 dias sem recorrência
  - LOW severity: 120 dias sem recorrência
- Exercícios relacionados são resolvidos com sucesso recorrente:
  - ≥ 3 exercícios do mesmo tipo resolvidos
  - Taxa de sucesso ≥ 80% nos últimos 5 exercícios
  - Sem evidência similar nos últimos 30 dias

**Critérios manuais:**
- Usuário marca explicitamente como resolvido
- Revisão técnica invalida o Gap
- Mudança nas regras de inferência torna o Gap obsoleto

**Pós-resolução:**
- Gaps resolvidos permanecem no histórico (auditabilidade)
- Monitoramento passivo por 180 dias
- Reativação automática se novas evidências similares aparecerem

---

## Limite intencional

Na dúvida entre:
- inferir um Gap
- ou aguardar mais evidência

o sistema deve **aguardar**.

**Critérios de dúvida:**
- Confiança calculada entre 0.55-0.65
- Evidências ambíguas ou contraditórias
- Menos de 3 evidências em contextos diferentes
- Padrão pode ser estilo pessoal válido

**Ações em caso de dúvida:**
- Não criar Gap
- Manter evidências para análise futura
- Solicitar mais código representativo
- Registrar incerteza para auditoria

---

## Versionamento e Auditoria

**Versionamento de regras:**
- Cada mudança nas regras gera nova versão
- Gaps existentes mantêm referência à versão das regras usadas
- Migração de Gaps entre versões deve ser explícita

**Auditoria:**
- Toda inferência deve ser rastreada
- Logs incluem: evidências usadas, cálculos, decisões
- Possível replay de inferências com regras diferentes
- Métricas de qualidade das inferências coletadas continuamente

Estas regras definem a base lógica do sistema.
Qualquer uso de IA deve respeitá-las, não substituí-las.
