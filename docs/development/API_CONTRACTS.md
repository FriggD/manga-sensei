# MangaSensei — API Contracts

Este documento define as interfaces de comunicação entre agentes e os formatos de dados utilizados no sistema.

---

## Arquitetura de Comunicação

**Protocolo:** SPADE ACL (Agent Communication Language)  
**Formato:** JSON para payloads  
**Transporte:** XMPP com TLS  
**Timeout:** 30 segundos por mensagem  

---

## Agentes e Responsabilidades

**Analyzer Agent** (`analyzer@mangasensei.local`)
- Recebe código para análise
- Detecta padrões e possíveis gaps
- Retorna análise estruturada

**Gap Detection Agent** (`gap-detector@mangasensei.local`)
- Processa análises do Analyzer
- Identifica gaps recorrentes
- Calcula confiança das detecções

**Kata Generator Agent** (`kata-generator@mangasensei.local`)
- Recebe gaps identificados
- Gera exercícios personalizados
- Valida exercícios gerados

**Execution Validator Agent** (`validator@mangasensei.local`)
- Executa soluções de exercícios
- Valida correção das soluções
- Gera feedback técnico

**Feedback Synthesizer Agent** (`synthesizer@mangasensei.local`)
- Consolida dados de progresso
- Gera relatórios de evolução
- Atualiza dashboards

**Workforce Manager Agent** (`manager@mangasensei.local`)
- Distribui carga de trabalho
- Monitora performance dos agentes
- Gerencia filas de processamento

---

## Contratos de Mensagens

### 1. Análise de Código

**Request: Analyzer Agent**
```json
{
  "messageType": "ANALYZE_CODE",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T10:30:00Z",
  "userId": "user-123",
  "payload": {
    "code": "string",
    "language": "csharp|python|java|javascript",
    "fileName": "optional-string",
    "context": {
      "previousAnalyses": ["analysis-id-1", "analysis-id-2"],
      "userPreferences": {
        "focusAreas": ["async", "error-handling"],
        "skipPatterns": ["style-preferences"]
      }
    }
  }
}
```

**Response: Analyzer Agent**
```json
{
  "messageType": "ANALYSIS_RESULT",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T10:30:15Z",
  "status": "SUCCESS|FAILED|PARTIAL",
  "payload": {
    "analysisId": "analysis-uuid",
    "confidence": 0.85,
    "patterns": [
      {
        "type": "MISSING_ERROR_HANDLING",
        "locations": [
          {"line": 15, "column": 8, "length": 20},
          {"line": 23, "column": 12, "length": 15}
        ],
        "severity": "MEDIUM",
        "confidence": 0.78,
        "evidence": "No try-catch blocks found in async methods"
      }
    ],
    "metrics": {
      "linesAnalyzed": 150,
      "processingTimeMs": 2500,
      "languageConfidence": 0.98
    }
  }
}
```

### 2. Detecção de Gaps

**Request: Gap Detection Agent**
```json
{
  "messageType": "DETECT_GAPS",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T10:30:20Z",
  "userId": "user-123",
  "payload": {
    "analysisId": "analysis-uuid",
    "patterns": [...], // do Analyzer
    "historicalData": {
      "recentAnalyses": ["analysis-1", "analysis-2"],
      "timeWindow": "30d"
    }
  }
}
```

**Response: Gap Detection Agent**
```json
{
  "messageType": "GAPS_DETECTED",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T10:30:25Z",
  "status": "SUCCESS|FAILED",
  "payload": {
    "gaps": [
      {
        "gapId": "gap-uuid",
        "type": "ERROR_HANDLING",
        "category": "STRUCTURAL_PATTERNS",
        "confidence": 0.82,
        "recurrence": 4,
        "severity": "HIGH",
        "description": "Consistent lack of error handling in async operations",
        "evidence": {
          "patternCount": 4,
          "analysesAffected": ["analysis-1", "analysis-2", "analysis-3"],
          "timeSpan": "14d"
        },
        "priority": 1
      }
    ],
    "recommendations": {
      "shouldGenerateKata": true,
      "suggestedDifficulty": "INTERMEDIATE",
      "estimatedPracticeTime": "30-45min"
    }
  }
}
```

