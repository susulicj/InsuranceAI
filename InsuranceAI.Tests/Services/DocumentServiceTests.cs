
using InsuranceAI.Application.DTOs.DocumentProcessing;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Application.Services;
using InsuranceAI.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace InsuranceAI.Tests.Services;

public class DocumentServiceTests
{
    private readonly Mock<IFileStorageService> _fileStorageMock;
    private readonly Mock<IPolicyRepository> _policyRepositoryMock;
    private readonly Mock<IDocumentProcessor> _documentProcessorMock;
    private readonly Mock<ILogger<DocumentService>> _loggerMock;
    private readonly DocumentService _documentService;

    public DocumentServiceTests()
    {
        _fileStorageMock = new Mock<IFileStorageService>();
        _policyRepositoryMock = new Mock<IPolicyRepository>();
        _documentProcessorMock = new Mock<IDocumentProcessor>();
        _loggerMock = new Mock<ILogger<DocumentService>>();

        _documentService = new DocumentService(
            _fileStorageMock.Object,
            _policyRepositoryMock.Object,
            _documentProcessorMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task UploadAsync_WithValidPdf_ShouldSavePolicyAndChunks()
    {
        // Arrange
        var userId = Guid.NewGuid();

        using var stream = new MemoryStream(
            System.Text.Encoding.ASCII.GetBytes("%PDF-test content"));

        _fileStorageMock
            .Setup(storage => storage.SaveAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test.pdf");

        _documentProcessorMock
            .Setup(processor => processor.ProcessAsync(
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProcessedDocumentDto
            {
                Chunks = new List<ProcessedDocumentChunkDto>
                {
                    new()
                    {
                        Index = 0,
                        Content = "Text from page 1",
                        PageNumbers = new List<int> { 1 },
                        Headings = new List<string> { "Introduction" },
                        ContainsText = true
                    },
                    new()
                    {
                        Index = 1,
                        Content = "Text from page 2",
                        PageNumbers = new List<int> { 2 },
                        ContainsText = true
                    }
                }
            });

        _policyRepositoryMock
            .Setup(repo => repo.CreateAsync(
                It.IsAny<InsurancePolicy>()))
            .ReturnsAsync((InsurancePolicy policy) => policy);

        // Act
        var result = await _documentService.UploadAsync(
            stream,
            "test.pdf",
            "application/pdf",
            userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test.pdf", result.FileName);
        Assert.Equal("uploads/test.pdf", result.FilePath);
        Assert.Equal(userId, result.UserId);

        _policyRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<InsurancePolicy>()),
            Times.Once);

        _policyRepositoryMock.Verify(
            repo => repo.AddChunksAsync(
                It.Is<IEnumerable<DocumentChunk>>(
                    chunks => chunks.Count() == 2)),
            Times.Once);
    }

    [Fact]
    public async Task UploadAsync_WithInvalidExtension_ShouldThrowException()
    {
        var userId = Guid.NewGuid();

        using var stream = new MemoryStream(
            System.Text.Encoding.ASCII.GetBytes("Some text"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _documentService.UploadAsync(
                stream, "document.txt", "text/plain", userId));

        Assert.Equal("Only PDF files are allowed.", exception.Message);

        _fileStorageMock.Verify(
            storage => storage.SaveAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UploadAsync_WithInvalidContentType_ShouldThrowException()
    {
        var userId = Guid.NewGuid();

        using var stream = new MemoryStream(
            System.Text.Encoding.ASCII.GetBytes("%PDF-test"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _documentService.UploadAsync(
                stream, "document.pdf", "text/plain", userId));

        Assert.Equal("Invalid file content type.", exception.Message);
    }

    [Fact]
    public async Task UploadAsync_WithInvalidPdfSignature_ShouldThrowException()
    {
        var userId = Guid.NewGuid();

        using var stream = new MemoryStream(
            System.Text.Encoding.ASCII.GetBytes("NOT-A-PDF"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _documentService.UploadAsync(
                stream, "document.pdf", "application/pdf", userId));

        Assert.Equal(
            "The uploaded file is not a valid PDF.",
            exception.Message);

        _fileStorageMock.Verify(
            storage => storage.SaveAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UploadAsync_WhenDocumentProcessingFails_ShouldDeleteSavedFile()
    {
        var userId = Guid.NewGuid();

        using var stream = new MemoryStream(
            System.Text.Encoding.ASCII.GetBytes("%PDF-test"));

        _fileStorageMock
            .Setup(storage => storage.SaveAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test.pdf");

        _documentProcessorMock
            .Setup(processor => processor.ProcessAsync(
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("PDF processing failed."));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _documentService.UploadAsync(
                stream, "test.pdf", "application/pdf", userId));

        _fileStorageMock.Verify(
            storage => storage.DeleteAsync(
                "uploads/test.pdf",
                It.IsAny<CancellationToken>()),
            Times.Once);

        _policyRepositoryMock.Verify(
            repo => repo.CreateAsync(It.IsAny<InsurancePolicy>()),
            Times.Never);
    }

    [Fact]
    public async Task UploadAsync_WhenDatabaseSaveFails_ShouldDeleteSavedFile()
    {
        var userId = Guid.NewGuid();

        using var stream = new MemoryStream(
            System.Text.Encoding.ASCII.GetBytes("%PDF-test"));

        _fileStorageMock
            .Setup(storage => storage.SaveAsync(
                It.IsAny<Stream>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test.pdf");

        _documentProcessorMock
            .Setup(processor => processor.ProcessAsync(
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProcessedDocumentDto
            {
                Chunks = new List<ProcessedDocumentChunkDto>
                {
                    new()
                    {
                        Index = 0,
                        Content = "Extracted text",
                        PageNumbers = new List<int> { 1 },
                        ContainsText = true
                    }
                }
            });

        _policyRepositoryMock
            .Setup(repo => repo.CreateAsync(
                It.IsAny<InsurancePolicy>()))
            .ThrowsAsync(new Exception("Database error."));

        await Assert.ThrowsAsync<Exception>(
            () => _documentService.UploadAsync(
                stream, "test.pdf", "application/pdf", userId));

        _fileStorageMock.Verify(
            storage => storage.DeleteAsync(
                "uploads/test.pdf",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
