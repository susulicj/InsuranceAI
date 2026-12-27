using InsuranceAI.Application.DTOs.InsurancePolicy;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;
using Microsoft.Extensions.Logging;
namespace InsuranceAI.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IFileStorageService _fileStorageService;
    private readonly IPolicyRepository _policyRepository;
    private readonly IPdfTextExtractor _pdfTextExtractor;
    private readonly ILogger<DocumentService> _logger;

    public DocumentService(
        IFileStorageService fileStorageService,
        IPolicyRepository policyRepository,
        IPdfTextExtractor pdfTextExtractor,
        ILogger<DocumentService> logger)
    {
        _fileStorageService = fileStorageService;
        _policyRepository = policyRepository;
        _pdfTextExtractor = pdfTextExtractor;
        _logger = logger;
    }

    
    
    public async Task<InsurancePolicyDto> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting PDF upload for user {UserId}.", userId);

        var extension = Path.GetExtension(fileName);

        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Only PDF files are allowed.");

        if (contentType != "application/pdf")
            throw new InvalidOperationException("Invalid file content type.");

        if (!fileStream.CanSeek)
            throw new InvalidOperationException("File stream must support seeking.");

        var originalPosition = fileStream.Position;
        var header = new byte[5];

        var bytesRead = await fileStream.ReadAsync(
            header.AsMemory(0, 5),
            cancellationToken);

        fileStream.Position = originalPosition;

        if (bytesRead != 5 ||
            System.Text.Encoding.ASCII.GetString(header) != "%PDF-")
        {
            throw new InvalidOperationException("The uploaded file is not a valid PDF.");
        }

        var safeFileName = Path.GetFileName(fileName);

        var filePath = await _fileStorageService.SaveAsync(
            fileStream,
            safeFileName,
            cancellationToken);

        try
        {
       
            fileStream.Position = 0;

            var pagesText = await _pdfTextExtractor.ExtractTextByPagesAsync(
                fileStream,
                cancellationToken);

            var policy = new InsurancePolicy
            {
                Id = Guid.NewGuid(),
                FileName = safeFileName,
                FilePath = filePath,
                ContentType = contentType,
                UserId = userId,
                UploadedAt = DateTime.UtcNow
            };

            var pages = pagesText
                .Select((text, index) => new DocumentPage
                {
                    Id = Guid.NewGuid(),
                    InsurancePolicyId = policy.Id,
                    PageNumber = index + 1,
                    Text = text
                })
                .ToList();

            await _policyRepository.CreateWithPagesAsync(policy, pages);

            _logger.LogInformation("PDF {FileName} uploaded successfully for user {UserId}.", safeFileName, userId);

            return new InsurancePolicyDto
            {
                Id = policy.Id,
                FileName = policy.FileName,
                FilePath = policy.FilePath,
                ContentType = policy.ContentType,
                UploadedAt = policy.UploadedAt,
                UserId = policy.UserId
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to process PDF {FileName} for user {UserId}.",
                safeFileName,
                userId);

            await _fileStorageService.DeleteAsync(filePath, cancellationToken);

            throw;
        }
    }


}