### 3. Geração de Kata

**Request: Kata Generator Agent**
```json
{
  "messageType": "GENERATE_KATA",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T10:30:30Z",
  "userId": "user-123",
  "payload": {
    "gapId": "gap-uuid",
    "targetLanguage": "csharp",
    "difficulty": "INTERMEDIATE",
    "constraints": {
      "maxTimeMinutes": 45,
      "allowedLibraries": ["System", "System.Threading.Tasks"],
      "forbiddenPatterns": []
    }
  }
}
```

**Response: Kata Generator Agent**
```json
{
  "messageType": "KATA_GENERATED",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T10:30:40Z",
  "status": "SUCCESS|FAILED",
  "payload": {
    "kataId": "kata-uuid",
    "title": "Async Error Handling Practice",
    "description": "Implement proper error handling in async operations...",
    "difficulty": "INTERMEDIATE",
    "estimatedTime": "30-45min",
    "starterCode": "// Your implementation here...",
    "tests": [
      {
        "name": "Should handle timeout exceptions",
        "input": {...},
        "expectedOutput": {...},
        "testCode": "Assert.ThrowsAsync<TimeoutException>(...)"
      }
    ],
    "hints": [
      "Consider using try-catch blocks around await calls",
      "Think about different types of exceptions that can occur"
    ],
    "successCriteria": {
      "allTestsPass": true,
      "codeQualityScore": 0.8,
      "performanceThreshold": "< 100ms"
    }
  }
}
```

### 4. Validação de Solução

**Request: Execution Validator Agent**
```json
{
  "messageType": "VALIDATE_SOLUTION",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T11:00:00Z",
  "userId": "user-123",
  "payload": {
    "kataId": "kata-uuid",
    "solutionCode": "user-submitted-code",
    "language": "csharp",
    "executionLimits": {
      "timeoutMs": 30000,
      "memoryMb": 512,
      "cpuCores": 1
    }
  }
}
```

**Response: Execution Validator Agent**
```json
{
  "messageType": "VALIDATION_RESULT",
  "requestId": "uuid-v4",
  "timestamp": "2024-01-15T11:00:15Z",
  "status": "SUCCESS|FAILED|TIMEOUT",
  "payload": {
    "validationId": "validation-uuid",
    "overallResult": "PASSED|FAILED|PARTIAL",
    "testResults": [
      {
        "testName": "Should handle timeout exceptions",
        "status": "PASSED|FAILED|ERROR",
        "executionTime": 150,
        "output": "Expected output",
        "error": null
      }
    ],
    "codeQuality": {
      "score": 0.85,
      "issues": [
        {
          "type": "STYLE",
          "severity": "LOW",
          "message": "Consider using more descriptive variable names"
        }
      ]
    },
    "performance": {
      "executionTimeMs": 150,
      "memoryUsageMb": 45,
      "cpuUsagePercent": 12
    },
    "feedback": {
      "strengths": ["Proper exception handling", "Clean code structure"],
      "improvements": ["Add more specific exception types"],
      "nextSteps": ["Practice with more complex async scenarios"]
    }
  }
}
```

---

## Códigos de Status

**Mensagens:**
- `SUCCESS`: Operação completada com sucesso
- `FAILED`: Falha na operação
- `PARTIAL`: Sucesso parcial com limitações
- `TIMEOUT`: Operação excedeu tempo limite

**Validação:**
- `PASSED`: Todos os critérios atendidos
- `FAILED`: Critérios não atendidos
- `PARTIAL`: Alguns critérios atendidos

---

## Tratamento de Erros

**Retry Policy:**
- Máximo 3 tentativas
- Backoff exponencial: 1s, 2s, 4s
- Circuit breaker após 5 falhas consecutivas

**Error Codes:**
```json
{
  "errorCode": "ANALYSIS_TIMEOUT",
  "message": "Code analysis exceeded time limit",
  "details": {
    "timeoutMs": 30000,
    "actualTimeMs": 45000
  },
  "retryable": true
}
```

Este documento define a comunicação entre todos os componentes do sistema e deve ser versionado junto com as mudanças de API.