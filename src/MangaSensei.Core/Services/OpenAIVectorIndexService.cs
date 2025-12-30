using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text;
using System.Net.Http.Headers;

namespace MangaSensei.Core.Services;

public class OpenAIVectorIndexService : IVectorIndexService
{
    private readonly HttpClient _httpClient;
    private readonly IDocumentChunkRepository _chunkRepository;
    private readonly ILogger<OpenAIVectorIndexService> _logger;
    private readonly string _apiKey;
    private readonly string _embeddingModel;

    public OpenAIVectorIndexService(
        HttpClient httpClient,
        IDocumentChunkRepository chunkRepository,
        ILogger<OpenAIVectorIndexService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _chunkRepository = chunkRepository;
        _logger = logger;
        _apiKey = configuration["OpenAI:ApiKey"] ?? throw new ArgumentException("OpenAI API key not configured");
        _embeddingModel = configuration["OpenAI:EmbeddingModel"] ?? "text-embedding-ada-002";
        
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task IndexChunksAsync(List<DocumentChunk> chunks)
    {
        try
        {
            foreach (var chunk in chunks)
            {
                if (chunk.Embedding == null || chunk.Embedding.Length == 0)
                {
                    chunk.Embedding = await GenerateEmbeddingAsync(chunk.Content);
                }
            }

            await _chunkRepository.AddRangeAsync(chunks);
            
            _logger.LogInformation("Indexed {ChunkCount} chunks with OpenAI embeddings", chunks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing chunks with OpenAI");
            throw;
        }
    }

    public async Task<List<DocumentChunk>> SearchSimilarAsync(float[] queryEmbedding, int maxResults = 50)
    {
        try
        {
            var allChunks = await _chunkRepository.GetAllAsync();
            
            var similarities = allChunks.Select(chunk => new
            {
                Chunk = chunk,
                Similarity = CalculateCosineSimilarity(queryEmbedding, chunk.Embedding)
            })
            .Where(x => x.Similarity > 0.3)
            .OrderByDescending(x => x.Similarity)
            .Take(maxResults)
            .ToList();

            var results = similarities.Select(s =>
            {
                s.Chunk.RelevanceScore = s.Similarity;
                return s.Chunk;
            }).ToList();

            _logger.LogInformation("Found {ResultCount} similar chunks using OpenAI embeddings", results.Count);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching similar chunks with OpenAI");
            return new List<DocumentChunk>();
        }
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        try
        {
            var requestBody = new
            {
                input = text,
                model = _embeddingModel
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/embeddings", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"OpenAI Embeddings API error: {response.StatusCode} - {errorContent}");
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<OpenAIEmbeddingResponse>(responseJson);

            var embedding = result?.Data?.FirstOrDefault()?.Embedding;
            if (embedding == null || embedding.Length == 0)
            {
                throw new InvalidOperationException("No embedding returned from OpenAI API");
            }

            return embedding;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating OpenAI embedding for text: {Text}", text[..Math.Min(100, text.Length)]);
            throw;
        }
    }

    private double CalculateCosineSimilarity(float[] vector1, float[] vector2)
    {
        if (vector1.Length != vector2.Length) return 0;

        var dotProduct = vector1.Zip(vector2, (a, b) => a * b).Sum();
        var magnitude1 = Math.Sqrt(vector1.Sum(x => x * x));
        var magnitude2 = Math.Sqrt(vector2.Sum(x => x * x));

        if (magnitude1 == 0 || magnitude2 == 0) return 0;

        return dotProduct / (magnitude1 * magnitude2);
    }
}

public class OpenAIEmbeddingResponse
{
    public OpenAIEmbeddingData[]? Data { get; set; }
}

public class OpenAIEmbeddingData
{
    public float[]? Embedding { get; set; }
}