@echo off
echo 🧪 Testando Context7 API...

curl -X POST "https://api.context7.com/v1/chat/completions" ^
  -H "Authorization: Bearer ctx7sk-6a4b64a6-fbba-4f28-8f9b-06e4d07a83be" ^
  -H "Content-Type: application/json" ^
  -d "{\"model\": \"gpt-4\", \"messages\": [{\"role\": \"user\", \"content\": \"Analise este codigo C# e identifique problemas: public class Test { public void Method() { string s = null; s.ToString(); } }\"}], \"max_tokens\": 500, \"temperature\": 0.7}"

echo.
echo ✅ Teste concluído!