# MangaSensei 🐾

Um mentor digital que te ajuda a virar um dev melhor através de mini desafios personalizados.

## 📚 **Documentação Completa**

👉 **[Acesse a documentação organizada](docs/README.md)**

### **Links Rápidos:**
- 🎯 **[Guia do Usuário](docs/user-guide/GUIA_DO_USUARIO.md)** - Como usar o sistema
- 🏗️ **[Arquitetura](docs/architecture/VISION.md)** - Visão técnica completa
- 🚀 **[Deploy](docs/deployment/README.md)** - Como instalar e executar
- 📊 **[Fase 4](docs/phases/README_PHASE4.md)** - Sistema completo de produção

---

Sabe quando você fica travado em um conceito ou percebe que tem gaps no seu código? O MangaSensei analisa o que você escreve, identifica onde você pode melhorar e cria exercícios sob medida pra você praticar.

## Por que criei isso?

Cansei de fazer cursos genéricos que não focam nos **meus** problemas específicos. Queria algo que:

- Olhasse meu código e dissesse "ó, você tá sempre esquecendo de usar async/await"
- Criasse exercícios focados nos meus gaps reais
- Deixasse eu praticar em várias linguagens (C#, Python, Java...)
- Aprendesse com os livros e PDFs que eu leio
- Me mostrasse minha evolução de forma clara

## Como funciona na prática?

1. **Você manda seu código** - commit, arquivo, ou só um snippet
2. **O sistema analisa** - detecta padrões, erros e áreas que podem melhorar
3. **Gera exercícios personalizados** - mini katas focados nos seus gaps
4. **Você pratica** - resolve os desafios na linguagem que quiser
5. **Recebe feedback** - explicações do que pode melhorar e por quê
6. **Acompanha evolução** - dashboards mostram seu progresso ao longo do tempo

## Funcionalidades que já funcionam (ou vão funcionar em breve)

⏩ **Análise de código** - detecta gaps e más práticas  
🔄 **Geração de katas** - exercícios personalizados  
🔄 **Suporte multilínguas** - C#, Python, Java, Ruby...  
🔄 **Upload de PDFs** - aprende com seus livros e artigos  
🔄 **IA generativa** - explicações contextuais  
🔄 **Gamificação** - pontos, badges, streaks  
🔄 **Dashboard** - métricas de evolução  

## Stack técnica

**Backend:** C# (.NET 10), Python (agentes SPADE)  
**Bancos:** PostgreSQL + MongoDB + Redis  
**Frontend:** Blazor  
**ML:** [ML. NET](https://dotnet.microsoft.com/pt-br/apps/ai/ml-dotnet) para detecção de padrões  
**Observabilidade:** OpenTelemetry  

## Arquitetura dos agentes

O sistema funciona com uma "sociedade" de agentes especializados:

- **Analyzer Agent** - analisa seu código e detecta problemas
- **Gap Detection Agent** - identifica suas lacunas de conhecimento
- **Kata Generator Agent** - cria exercícios personalizados
- **Execution Validator Agent** - valida suas soluções e dá feedback
- **Feedback Synthesizer Agent** - consolida tudo em dashboards
- **Workforce Manager Agent** - gerencia a carga de trabalho

## 🐾 Sobre o nome

O projeto é inspirado no **Manga**, meu cão. Ele tem curiosidade, atenção aos detalhes e paciência - exatamente o que um bom mentor precisa ter, mas ele morde se você for o Baltazar.

## Roadmap

Tem as [Milestones](https://github.com/FriggD/manga-sensei/milestones) detalhado se quiser ver o que tá planejado. Mas resumindo:

- **Fase 1:** MVP básico (análise + katas)
- **Fase 2:** Multilínguas + gamificação  
- **Fase 3:** IA generativa + PDFs
- **Fase 4:** Otimizações e escalabilidade

## Licença

MIT - pode usar, estudar e contribuir à vontade.
