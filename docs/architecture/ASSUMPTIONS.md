# MangaSensei — Assumptions

Este documento registra as **suposições fundamentais** sobre usuários, código, contexto e comportamento do sistema.

Essas suposições **não são garantias**.  
Elas existem para:
- orientar decisões iniciais
- tornar riscos visíveis
- permitir revisão explícita quando falharem

Se uma suposição se mostrar inválida, ela deve ser atualizada — não ignorada.

---

## Suposições sobre o usuário

- O usuário deseja melhorar sua prática de programação, não apenas obter respostas prontas.
- O usuário aceita feedback técnico apresentado como **hipótese fundamentada**, não como verdade absoluta.
- O usuário está disposto a praticar por meio de exercícios curtos e repetidos.
- O usuário entende que aprendizado envolve erro e iteração.
- O usuário fornece código representativo de seu estilo e prática real.

---

## Suposições sobre o código fornecido

- O código enviado reflete decisões reais do usuário, não exemplos artificiais extremos.
- O código é suficientemente pequeno para análise local e contextual (≤ 10.000 linhas por sessão).
- A linguagem do código pode ser identificada com alto grau de confiança (≥ 95% de certeza).
- O código não contém intencionalmente tentativas de enganar ou explorar o sistema.
- O código não contém vulnerabilidades que possam comprometer a segurança do sistema de análise.

---

## Suposições sobre gaps e aprendizado

- Gaps técnicos podem ser inferidos a partir de **padrões recorrentes** (≥ 3 ocorrências), não de ocorrências isoladas.
- Melhorias práticas são mais eficazes quando trabalhadas de forma incremental.
- Exercícios direcionados são mais eficazes do que estudo genérico.
- A recorrência de um padrão é um sinal mais forte do que sua severidade isolada.
- O usuário praticará exercícios com frequência suficiente (≥ 1x por semana) para manter progresso.

---

## Suposições sobre feedback e validação

- Feedback baseado em evidência observável é mais confiável do que feedback opinativo.
- O usuário valoriza clareza sobre *por que* um exercício foi proposto.
- Explicações são mais úteis quando vinculadas à prática realizada.
- Nem todo erro precisa ser corrigido imediatamente para haver progresso.

---

## Suposições sobre incerteza e falha

- O sistema não terá informações completas sobre contexto, intenção ou restrições externas.
- Em situações de baixa confiança, é preferível:
  - expressar incerteza
  - ou não agir
  em vez de fornecer feedback potencialmente enganoso.
- Falhas silenciosas são mais prejudiciais do que recusas explícitas.

---

## Suposições sobre evolução do sistema

- As heurísticas iniciais de detecção de gaps serão imperfeitas (precisão inicial esperada: 70-80%).
- A lógica de análise e inferência será revisada e versionada ao longo do tempo.
- O comportamento do sistema deve ser auditável para permitir correção de decisões passadas.
- Mudanças no sistema podem alterar interpretações futuras, mas não devem apagar o histórico.
- O sistema terá recursos computacionais suficientes para análise em tempo razoável (< 30 segundos por análise).

---

## Suposição fundamental

O MangaSensei assume que **aprendizado técnico confiável depende mais de honestidade sobre limites do que de aparência de inteligência**.

Se essa suposição deixar de ser verdadeira, o sistema deve ser reavaliado.

---

## Suposições sobre infraestrutura e dados

- As linguagens suportadas têm parsers confiáveis e atualizados disponíveis.
- O volume de dados por usuário permanecerá gerenciável (< 1GB de histórico por usuário).
- A frequência de uso não excederá a capacidade de processamento (< 1000 análises simultâneas).
- Os dados históricos podem ser mantidos por período razoável (≥ 6 meses) para análise de evolução.

---

## Métricas de validação de suposições

- **Taxa de detecção incorreta** > 30% → revisar heurísticas
- **Tempo de análise** > 60 segundos → otimizar algoritmos
- **Taxa de abandono** > 50% → revisar experiência do usuário
- **Confiança na detecção** < 60% → não gerar exercício
- **Código não identificável** > 5% → melhorar detecção de linguagem

Este documento explicita os alicerces invisíveis do projeto.  
Quando algo quebrar, comece a investigação por aqui.
