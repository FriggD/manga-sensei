# Teste Context7 API
Write-Host "🧪 Testando Context7 API..." -ForegroundColor Green

$apiKey = "ctx7sk-6a4b64a6-fbba-4f28-8f9b-06e4d07a83be"
$baseUrl = "https://api.context7.com/v1/chat/completions"

$headers = @{
    "Authorization" = "Bearer $apiKey"
    "Content-Type" = "application/json"
}

$body = @{
    model = "gpt-4"
    messages = @(
        @{
            role = "user"
            content = "Analise este código C# e identifique problemas: public class Test { public void Method() { string s = null; s.ToString(); } }"
        }
    )
    max_tokens = 500
    temperature = 0.7
} | ConvertTo-Json -Depth 10

try {
    Write-Host "📡 Fazendo chamada para Context7..." -ForegroundColor Yellow
    $response = Invoke-RestMethod -Uri $baseUrl -Method Post -Headers $headers -Body $body -TimeoutSec 30
    
    Write-Host "✅ Sucesso! Resposta:" -ForegroundColor Green
    Write-Host $response.choices[0].message.content -ForegroundColor White
    
    Write-Host "`n📊 Detalhes da resposta:" -ForegroundColor Cyan
    Write-Host "Modelo: $($response.model)" -ForegroundColor Gray
    Write-Host "Tokens usados: $($response.usage.total_tokens)" -ForegroundColor Gray
    
} catch {
    Write-Host "❌ Erro:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode
        Write-Host "Status Code: $statusCode" -ForegroundColor Red
        
        try {
            $errorStream = $_.Exception.Response.GetResponseStream()
            $reader = New-Object System.IO.StreamReader($errorStream)
            $errorBody = $reader.ReadToEnd()
            Write-Host "Erro detalhado: $errorBody" -ForegroundColor Red
        } catch {
            Write-Host "Não foi possível ler detalhes do erro" -ForegroundColor Red
        }
    }
}

Write-Host "`n🎯 Teste concluído!" -ForegroundColor Green