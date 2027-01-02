using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using InsuranceAI.Application.DTOs.DocumentProcessing;
using InsuranceAI.Application.Interfaces;

namespace InsuranceAI.Infrastructure.Docling;

public class DoclingDocumentProcessor : IDocumentProcessor
{
    private readonly HttpClient _httpClient;

    public DoclingDocumentProcessor(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProcessedDocumentDto> ProcessAsync(
        Stream pdfStream,
        CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent();

        using var fileContent = new StreamContent(pdfStream);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue("application/pdf");

        content.Add(fileContent, "file", "document.pdf");

        using var response = await _httpClient.PostAsync(
            "/extract",
            content,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ProcessedDocumentDto>(
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            },
            cancellationToken);

        return result ?? throw new InvalidOperationException(
            "Docling service returned an empty response.");
    }
}