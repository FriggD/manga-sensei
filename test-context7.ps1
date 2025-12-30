#!/usr/bin/env pwsh

# Test Context7 MCP Service
Write-Host "Testing Context7 MCP Service..." -ForegroundColor Green

# Test if Node.js is available
try {
    $nodeVersion = node --version
    Write-Host "Node.js version: $nodeVersion" -ForegroundColor Yellow
} catch {
    Write-Host "Node.js not found. Please install Node.js first." -ForegroundColor Red
    exit 1
}

# Test if npx is available
try {
    $npxVersion = npx --version
    Write-Host "npx version: $npxVersion" -ForegroundColor Yellow
} catch {
    Write-Host "npx not found. Please install npm/npx first." -ForegroundColor Red
    exit 1
}

# Test Context7 MCP package
Write-Host "Testing Context7 MCP package..." -ForegroundColor Green

$env:CONTEXT7_API_KEY = "ctx7sk-6a4b64a6-fbba-4f28-8f9b-06e4d07a83be"

# Create a simple test
$testInput = @"
{
    "jsonrpc": "2.0",
    "id": 1,
    "method": "tools/list",
    "params": {}
}
"@

Write-Host "Test input:" -ForegroundColor Cyan
Write-Host $testInput

# Try to run the MCP server
try {
    Write-Host "Running Context7 MCP server..." -ForegroundColor Green
    $result = echo $testInput | npx @upstash/context7-mcp
    Write-Host "Result:" -ForegroundColor Cyan
    Write-Host $result
} catch {
    Write-Host "Error running Context7 MCP: $_" -ForegroundColor Red
}

Write-Host "Test completed." -ForegroundColor Green