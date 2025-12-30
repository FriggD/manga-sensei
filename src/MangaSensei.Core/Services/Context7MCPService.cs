using System.Diagnostics;
using System.Text.Json;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MangaSensei.Core.Services;

public class Context7MCPService : IContext7Service
{
    private readonly ILogger<Context7MCPService> _logger;
    private readonly string _apiKey;

    public Context7MCPService(ILogger<Context7MCPService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _apiKey = configuration["Context7:ApiKey"] ?? throw new ArgumentException("Context7 API key not configured");
    }

    public async Task<string> AnalyzeCodeAsync(string code, string language)
    {
        var prompt = $@"
Analise este código {language} e identifique:
1. Padrões problemáticos
2. Más práticas  
3. Oportunidades de melhoria
4. Gaps de conhecimento do desenvolvedor

Código:
```{language}
{code}
```

Responda em formato JSON com: patterns, issues, improvements, gaps.";

        return await CallMCPAsync(prompt);
    }

    public async Task<string> GenerateExplanationAsync(string concept, string userLevel)
    {
        var prompt = $@"
Explique o conceito '{concept}' para um desenvolvedor de nível {userLevel}.
Use linguagem clara, exemplos práticos e foque no que é mais importante para esse nível.
Mantenha a explicação concisa mas completa.";

        return await CallMCPAsync(prompt);
    }

    public async Task<string> CreateKataAsync(string gap, string difficulty)
    {
        var prompt = $@"
Crie um kata de programação focado no gap: '{gap}'.
Dificuldade: {difficulty}

O kata deve incluir:
1. Descrição clara do problema
2. Exemplos de entrada e saída
3. Critérios de validação
4. Dicas para resolução

Formato JSON: {{""title"": """", ""description"": """", ""examples"": [], ""validation"": """", ""hints"": []}}";

        return await CallMCPAsync(prompt);
    }

    private async Task<string> CallMCPAsync(string prompt)
    {
        try
        {
            // Criar processo npx para executar o Context7 MCP
            var startInfo = new ProcessStartInfo
            {
                FileName = "C:\\Program Files\\nodejs\\npx.cmd",
                Arguments = $"-y @upstash/context7-mcp --api-key {_apiKey}",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };
            process.Start();

            // Enviar requisição MCP
            var request = new
            {
                jsonrpc = "2.0",
                id = 1,
                method = "tools/call",
                @params = new
                {
                    name = "chat",
                    arguments = new
                    {
                        message = prompt
                    }
                }
            };

            var requestJson = JsonSerializer.Serialize(request);
            await process.StandardInput.WriteLineAsync(requestJson);
            await process.StandardInput.FlushAsync();
            process.StandardInput.Close();

            // Ler resposta
            var response = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                _logger.LogError("Context7 MCP process failed: {Error}", error);
                return "Erro ao processar solicitação via Context7";
            }

            // Parse da resposta MCP
            var mcpResponse = JsonSerializer.Deserialize<JsonElement>(response);
            if (mcpResponse.TryGetProperty("result", out var result) &&
                result.TryGetProperty("content", out var content))
            {
                return content.GetString() ?? "Resposta vazia do Context7";
            }

            return response; // Fallback para resposta bruta
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao chamar Context7 via MCP");
            return "Erro interno ao processar solicitação";
        }
    }
}