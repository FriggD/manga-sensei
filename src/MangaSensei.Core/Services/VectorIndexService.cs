using MangaSensei.Core.Domain;
using MangaSensei.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MangaSensei.Core.Services;

public class VectorIndexService : IVectorIndexService
{
    private readonly HttpClient _httpClient;
    private readonly IDocumentChunkRepository _chunkRepository;
    private readonly ILogger<VectorIndexService> _logger;
    private readonly string _embeddingApiUrl;

    public VectorIndexService(
        HttpClient httpClient,
        IDocumentChunkRepository chunkRepository,
        ILogger<VectorIndexService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _chunkRepository = chunkRepository;
        _logger = logger;
        _embeddingApiUrl = configuration["EmbeddingService:Url"] ?? "http://localhost:8000";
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

            // Store chunks with embeddings in database
            await _chunkRepository.AddRangeAsync(chunks);
            
            _logger.LogInformation("Indexed {ChunkCount} chunks successfully", chunks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing chunks");
            throw;
        }
    }

    public async Task<List<DocumentChunk>> SearchSimilarAsync(float[] queryEmbedding, int maxResults = 50)
    {
        try
        {
            // Get all chunks from database (in production, use vector database)
            var allChunks = await _chunkRepository.GetAllAsync();
            
            // Calculate similarities
            var similarities = allChunks.Select(chunk => new
            {
                Chunk = chunk,
                Similarity = CalculateCosineSimilarity(queryEmbedding, chunk.Embedding)
            })
            .Where(x => x.Similarity > 0.3) // Minimum similarity threshold
            .OrderByDescending(x => x.Similarity)
            .Take(maxResults)
            .ToList();

            // Update relevance scores
            var results = similarities.Select(s =>
            {
                s.Chunk.RelevanceScore = s.Similarity;
                return s.Chunk;
            }).ToList();

            _logger.LogInformation("Found {ResultCount} similar chunks", results.Count);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching similar chunks");
            return new List<DocumentChunk>();
        }
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        try
        {
            // For now, return mock embedding
            // In production, integrate with OpenAI Embeddings API or similar
            var mockEmbedding = GenerateMockEmbedding(text);
            
            await Task.Delay(10); // Simulate API call
            
            return mockEmbedding;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embedding for text: {Text}", text[..Math.Min(100, text.Length)]);
            throw;
        }
    }

    private float[] GenerateMockEmbedding(string text)
    {
        // Generate deterministic mock embedding based on text content
        var hash = text.GetHashCode();
        var random = new Random(hash);
        var embedding = new float[1536]; // OpenAI embedding dimension
        
        for (int i = 0; i < embedding.Length; i++)
        {
            embedding[i] = (float)(random.NextDouble() * 2 - 1); // Range [-1, 1]
        }
        
        // Normalize the vector
        var magnitude = Math.Sqrt(embedding.Sum(x => x * x));
        if (magnitude > 0)
        {
            for (int i = 0; i < embedding.Length; i++)
            {
                embedding[i] /= (float)magnitude;
            }
        }
        
        return embedding;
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

    // Real implementation would integrate with OpenAI API
    private async Task<float[]> CallEmbeddingAPIAsync(string text)
    {
        var request = new
        {
            input = text,
            model = "text-embedding-ada-002"
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{_embeddingApiUrl}/embeddings", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<EmbeddingResponse>(responseJson);

        return result?.Data?.FirstOrDefault()?.Embedding ?? Array.Empty<float>();
    }

    private class EmbeddingResponse
    {
        public EmbeddingData[]? Data { get; set; }
    }

    private class EmbeddingData
    {
        public float[]? Embedding { get; set; }
    }
}