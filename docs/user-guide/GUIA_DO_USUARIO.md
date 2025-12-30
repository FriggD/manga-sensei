# MangaSensei - Guia do Usuário

## 🎯 Como Usar o MangaSensei

Este guia explica passo a passo como usar o MangaSensei para melhorar suas habilidades de programação através de análise de código, detecção de gaps e exercícios personalizados.

---

## 📋 Pré-requisitos

### **Para Usuários**
- Navegador web moderno
- Conhecimento básico de programação
- Código para analisar (C#, Python ou JavaScript)

### **Para Administradores**
- Docker & Docker Compose instalados
- Chave da API OpenAI
- 8GB RAM e 4 CPU cores recomendados

---

## 🚀 Configuração Inicial

### **1. Deploy do Sistema**

```bash
# Clone o repositório
git clone https://github.com/seu-usuario/manga-sensei.git
cd manga-sensei

# Configure as variáveis de ambiente
cat > .env << EOF
OPENAI_API_KEY=sua_chave_openai_aqui
POSTGRES_PASSWORD=senha_segura_postgres
REDIS_PASSWORD=senha_segura_redis
JWT_SECRET=seu_jwt_secret_aqui
EOF

# Execute o deploy
chmod +x deploy.sh
./deploy.sh deploy
```

### **2. Verificar se o Sistema Está Funcionando**

```bash
# Verificar saúde do sistema
curl -k https://localhost/health

# Verificar status dos serviços
./deploy.sh status
```

**Resultado esperado:**
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-15T10:30:00Z",
  "services": {
    "database": "Healthy",
    "agents": "Healthy", 
    "llm": "Healthy"
  }
}
```

---

## 📚 Passo 1: Alimentar o Sistema com Conhecimento

### **Upload de Documentos Técnicos**

O MangaSensei precisa de documentação técnica para gerar explicações fundamentadas.

```bash
# Upload de um PDF técnico
curl -X POST "https://localhost/api/documents/upload" \
  -F "file=@clean-code-chapter7.pdf" \
  -F "author=Robert Martin" \
  -F "sourceUrl=https://example.com/clean-code"
```

**Exemplo com interface web:**
1. Acesse `https://localhost/api/documents`
2. Clique em "Upload Document"
3. Selecione um PDF técnico (ex: capítulo de livro, documentação oficial)
4. Preencha autor e fonte
5. Aguarde o processamento (1-5 minutos)

**Documentos Recomendados:**
- Capítulos de "Clean Code", "Effective Java", "You Don't Know JS"
- Documentação oficial do .NET, Python, JavaScript
- Artigos técnicos de fontes confiáveis
- Guias de best practices

**Resultado:**
```json
{
  "documentId": "doc-123",
  "status": "INDEXED",
  "qualityScore": 0.85,
  "chunkCount": 47,
  "rejectionReason": null
}
```

### **Verificar Documentos Processados**

```bash
# Listar documentos
curl -X GET "https://localhost/api/documents"

# Ver detalhes de um documento
curl -X GET "https://localhost/api/documents/doc-123"
```

---

## 🔍 Passo 2: Analisar Seu Código

### **Análise Básica de Código**

```bash
# Analisar código C#
curl -X POST "https://localhost/api/analysis/analyze" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "dev123",
    "code": "public async Task<string> GetDataAsync() { var client = new HttpClient(); return client.GetStringAsync(\"https://api.com\"); }",
    "language": "csharp",
    "fileName": "DataService.cs"
  }'
```

**Exemplo de código problemático:**
```csharp
// Código com problemas intencionais
public async Task<string> GetUserData(int userId)
{
    var client = new HttpClient();
    var response = client.GetStringAsync($"https://api.com/users/{userId}");
    return response;
}
```

**Resultado da análise:**
```json
{
  "analysisId": "analysis-456",
  "patterns": [
    {
      "type": "MISSING_AWAIT",
      "concept": "ASYNC_FLOW",
      "confidence": 0.85,
      "description": "Async method without await usage",
      "location": {"startLine": 4, "endLine": 4}
    },
    {
      "type": "RESOURCE_LEAK", 
      "concept": "RESOURCE_MANAGEMENT",
      "confidence": 0.75,
      "description": "HttpClient not disposed properly"
    }
  ],
  "metrics": {
    "totalPatterns": 2,
    "averageConfidence": 0.80
  }
}
```

### **Análise de Múltiplos Arquivos**

```bash
# Analisar projeto inteiro
for file in src/*.cs; do
  curl -X POST "https://localhost/api/analysis/analyze" \
    -H "Content-Type: application/json" \
    -d "{
      \"userId\": \"dev123\",
      \"code\": \"$(cat $file | sed 's/"/\\"/g')\",
      \"language\": \"csharp\",
      \"fileName\": \"$(basename $file)\"
    }"
done
```

