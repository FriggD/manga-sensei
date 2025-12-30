@echo off
echo 📦 Instalando Context7 MCP...

echo Verificando Node.js...
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js não encontrado. Instalando via winget...
    winget install OpenJS.NodeJS
    echo ✅ Node.js instalado. Reinicie o terminal e execute novamente.
    pause
    exit /b 1
)

echo ✅ Node.js encontrado
echo Instalando Context7 MCP...
npx -y @upstash/context7-mcp --help

echo ✅ Context7 MCP configurado!
echo Agora você pode usar a API Key: ctx7sk-6a4b64a6-fbba-4f28-8f9b-06e4d07a83be