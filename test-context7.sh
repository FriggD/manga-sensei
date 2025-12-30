#!/bin/bash

# Script para testar a integração com Context7

BASE_URL="http://localhost:5000/api/context7"

echo "🧪 Testando integração Context7..."

# Teste 1: Análise de código
echo "📝 Testando análise de código..."
curl -X POST "$BASE_URL/analyze" \
  -H "Content-Type: application/json" \
  -d '{
    "code": "public class Test { public void Method() { string s = null; s.ToString(); } }",
    "language": "csharp"
  }' | jq .

echo -e "\n"

# Teste 2: Explicação de conceito
echo "💡 Testando explicação de conceito..."
curl -X POST "$BASE_URL/explain" \
  -H "Content-Type: application/json" \
  -d '{
    "concept": "async/await",
    "userLevel": "intermediário"
  }' | jq .

echo -e "\n"

# Teste 3: Criação de kata
echo "🥋 Testando criação de kata..."
curl -X POST "$BASE_URL/kata" \
  -H "Content-Type: application/json" \
  -d '{
    "gap": "tratamento de exceções",
    "difficulty": "médio"
  }' | jq .

echo -e "\n✅ Testes concluídos!"