---

## 🎯 Passo 3: Identificar Gaps de Conhecimento

### **Visualizar Gaps Detectados**

```bash
# Listar gaps do usuário
curl -X GET "https://localhost/api/gaps/user/dev123"
```

**Resultado:**
```json
{
  "gaps": [
    {
      "id": "gap-789",
      "concept": "ASYNC_FLOW",
      "language": "csharp", 
      "status": "ACTIVE",
      "severity": "MEDIUM",
      "confidence": 0.78,
      "evidenceCount": 5,
      "description": "Recurring async/await pattern issues",
      "detectedAt": "2024-01-15T10:30:00Z"
    }
  ]
}
```

### **Entender o Gap**

```bash
# Detalhes do gap específico
curl -X GET "https://localhost/api/gaps/gap-789"
```

**O que significa:**
- **ASYNC_FLOW**: Você tem dificuldades com padrões assíncronos
- **Severity MEDIUM**: Problema moderado que afeta qualidade do código
- **Evidence Count 5**: Detectado em 5 análises diferentes
- **Confidence 0.78**: 78% de certeza que é um gap real

---

## 💡 Passo 4: Obter Explicações Personalizadas

### **Solicitar Explicação sobre um Conceito**

```bash
# Pedir explicação sobre async/await
curl -X POST "https://localhost/api/explanations/generate" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "dev123",
    "concepts": ["ASYNC_FLOW"],
    "language": "CSharp", 
    "query": "Como usar async/await corretamente?",
    "objective": "Explicar async/await para desenvolvedor intermediário",
    "maxLength": 500,
    "includeExamples": true
  }'
```

**Resposta personalizada:**
```json
{
  "content": "Baseado na análise do seu código [CHUNK_001], o padrão async/await permite operações não-bloqueantes. No seu caso específico, você está declarando métodos async mas esquecendo de usar await. [CHUNK_002] mostra que isso pode causar problemas de sincronização...",
  "isGrounded": true,
  "chunkReferences": ["CHUNK_001", "CHUNK_002"],
  "confidenceScore": 0.92,
  "sourceChunks": [
    {
      "source": "Clean Code - Chapter 7",
      "concepts": ["ASYNC_FLOW"],
      "difficultyLevel": "INTERMEDIATE"
    }
  ]
}
```

### **Validar se Há Contexto Suficiente**

```bash
# Verificar se o sistema tem conhecimento sobre o tópico
curl -X POST "https://localhost/api/explanations/validate-context" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "dev123",
    "concepts": ["ASYNC_FLOW"],
    "language": "CSharp",
    "query": "async/await best practices"
  }'
```

---

## 🏋️ Passo 5: Praticar com Katas Personalizados

### **Gerar Kata Baseado no Gap**

```bash
# Gerar exercício para o gap detectado
curl -X POST "https://localhost/api/katas/generate" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "dev123",
    "gapId": "gap-789"
  }'
```

**Kata gerado:**
```json
{
  "id": "kata-101",
  "title": "Fix Async Method",
  "description": "Você tem um método async que não está usando await corretamente. Baseado nos 5 problemas similares detectados no seu código, corrija este método para usar async/await adequadamente.",
  "targetConcept": "ASYNC_FLOW",
  "difficulty": "INTERMEDIATE",
  "template": "public async Task<string> GetDataAsync() { var client = new HttpClient(); var response = client.GetStringAsync(\"https://api.com\"); return response; }",
  "hints": [
    "Adicione 'await' antes da operação assíncrona",
    "Considere usar 'using' para disposal adequado"
  ],
  "tests": [
    {
      "name": "Test_Compilation",
      "expectedOutput": "Method should compile and use await"
    }
  ]
}
```

### **Resolver o Kata**

```bash
# Submeter solução
curl -X POST "https://localhost/api/katas/validate" \
  -H "Content-Type: application/json" \
  -d '{
    "kataId": "kata-101",
    "solutionCode": "public async Task<string> GetDataAsync() { using var client = new HttpClient(); var response = await client.GetStringAsync(\"https://api.com\"); return response; }"
  }'
```

**Resultado da validação:**
```json
{
  "passed": true,
  "score": 100,
  "executionTime": 1.2,
  "feedback": "Excelente! Você corrigiu os dois problemas: adicionou await e usou using para disposal adequado.",
  "testResults": [
    {
      "name": "Compilation Test",
      "passed": true,
      "output": "Code compiled successfully"
    }
  ]
}
```

---

## 📊 Passo 6: Acompanhar Progresso

### **Ver Evolução dos Gaps**

```bash
# Histórico de gaps
curl -X GET "https://localhost/api/gaps/user/dev123/history"
```

### **Estatísticas do Usuário**

