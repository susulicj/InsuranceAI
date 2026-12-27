using System.Net.Http.Json;
using System.Text.Json.Serialization;
using InsuranceAI.Application.Interfaces;

namespace InsuranceAI.Infrastructure.AI;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;

    public OllamaEmbeddingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://localhost:11434/");
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException(
                "Text cannot be empty.",
                nameof(text));

        var request = new EmbeddingRequest
        {
            Model = "nomic-embed-text",
            Input = text
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<EmbeddingResponse>();

        return result?.Embeddings.FirstOrDefault()
            ?? throw new InvalidOperationException(
                "Ollama returned an empty embedding.");
    }

    private class EmbeddingRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("input")]
        public string Input { get; set; } = string.Empty;
    }

    private class EmbeddingResponse
    {
        [JsonPropertyName("embeddings")]
        public List<float[]> Embeddings { get; set; } = new();
    }
}