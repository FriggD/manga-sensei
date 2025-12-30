#!/bin/bash

# Script para testar a API do MangaSensei Fase 1

API_URL="http://localhost:5000/api"
USER_ID="test-user-123"

echo "🐾 Testando MangaSensei API - Fase 1"
echo "=================================="

# Test 1: Health Check
echo "1. Health Check..."
curl -s "$API_URL/../health" | jq '.' || echo "Health check failed"
echo ""

# Test 2: Analyze C# code with missing async error handling
echo "2. Analisando código C# com missing async error handling..."
curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d '{
    "code": "public class TestClass { public async Task<string> GetDataAsync() { var result = await SomeAsyncOperation(); return result; } }",
    "language": "CSharp",
    "fileName": "test1.cs"
  }' | jq '.'
echo ""

# Test 3: Analyze C# code with long method
echo "3. Analisando código C# com método longo..."
LONG_METHOD_CODE="public class TestClass { public void LongMethod() {"
for i in {1..55}; do
  LONG_METHOD_CODE="$LONG_METHOD_CODE Console.WriteLine(\"Line $i\");"
done
LONG_METHOD_CODE="$LONG_METHOD_CODE } }"

curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d "{
    \"code\": \"$LONG_METHOD_CODE\",
    \"language\": \"CSharp\",
    \"fileName\": \"test2.cs\"
  }" | jq '.'
echo ""

# Test 4: Analyze C# code with .Result usage
echo "4. Analisando código C# com uso de .Result..."
curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d '{
    "code": "public class TestClass { public string GetData() { var result = GetDataAsync().Result; return result; } }",
    "language": "CSharp",
    "fileName": "test3.cs"
  }' | jq '.'
echo ""

# Test 5: Get user profile
echo "5. Obtendo perfil do usuário..."
curl -s -X GET "$API_URL/analysis/profile/$USER_ID" | jq '.'
echo ""

# Test 6: Analyze invalid code
echo "6. Testando código inválido..."
curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d '{
    "code": "this is not valid C# code {{{",
    "language": "CSharp",
    "fileName": "invalid.cs"
  }' | jq '.'
echo ""

echo "✅ Testes concluídos!"
echo ""
echo "Para ver o Swagger UI: http://localhost:5000/swagger"