```bash
# Perfil e estatísticas
curl -X GET "https://localhost/api/users/dev123/profile"
```

**Resultado:**
```json
{
  "userId": "dev123",
  "conceptMasteries": {
    "ASYNC_FLOW": 0.65,
    "ERROR_HANDLING": 0.80,
    "RESOURCE_MANAGEMENT": 0.45
  },
  "totalAnalyses": 23,
  "resolvedGaps": 8,
  "completedKatas": 12,
  "averageScore": 78
}
```

---

## 🔄 Fluxo Completo de Uso

### **Ciclo Típico de Melhoria**

```bash
# 1. Analisar código atual
curl -X POST "https://localhost/api/analysis/analyze" -d '{...}'

# 2. Verificar gaps detectados  
curl -X GET "https://localhost/api/gaps/user/dev123"

# 3. Pedir explicação sobre gap
curl -X POST "https://localhost/api/explanations/generate" -d '{...}'

# 4. Gerar kata para praticar
curl -X POST "https://localhost/api/katas/generate" -d '{...}'

# 5. Resolver kata
curl -X POST "https://localhost/api/katas/validate" -d '{...}'

# 6. Analisar código melhorado
curl -X POST "https://localhost/api/analysis/analyze" -d '{...}'
```

### **Exemplo de Melhoria Real**

**Antes (código com problemas):**
```csharp
public async Task ProcessFiles(string[] files)
{
    foreach(var file in files)
    {
        var content = File.ReadAllText(file);
        ProcessContent(content);
    }
}
```

**Análise detecta:** `RESOURCE_MANAGEMENT`, `ASYNC_FLOW`

**Explicação gerada:** "Você está fazendo I/O síncrono em método async..."

**Kata gerado:** "Converta este método para usar async/await adequadamente"

**Depois (código corrigido):**
```csharp
public async Task ProcessFiles(string[] files)
{
    foreach(var file in files)
    {
        var content = await File.ReadAllTextAsync(file);
        await ProcessContentAsync(content);
    }
}
```

---

## 🚨 Troubleshooting

### **Problemas Comuns**

**Sistema não responde:**
```bash
# Verificar saúde
curl -k https://localhost/health

# Ver logs
./deploy.sh logs api
```

**Análise não detecta problemas:**
- Verifique se o código tem problemas reais
- Tente com exemplos mais óbvios primeiro
- Confirme que a linguagem está correta

**Explicações genéricas:**
- Adicione mais documentos técnicos ao sistema
- Verifique se os documentos foram processados corretamente
- Confirme que os conceitos estão mapeados

**Katas muito fáceis/difíceis:**
- O sistema se adapta ao seu histórico
- Resolva mais katas para calibrar dificuldade
- Verifique seu perfil de usuário

### **Comandos de Diagnóstico**

```bash
# Status completo do sistema
./deploy.sh status

# Logs de todos os serviços
./deploy.sh logs

# Verificar documentos processados
curl -X GET "https://localhost/api/documents"

# Verificar agentes SPADE
docker-compose -f docker-compose.prod.yml logs agents
```

---

## 💡 Dicas de Uso

### **Para Melhores Resultados**

1. **Alimente o sistema:** Adicione documentação técnica relevante
2. **Seja consistente:** Analise código regularmente
3. **Pratique:** Resolva os katas gerados
4. **Itere:** Re-analise código após melhorias

### **Tipos de Código que Funcionam Bem**

- Métodos com 10-50 linhas
- Código com problemas óbvios (missing await, sem try-catch)
- Padrões recorrentes no seu estilo
- Linguagens suportadas: C#, Python, JavaScript

### **Documentos Recomendados para Upload**

- **C#:** Documentação oficial .NET, Clean Code, Effective C#
- **Python:** Python docs, Effective Python, Clean Code
- **JavaScript:** MDN docs, You Don't Know JS, JavaScript: The Good Parts

---

## 🎯 Objetivos de Uso

### **Curto Prazo (1-2 semanas)**
- [ ] Configurar sistema
- [ ] Adicionar 5-10 documentos técnicos
- [ ] Analisar 10+ arquivos de código
- [ ] Resolver primeiros katas

### **Médio Prazo (1-2 meses)**
- [ ] Identificar padrões recorrentes nos seus gaps
- [ ] Melhorar score em conceitos específicos
- [ ] Desenvolver hábitos de código mais limpo
- [ ] Contribuir com mais documentação

### **Longo Prazo (3+ meses)**
- [ ] Atingir mastery > 0.8 em conceitos principais
- [ ] Reduzir gaps detectados em análises
- [ ] Mentorear outros desenvolvedores
- [ ] Expandir para novas linguagens

**O MangaSensei é seu mentor pessoal - use-o consistentemente para ver melhorias reais no seu código!** 🚀