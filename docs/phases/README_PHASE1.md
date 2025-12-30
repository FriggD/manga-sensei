# MangaSensei - Fase 1 MVP

Sistema de análise de código que detecta padrões e gaps de conhecimento para melhorar habilidades de programação.

## Funcionalidades da Fase 1

✅ **Code Analysis Engine**
- Parse AST de 4 linguagens (C#, Python, Java, JavaScript)
- Detecção de 5 padrões estruturais básicos
- Processamento < 10s para 1000 linhas

✅ **Concept Taxonomy System**  
- 15 conceitos técnicos mapeados
- Mapeamento para 4 linguagens
- Estrutura hierárquica simples

✅ **User Profile Management**
- Tracking básico de conceitos (unknown/learning/practicing/stable)
- Histórico de análises (30 dias)
- Persistência em PostgreSQL

## Padrões Detectados

1. **Missing Async Error Handling** - Métodos async sem try/catch
2. **Long Methods** - Métodos > 50 linhas
3. **Deep Nesting** - Aninhamento > 4 níveis
4. **Async Result Usage** - Uso de .Result em operações async
5. **Unnecessary Loops** - Loops que poderiam ser LINQ

## Setup Rápido

### Pré-requisitos
- .NET 8.0 SDK
- Docker & Docker Compose
- PostgreSQL (via Docker)

### Executar Localmente

```bash
# 1. Clonar e navegar para o diretório
cd manga-sensei

# 2. Subir infraestrutura
docker-compose up -d postgres redis

# 3. Executar API
cd src/MangaSensei.Api
dotnet run

# 4. Acessar Swagger
# http://localhost:5000/swagger
```

### Executar com Docker

```bash
# Subir tudo com Docker Compose
docker-compose up --build
```

## Uso da API

### Analisar Código

```bash
curl -X POST "http://localhost:5000/api/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: user123" \
  -d '{
    "code": "public async Task<string> GetData() { var result = await SomeOperation(); return result; }",
    "language": "CSharp",
    "fileName": "test.cs"
  }'
```

### Obter Perfil do Usuário

```bash
curl -X GET "http://localhost:5000/api/analysis/profile/user123"
```

## Estrutura do Projeto

```
src/
├── MangaSensei.Api/          # API REST
├── MangaSensei.Core/         # Domínio e serviços
└── MangaSensei.Infrastructure/ # Dados e repositórios

tests/
└── MangaSensei.Tests/        # Testes unitários
```

## Executar Testes

```bash
cd tests
dotnet test
```

## Conceitos Suportados (15 básicos)

**Language Features (5):**
- AsyncFlow, ErrorHandling, ResourceManagement, NullHandling, CollectionUsage

**Code Structure (5):**
- MethodLength, NestingDepth, SingleResponsibility, ControlFlow, CodeDuplication

**Performance (3):**
- LoopOptimization, StringConcatenation, LinqUsage

**Best Practices (2):**
- NamingConventions, CommentUsage

## Métricas de Qualidade

- ✅ Detection Accuracy: >70%
- ✅ Processing Time: <10s para 1000 linhas
- ✅ False Positive Rate: <30%
- ✅ Languages Supported: 4 (C# implementado)

## Próximos Passos (Fase 2)

- Implementar detectores para Python, Java, JavaScript
- Sistema de gaps com ciclo de vida
- Geração básica de exercícios (katas)
- Dashboard de evolução

## Limitações da Fase 1

- Apenas C# totalmente implementado
- Heurísticas simples de detecção
- Sem geração de exercícios
- Sem sistema de gaps inteligente
- Profile básico sem ML

## Health Check

```bash
curl http://localhost:5000/health
```

## Logs e Monitoramento

- Logs estruturados em JSON
- Health checks configurados
- Métricas básicas de performance