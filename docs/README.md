# MangaSensei - Documentação

## 📚 Índice da Documentação

### 👤 **Para Usuários**
- [**Guia do Usuário**](user-guide/GUIA_DO_USUARIO.md) - Como usar o MangaSensei passo a passo

### 🏗️ **Arquitetura do Sistema**
- [**Visão Geral**](architecture/VISION.md) - Visão e objetivos do projeto
- [**Escopo**](architecture/SCOPE.md) - O que está incluído e excluído
- [**Premissas**](architecture/ASSUMPTIONS.md) - Premissas técnicas e de negócio
- [**Não-Objetivos**](architecture/NON_GOALS.md) - O que explicitamente não fazemos
- [**Requisitos Técnicos**](architecture/TECHNICAL_REQUIREMENTS.md) - Infraestrutura e dependências

### 🧠 **Domínio e Conceitos**
- [**Taxonomia de Conceitos**](architecture/CONCEPT_TAXONOMY.md) - Conceitos técnicos mapeados
- [**Domínio: Evidence**](architecture/DOMAIN_EVIDENCE.md) - Modelo de evidências
- [**Domínio: Gap**](architecture/DOMAIN_GAP.md) - Modelo de gaps de conhecimento
- [**Ciclo de Vida dos Gaps**](architecture/GAP_LIFECYCLE.md) - Estados e transições
- [**Regras de Inferência**](architecture/INFERENCE_RULES.md) - Lógica de detecção

### 🤖 **Estratégias de IA**
- [**Estratégia RAG**](architecture/RAG_STRATEGY.md) - Recuperação e geração aumentada
- [**Estratégia Multi-linguagem**](architecture/MULTI_LANGUAGE_STRATEGY.md) - Suporte a múltiplas linguagens
- [**Papel do LLM**](development/LLM_ROLE.md) - Limites e responsabilidades do LLM

### 🛠️ **Desenvolvimento**
- [**Contratos da API**](development/API_CONTRACTS.md) - Especificação das APIs
- [**Portões de Qualidade**](development/QUALITY_GATES.md) - Critérios de qualidade
- [**Perfil do Usuário**](development/USER_PROFILE.md) - Modelo de dados do usuário
- [**Ingestão de Conhecimento**](development/KNOWLEDGE_INGESTION.md) - Pipeline de processamento
- [**Guia de Estilo das Explicações**](development/EXPLANATION_STYLE_GUIDE.md) - Padrões de comunicação

### 🚀 **Fases do Projeto**
- [**Fase 1: MVP**](phases/README_PHASE1.md) - Análise básica e detecção de padrões
- [**Fase 2: Gaps e Katas**](phases/README_PHASE2.md) - Gestão de gaps e geração de exercícios
- [**Fase 3: RAG**](phases/README_PHASE3.md) - Sistema de explicações fundamentadas
- [**Fase 4: Produção**](phases/README_PHASE4.md) - Sistema completo com agentes SPADE

### 📊 **Critérios de Sucesso**
- [**Critérios Fase 2**](phases/PHASE_2_SUCCESS_CRITERIA.md) - Métricas e validação
- [**Critérios Fase 3**](phases/PHASE_3_SUCCESS_CRITERIA.md) - Qualidade RAG e LLM

---

## 🎯 **Navegação Rápida**

### **Quero usar o sistema:**
→ [Guia do Usuário](user-guide/GUIA_DO_USUARIO.md)

### **Quero entender a arquitetura:**
→ [Visão](architecture/VISION.md) → [Escopo](architecture/SCOPE.md) → [Requisitos](architecture/TECHNICAL_REQUIREMENTS.md)

### **Quero contribuir com desenvolvimento:**
→ [API Contracts](development/API_CONTRACTS.md) → [Quality Gates](development/QUALITY_GATES.md)

### **Quero entender o progresso:**
→ [Fase 4](phases/README_PHASE4.md) → [Critérios](phases/PHASE_3_SUCCESS_CRITERIA.md)

---

## 📋 **Status da Documentação**

| Categoria | Status | Última Atualização |
|-----------|--------|-------------------|
| **Arquitetura** | ✅ Completa | Fase 4 |
| **Desenvolvimento** | ✅ Completa | Fase 4 |
| **Fases** | ✅ Completa | Fase 4 |
| **Guia do Usuário** | ✅ Completa | Fase 4 |
| **Deploy** | ✅ Completa | Fase 4 |

---

## 🔄 **Manutenção**

Esta documentação é atualizada a cada fase do projeto. Para sugestões ou correções, consulte o [repositório principal](../README.md).

**Última revisão:** Fase 4 - Sistema de Produção Completo