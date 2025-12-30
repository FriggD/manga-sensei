# MangaSensei — Domain: Evidence

Este documento define o conceito de **Evidência**, base obrigatória para qualquer inferência de Gap.

Evidência representa um **fato observável**, extraído diretamente do código fornecido.

---

## Definição de Evidência

Uma Evidência é um registro estruturado que descreve:

- o que foi observado
- onde foi observado
- como foi observado
- com que grau de confiabilidade

Evidência **não contém interpretação pedagógica**.

---

## Tipos de Evidência

Evidências podem ser classificadas como:

- **Structural Pattern**  
  Padrões detectáveis via AST ou análise sintática
  - Métodos sem tratamento de exceção
  - Uso de tipos primitivos em vez de objetos de domínio
  - Aninhamento excessivo de estruturas de controle

- **Metric-Based**  
  Métricas objetivas com thresholds definidos
  - Tamanho de função > 50 linhas
  - Profundidade de aninhamento > 4 níveis
  - Complexidade ciclomática > 10

- **Repetition Pattern**  
  Repetição consistente de uma mesma estrutura ou erro
  - Mesmo padrão de código duplicado ≥ 3 vezes
  - Uso repetitivo de anti-patterns
  - Inconsistência em convenções de nomenclatura

- **Omission Pattern**  
  Ausência recorrente de uma prática esperada
  - Falta de validação de entrada em métodos públicos
  - Ausência de logging em operações críticas
  - Recursos não liberados (using statements, dispose)

Cada tipo deve definir claramente seu método de detecção e thresholds.

---

## Atributos essenciais da Evidência

Toda Evidência deve conter:

- `id` — identificador único (UUID v4)
- `type` — tipo da evidência (enum definido)
- `language` — linguagem do código (ISO code)
- `location` — arquivo, linha ou intervalo (estruturado)
- `description` — descrição técnica objetiva (< 200 chars)
- `confidence` — confiabilidade da detecção (0.0-1.0)
- `timestamp` — momento da observação (ISO 8601)
- `context` — contexto local relevante (opcional)
- `metadata` — dados específicos do detector (JSON)

**Estrutura de location:**
```json
{
  "file": "string|null",
  "startLine": "number",
  "endLine": "number",
  "startColumn": "number|null",
  "endColumn": "number|null"
}
```

**Níveis de confiança:**
- 0.9-1.0: Detecção sintática direta
- 0.7-0.9: Análise semântica com alta certeza
- 0.5-0.7: Inferência baseada em padrões
- 0.3-0.5: Heurística com incerteza
- < 0.3: Não deve gerar evidência

---

## Invariantes da Evidência

- Evidência deve ser **reproduzível** (mesmo código = mesma evidência)
- Evidência deve ser **serializável** (JSON válido)
- Evidência não expressa julgamento ou interpretação pedagógica
- Evidência não depende de contexto externo ao código analisado
- Evidência pode ser reavaliada ou invalidada por versões futuras
- Evidência com confiança < 0.3 não deve ser persistida
- Evidência deve incluir informação suficiente para auditoria

---

## Validação de Evidência

**Critérios obrigatórios:**
- Location deve apontar para código válido
- Description deve ser objetiva e técnica
- Confidence deve estar no range 0.3-1.0
- Type deve estar na lista de tipos suportados

**Critérios de qualidade:**
- Evidência deve ser específica o suficiente para gerar ação
- Evidência deve ser generalizada o suficiente para padrões
- Evidência não deve duplicar informação de outras evidências

---

## Relação com Gaps

- Um Gap é sustentado por uma ou mais Evidências
- Evidências podem sustentar múltiplos Gaps
- Evidências isoladas **não geram Gap automaticamente**

---

## Princípio fundamental

Se algo não pode ser apontado diretamente no código, não é evidência.

E sem evidência, não há Gap.
