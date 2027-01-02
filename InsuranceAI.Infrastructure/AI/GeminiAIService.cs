
using System.Net.Http.Json;
using System.Text.Json;
using InsuranceAI.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InsuranceAI.Infrastructure.AI;

public class GeminiAIService : IAIService
{
    private readonly HttpClient _httpClient;

    private const string Model = "gemini-3.5-flash-lite";
    private const int MaxOutputTokens = 8192;

    public GeminiAIService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _httpClient.BaseAddress = new Uri(
            "https://generativelanguage.googleapis.com/");

        var apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API key is not configured.");

        _httpClient.DefaultRequestHeaders.Add(
            "x-goog-api-key",
            apiKey);
    }

    public async Task<string> GenerateResponseAsync(string prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException(
                "Prompt cannot be empty.",
                nameof(prompt));

        var request = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                maxOutputTokens = MaxOutputTokens,
                temperature = 0.2
            }
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"v1beta/models/{Model}:generateContent",
            request);

        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini API error ({(int)response.StatusCode}): {responseContent}");
        }

        using var json = JsonDocument.Parse(responseContent);

        var candidate = json.RootElement
            .GetProperty("candidates")[0];

        var finishReason = candidate
            .GetProperty("finishReason")
            .GetString();

        if (finishReason == "MAX_TOKENS")
        {
            throw new InvalidOperationException(
                "Gemini stopped generating because the maximum output token limit was reached.");
        }

        var answer = candidate
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return answer
            ?? throw new InvalidOperationException(
                "Gemini returned an empty response.");
    }
}
