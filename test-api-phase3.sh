#!/bin/bash

# MangaSensei Phase 3 API Test Script
# Tests RAG system, document ingestion, and LLM explanations

BASE_URL="http://localhost:5000/api"

echo "=== MangaSensei Phase 3 API Tests ==="
echo "Testing RAG system and document ingestion..."
echo

# Test 1: Upload a document
echo "1. Testing document upload..."
curl -X POST "$BASE_URL/documents/upload" \
  -F "file=@test-document.md" \
  -F "author=Test Author" \
  -F "sourceUrl=https://example.com/doc" \
  -H "Content-Type: multipart/form-data" | jq '.'
echo

# Test 2: List documents
echo "2. Testing document listing..."
curl -X GET "$BASE_URL/documents" | jq '.'
echo

# Test 3: Get document details
echo "3. Testing document details..."
DOCUMENT_ID=$(curl -s -X GET "$BASE_URL/documents" | jq -r '.[0].id // empty')
if [ ! -z "$DOCUMENT_ID" ]; then
  curl -X GET "$BASE_URL/documents/$DOCUMENT_ID" | jq '.'
else
  echo "No documents found to test details"
fi
echo

# Test 4: Validate context for explanation
echo "4. Testing context validation..."
curl -X POST "$BASE_URL/explanations/validate-context" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "test-user-123",
    "concepts": ["ASYNC_FLOW", "ERROR_HANDLING"],
    "language": "CSharp",
    "query": "How to handle exceptions in async methods?"
  }' | jq '.'
echo

# Test 5: Generate explanation
echo "5. Testing explanation generation..."
curl -X POST "$BASE_URL/explanations/generate" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "test-user-123",
    "concepts": ["ASYNC_FLOW"],
    "language": "CSharp",
    "query": "Explain async/await pattern",
    "objective": "Explain async/await for intermediate developer",
    "format": "explanation",
    "maxLength": 300,
    "includeExamples": true
  }' | jq '.'
echo

# Test 6: Test with insufficient context
echo "6. Testing fallback for insufficient context..."
curl -X POST "$BASE_URL/explanations/generate" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "test-user-123",
    "concepts": ["QUANTUM_COMPUTING"],
    "language": "CSharp",
    "query": "Explain quantum algorithms",
    "objective": "Explain quantum computing concepts"
  }' | jq '.'
echo

# Test 7: Test existing gap integration
echo "7. Testing gap integration with explanations..."
curl -X POST "$BASE_URL/explanations/generate" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "test-user-123",
    "concepts": ["ERROR_HANDLING"],
    "language": "CSharp",
    "query": "How to improve my exception handling based on detected gaps?",
    "objective": "Address specific gaps in error handling"
  }' | jq '.'
echo

echo "=== Phase 3 Tests Complete ==="
echo
echo "Expected behaviors:"
echo "- Document upload should process and create chunks"
echo "- Context validation should return availability info"
echo "- Explanations should be grounded in uploaded documents"
echo "- Fallback should trigger for unavailable concepts"
echo "- All responses should include quality metrics"
echo