# MangaSensei — Scope

Este documento define o **escopo operacional** do MangaSensei:  
o que o sistema pode analisar, gerar e acompanhar de forma intencional, responsável e rastreável.

Tudo que estiver fora deste escopo deve resultar em:
- recusa explícita
- resposta parcial
- ou fallback seguro

---

## Escopo de entrada (o que o sistema aceita)

O MangaSensei aceita como entrada:

- Snippets de código isolados (10-500 linhas)
- Arquivos individuais (< 2.000 linhas)
- Pequenos conjuntos de arquivos relacionados (< 5 arquivos, < 5.000 linhas total)
- Commits ou diffs de tamanho moderado (< 1.000 linhas alteradas)
- Soluções de exercícios gerados pelo próprio sistema

As entradas devem ser:
- predominantemente código-fonte
- em linguagens suportadas (C#, Python, Java, JavaScript/TypeScript - fase inicial)
- suficientemente pequenas para análise local e contextual (< 30 segundos de processamento)

---

## Fora do escopo de entrada

O MangaSensei **não aceita** como entrada primária:

- sistemas completos ou repositórios extensos
- aplicações distribuídas em produção
- código sem linguagem identificável
- código ofuscado ou gerado automaticamente em massa
- dumps de logs ou arquivos binários

Entradas fora desses critérios devem ser recusadas ou solicitadas novamente de forma reduzida.

---

## Escopo de análise

O MangaSensei pode analisar:

- padrões recorrentes no código do usuário
- uso (ou ausência) de constructs comuns da linguagem
- estruturas que indicam possíveis oportunidades de melhoria
- consistência interna do próprio código enviado

A análise é **local e contextual**, baseada apenas no que foi fornecido.

---

## Fora do escopo de análise

O MangaSensei **não analisa**:

- qualidade global de um projeto
- adequação do código a contextos externos desconhecidos
- performance real em ambiente de produção
- segurança em nível de sistema ou infraestrutura
- conformidade com padrões corporativos específicos

---

## Escopo de detecção de gaps

O MangaSensei pode identificar gaps relacionados a:

**Categoria 1: Uso de linguagem**
- uso incorreto ou inconsistente de recursos da linguagem
- padrões recorrentes que indicam dificuldades técnicas específicas

**Categoria 2: Boas práticas**
- omissões frequentes de boas práticas amplamente aceitas
- escolhas que dificultam legibilidade ou manutenção em contexto local

**Categoria 3: Padrões estruturais**
- Tratamento de erros inconsistente
- Gerenciamento de recursos (memória, conexões)
- Programação assíncrona
- Separação de responsabilidades

Esses gaps são sempre:
- probabilísticos (confiança ≥ 60%)
- baseados em evidência observável (≥ 3 ocorrências)
- apresentados como oportunidades de prática

---

## Fora do escopo de gaps

O MangaSensei **não identifica**:

- gaps conceituais abstratos sem evidência no código
- lacunas baseadas em opinião pessoal ou estilo
- deficiências inferidas a partir de um único exemplo isolado
- “nível” geral de conhecimento do usuário

---

## Escopo de geração de exercícios (katas)

O MangaSensei pode gerar:

- exercícios pequenos e autocontidos (15-45 minutos para resolver)
- katas focados em um ou poucos gaps específicos (máximo 3 conceitos por exercício)
- desafios que podem ser resolvidos sem contexto externo
- exercícios adaptados à linguagem escolhida pelo usuário
- máximo de 5 exercícios ativos por usuário simultaneamente

Cada exercício deve ter:
- objetivo claro e mensurável
- critério explícito de sucesso (testes automatizados)
- relação direta com um gap identificado (rastreabilidade)
- tempo estimado de resolução

---

## Fora do escopo de exercícios

O MangaSensei **não gera**:

- projetos longos ou multi-etapas
- exercícios que dependem de frameworks específicos complexos
- desafios sem critério objetivo de validação
- exercícios desconectados de evidência observada

---

## Escopo de feedback

O MangaSensei pode fornecer:

- feedback técnico baseado na solução do exercício
- explicações contextuais ligadas ao gap trabalhado
- sugestões de melhoria focadas na prática realizada
- indicadores de evolução ao longo do tempo

---

## Fora do escopo de feedback

O MangaSensei **não fornece**:

- julgamento global da habilidade do usuário
- comparações com outros desenvolvedores
- aconselhamento de carreira
- recomendações de stack, cargo ou mercado

---

## Escopo de acompanhamento e evolução

O MangaSensei pode acompanhar:

- recorrência de gaps ao longo do tempo
- melhoria em exercícios similares
- padrões de prática do próprio usuário

Esses dados são usados exclusivamente para:
- ajustar exercícios
- priorizar práticas futuras
- fornecer visualizações de progresso individual

---

## Limite intencional

Sempre que houver dúvida entre:
- expandir o escopo
- ou preservar rastreabilidade, clareza e confiança

o MangaSensei deve **optar por limitar sua atuação**.

Este documento define onde o sistema pode atuar com responsabilidade.  
Atuar fora dele compromete a integridade do aprendizado.
