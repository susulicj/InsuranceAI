using InsuranceAI.Application.Interfaces;
using InsuranceAI.Infrastructure.AI;

namespace InsuranceAI.Tests.Services;

public class EmbeddingServiceTests
{
    [Fact]
    public async Task GenerateEmbeddingAsync_ShouldReturn768Values()
    {
        // Arrange
        using var httpClient = new HttpClient();

        IEmbeddingService embeddingService =
            new OllamaEmbeddingService(httpClient);

        var text = "Insurance policy covers fire damage.";

        // Act
        var embedding = await embeddingService.GenerateEmbeddingAsync(text);
        Console.WriteLine($"Broj dimenzija: {embedding.Length}");
        Console.WriteLine("Embedding:");
        Console.WriteLine(string.Join(", ", embedding));
        // Assert
        Assert.NotNull(embedding);
        Assert.Equal(768, embedding.Length);
    }
}