using InsuranceAI.Application.Interfaces;
using Microsoft.Extensions.AI;

namespace InsuranceAI.Infrastructure.AI;

public class OllamaAIService : IAIService
{
    private readonly IChatClient _chatClient;

    public OllamaAIService(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<string> GenerateResponseAsync(string prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException(
                "Prompt cannot be empty.",
                nameof(prompt));

        var response = await _chatClient.GetResponseAsync(prompt);

        return response.Text
            ?? throw new InvalidOperationException(
                "The AI model returned an empty response.");
    }
}