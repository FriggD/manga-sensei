# MangaSensei — Domain: Gap

Este documento define formalmente o conceito de **Gap** no domínio do MangaSensei.

Um Gap representa uma **oportunidade recorrente de melhoria técnica**, inferida a partir de **evidências observáveis** no código fornecido pelo usuário.

Gaps não são verdades absolutas. São **hipóteses técnicas com grau de confiança explícito**.

---

## Definição de Gap

Um Gap é uma entidade de domínio que descreve:

- um padrão técnico recorrente
- observado no código do usuário
- que indica uma possível lacuna de prática ou domínio
- passível de ser trabalhada por meio de exercícios

Um Gap **só existe** se houver evidência suficiente para sustentá-lo.

---

## Tipos de Gap

Os gaps são classificados por tipo, entre eles:

- **Language Feature Usage**  
  Uso incorreto, incompleto ou inconsistente de recursos da linguagem  
  - async/await mal implementado ou inconsistente
  - Exceções genéricas em vez de específicas
  - Generics não utilizados quando apropriado
  - LINQ usado de forma ineficiente

- **Control Flow & Logic**  
  Estruturas de controle que indicam possíveis dificuldades lógicas  
  - Loops desnecessários ou ineficientes
  - Condições redundantes ou complexas demais
  - Early returns não utilizados
  - Switch/case sem default apropriado

- **Code Structure & Organization**  
  Organização que dificulta legibilidade ou manutenção local  
  - Funções > 50 linhas consistentemente
  - Responsabilidades misturadas (SRP violado)
  - Aninhamento > 4 níveis frequente
  - Nomenclatura inconsistente

- **Error Handling**  
  Tratamento ausente ou inconsistente de erros esperados
  - Try/catch ausente em operações de risco
  - Exceções engolidas sem tratamento
  - Validação de entrada ausente
  - Recursos não liberados adequadamente

- **Data Handling**  
  Uso inadequado de estruturas de dados para o problema apresentado
  - Tipos primitivos em vez de objetos de domínio
  - Coleções inadequadas para o caso de uso
  - Serialização/deserialização manual desnecessária
  - Imutabilidade não considerada quando apropriada

A lista de tipos é extensível, mas deve ser versionada e documentada.

---

## Atributos essenciais do Gap

Todo Gap deve possuir, no mínimo:

- `id` — identificador único (UUID v4)
- `type` — tipo do gap (enum versionado)
- `language` — linguagem associada (ISO code)
- `evidence[]` — lista de evidências que o sustentam (mín. 2)
- `confidence` — grau de confiança (0.6-1.0, nunca inicia em 1.0)
- `recurrence` — número de ocorrências observadas (≥ 2)
- `severity` — impacto técnico local estimado (LOW|MEDIUM|HIGH)
- `first_seen` — data da primeira detecção (ISO 8601)
- `last_seen` — data da detecção mais recente (ISO 8601)
- `status` — ativo, mitigado ou resolvido (enum)
- `priority` — prioridade para geração de exercícios (1-5)
- `context` — contexto adicional relevante (opcional)
- `resolution_criteria` — critérios para considerar resolvido

**Cálculo de prioridade:**
```
prioridade = (confidence * 0.4) + (recurrence * 0.3) + (severity_weight * 0.3)
severity_weight: LOW=0.3, MEDIUM=0.6, HIGH=1.0
```

---

## Invariantes do Gap

- Um Gap **não pode existir sem evidência** (≥ 2 evidências)
- Um Gap **não pode ser inferido a partir de uma única ocorrência isolada**
- Um Gap **não representa julgamento global de habilidade**
- Um Gap pode **reduzir sua confiança ao longo do tempo** (decay de 5% por mês sem recorrência)
- Um Gap pode ser marcado como resolvido, mas não apagado (auditabilidade)
- Um Gap com confiança < 0.6 não deve gerar exercícios
- Um Gap deve ter pelo menos uma evidência com confiança ≥ 0.7
- Um Gap não pode ter prioridade > 5 ou < 1

---

## Estados e Transições

**Estados possíveis:**
- `ACTIVE`: Gap ativo, pode gerar exercícios
- `MITIGATED`: Gap com confiança reduzida, monitoramento passivo
- `RESOLVED`: Gap considerado resolvido, mantido para histórico
- `DEPRECATED`: Gap invalidado por mudanças nas regras de inferência

**Transições:**
- ACTIVE → MITIGATED: confiança < 0.7 por > 30 dias
- ACTIVE → RESOLVED: critérios de resolução atendidos
- MITIGATED → ACTIVE: nova evidência aumenta confiança > 0.7
- MITIGATED → RESOLVED: sem recorrência por > 90 dias
- * → DEPRECATED: mudança nas regras de inferência

---

## Ciclo de vida do Gap

1. Evidências são coletadas
2. Regras de inferência são aplicadas
3. Gap é criado com confiança inicial
4. Novas evidências ajustam o Gap
5. Gap pode ser mitigado ou resolvido

---

## Princípio fundamental

O Gap existe para **orientar prática**, não para rotular o desenvolvedor.

Se um Gap não puder ser trabalhado por meio de exercício, ele não pertence a este domínio.
