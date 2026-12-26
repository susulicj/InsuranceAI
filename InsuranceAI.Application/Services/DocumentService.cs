using InsuranceAI.Application.DTOs.InsurancePolicy;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IFileStorageService _fileStorageService;
    private readonly IPolicyRepository _policyRepository;

    public DocumentService(
        IFileStorageService fileStorageService,
        IPolicyRepository policyRepository)
    {
        _fileStorageService = fileStorageService;
        _policyRepository = policyRepository;
    }

    public async Task<InsurancePolicyDto> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);

        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only PDF files are allowed.");
        }
    
        if (contentType != "application/pdf")
        {
            throw new InvalidOperationException("Invalid file content type.");
        }
     
        if (!fileStream.CanSeek)
        {
            throw new InvalidOperationException("File stream must support seeking.");
        }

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
          
            var policy = new InsurancePolicy
            {
                Id = Guid.NewGuid(),
                FileName = safeFileName,
                FilePath = filePath,
                ContentType = contentType,
                UserId = userId,
                UploadedAt = DateTime.UtcNow
            };


            var createdPolicy = await _policyRepository.CreateAsync(policy);

            return new InsurancePolicyDto
            {
                Id = createdPolicy.Id,
                FileName = createdPolicy.FileName,
                FilePath = createdPolicy.FilePath,
                ContentType = createdPolicy.ContentType,
                UploadedAt = createdPolicy.UploadedAt,
                UserId = createdPolicy.UserId
            };
        }
        catch
        {
            await _fileStorageService.DeleteAsync(filePath, cancellationToken);
            throw;
        }
    }
}