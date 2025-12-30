#!/bin/bash

# Script para testar a API do MangaSensei Fase 2

API_URL="http://localhost:5000/api"
USER_ID="test-user-phase2"

echo "🐾 Testando MangaSensei API - Fase 2"
echo "===================================="

# Test 1: Health Check
echo "1. Health Check..."
curl -s "$API_URL/../health" | jq '.' || echo "Health check failed"
echo ""

# Test 2: Analyze C# code (from Phase 1)
echo "2. Analisando código C# (Fase 1)..."
ANALYSIS_RESPONSE=$(curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d '{
    "code": "public class TestClass { public async Task<string> GetDataAsync() { var result = await SomeAsyncOperation(); return result; } }",
    "language": "CSharp",
    "fileName": "test1.cs"
  }')
echo "$ANALYSIS_RESPONSE" | jq '.'
echo ""

# Test 3: Analyze Python code (NEW in Phase 2)
echo "3. Analisando código Python (NOVO Fase 2)..."
curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d '{
    "code": "def read_file(filename):\n    file = open(filename, \"r\")\n    content = file.read()\n    file.close()\n    return content",
    "language": "Python",
    "fileName": "test.py"
  }' | jq '.'
echo ""

# Test 4: Analyze JavaScript code (NEW in Phase 2)
echo "4. Analisando código JavaScript (NOVO Fase 2)..."
curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d '{
    "code": "async function fetchData() {\n    var response = fetch(\"/api/data\");\n    return response.json();\n}",
    "language": "JavaScript",
    "fileName": "test.js"
  }' | jq '.'
echo ""

# Test 5: Get active gaps (NEW in Phase 2)
echo "5. Obtendo gaps ativos (NOVO Fase 2)..."
curl -s -X GET "$API_URL/gaps/user/$USER_ID/active" | jq '.'
echo ""

# Test 6: Process gap lifecycle (NEW in Phase 2)
echo "6. Processando ciclo de vida dos gaps (NOVO Fase 2)..."
curl -s -X POST "$API_URL/gaps/user/$USER_ID/process-lifecycle" | jq '.'
echo ""

# Test 7: Get user katas (NEW in Phase 2)
echo "7. Obtendo katas do usuário (NOVO Fase 2)..."
curl -s -X GET "$API_URL/katas/user/$USER_ID" | jq '.'
echo ""

# Test 8: Get resolved gaps (NEW in Phase 2)
echo "8. Obtendo gaps resolvidos (NOVO Fase 2)..."
curl -s -X GET "$API_URL/gaps/user/$USER_ID/resolved?days=30" | jq '.'
echo ""

# Test 9: Get updated user profile
echo "9. Obtendo perfil atualizado do usuário..."
curl -s -X GET "$API_URL/analysis/profile/$USER_ID" | jq '.'
echo ""

# Test 10: Long Python function (should trigger LONG_FUNCTION)
echo "10. Testando função Python longa..."
LONG_PYTHON_CODE="def long_function():"
for i in {1..55}; do
  LONG_PYTHON_CODE="$LONG_PYTHON_CODE\n    print('Line $i')"
done

curl -s -X POST "$API_URL/analysis/analyze" \
  -H "Content-Type: application/json" \
  -H "X-User-Id: $USER_ID" \
  -d "{
    \"code\": \"$LONG_PYTHON_CODE\",
    \"language\": \"Python\",
    \"fileName\": \"long_function.py\"
  }" | jq '.'
echo ""

echo "✅ Testes da Fase 2 concluídos!"
echo ""
echo "🆕 Novas funcionalidades testadas:"
echo "   - Detectores Python e JavaScript"
echo "   - Sistema de gaps com lifecycle"
echo "   - APIs de gaps e katas"
echo "   - Correlação multi-linguagem"
echo ""
echo "Para ver o Swagger UI: http://localhost:5000/swagger"