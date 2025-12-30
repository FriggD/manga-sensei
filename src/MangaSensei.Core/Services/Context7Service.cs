using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace MangaSensei.Core.Services;

public class Context7Service : IContext7Service
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<Context7Service> _logger;

    public Context7Service(IHttpClientFactory httpClientFactory, ILogger<Context7Service> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<string> AnalyzeCodeAsync(string code, string language)
    {
        try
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

            return await CallContext7ApiAsync(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao analisar código com Context7");
            throw;
        }
    }

    public async Task<string> GenerateExplanationAsync(string concept, string userLevel)
    {
        try
        {
            var prompt = $@"
Explique o conceito '{concept}' para um desenvolvedor de nível {userLevel}.
Use linguagem clara, exemplos práticos e foque no que é mais importante para esse nível.
Mantenha a explicação concisa mas completa.";

            return await CallContext7ApiAsync(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar explicação com Context7");
            throw;
        }
    }

    public async Task<string> CreateKataAsync(string gap, string difficulty)
    {
        try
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

            return await CallContext7ApiAsync(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar kata com Context7");
            throw;
        }
    }

    private async Task<string> CallContext7ApiAsync(string prompt)
    {
        var client = _httpClientFactory.CreateClient("Context7");
        
        var requestBody = new
        {
            model = "gpt-4",
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            max_tokens = 1000,
            temperature = 0.7
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/v1/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Context7 API error: {StatusCode} - {Content}", response.StatusCode, errorContent);
            throw new HttpRequestException($"Context7 API returned {response.StatusCode}: {errorContent}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        var responseObj = JsonSerializer.Deserialize<JsonElement>(responseContent);
        
        return responseObj.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
    }
}