# MangaSensei — Technical Requirements

Este documento especifica os requisitos técnicos mínimos e dependências necessárias para o funcionamento do MangaSensei.

---

## Requisitos de Sistema

**Servidor de Aplicação:**
- .NET 8.0 ou superior
- RAM: 4GB mínimo, 8GB recomendado
- CPU: 2 cores mínimo, 4 cores recomendado
- Armazenamento: 20GB disponível

**Agentes SPADE:**
- Python 3.9+
- SPADE Framework 3.2+
- RAM: 2GB por agente ativo
- Processamento: 1 core dedicado por agente

---

## Dependências Principais

**Backend (.NET):**
```
Microsoft.AspNetCore.App 8.0+
Microsoft.ML 3.0+
Npgsql.EntityFrameworkCore.PostgreSQL 8.0+
MongoDB.Driver 2.25+
StackExchange.Redis 2.7+
OpenTelemetry 1.7+
```

**Agentes (Python):**
```
spade==3.2.3
aiohttp==3.9.1
asyncpg==0.29.0
pymongo==4.6.1
redis==5.0.1
opentelemetry-api==1.22.0
```

**Análise de Código:**
```
Microsoft.CodeAnalysis.CSharp 4.8+
tree-sitter-python 0.20+
tree-sitter-java 0.20+
tree-sitter-javascript 0.20+
```

---

## Bancos de Dados

**PostgreSQL 15+:**
- Configuração: UTF-8, timezone UTC
- Conexões: pool de 20-50 conexões
- Backup: diário automático
- Índices: otimizados para consultas temporais

**MongoDB 7.0+:**
- Replica Set recomendado
- Índices: text search habilitado
- Armazenamento: WiredTiger engine
- Compressão: snappy

**Redis 7.0+:**
- Configuração: persistência RDB + AOF
- Memória: 2GB mínimo
- Timeout: 300 segundos
- Eviction policy: allkeys-lru

---

## Infraestrutura de Observabilidade

**OpenTelemetry:**
- Traces: Jaeger ou Azure Application Insights
- Metrics: Prometheus + Grafana
- Logs: structured logging (JSON)

**Monitoramento:**
- Health checks: /health endpoint
- Métricas de performance: < 30s análise
- Alertas: taxa de erro > 5%

---

## Segurança

**Sandboxing:**
- Containers isolados para execução de código
- Timeout: 60 segundos máximo
- Recursos limitados: 512MB RAM, 1 CPU core
- Rede: sem acesso externo

**Validação:**
- Input sanitization obrigatória
- Rate limiting: 10 análises/minuto por usuário
- Autenticação: JWT tokens
- HTTPS obrigatório em produção

---

## Performance

**SLA Esperado:**
- Análise de código: < 30 segundos
- Geração de kata: < 15 segundos
- Validação de solução: < 10 segundos
- Disponibilidade: 99.5%

**Limites Operacionais:**
- Usuários simultâneos: 1000
- Análises simultâneas: 100
- Tamanho máximo de código: 10.000 linhas
- Retenção de dados: 6 meses

---

## Ambiente de Desenvolvimento

**Ferramentas Obrigatórias:**
- Docker & Docker Compose
- .NET SDK 8.0+
- Python 3.9+ com pip
- PostgreSQL client tools
- Redis CLI

**IDE Recomendadas:**
- Visual Studio 2022 ou VS Code
- PyCharm para desenvolvimento dos agentes
- Azure Data Studio para banco de dados

---

## Deployment

**Containerização:**
- Docker images para cada componente
- Multi-stage builds para otimização
- Health checks configurados
- Logs estruturados

**Orquestração:**
- Kubernetes ou Docker Swarm
- Auto-scaling baseado em CPU/memória
- Rolling updates sem downtime
- Backup automatizado

Este documento deve ser atualizado a cada mudança significativa na arquitetura.