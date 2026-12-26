using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace InsuranceAI.Infrastructure.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _uploadDirectory;
    private readonly string _contentRootPath;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _contentRootPath = environment.ContentRootPath;
        _uploadDirectory = Path.Combine(_contentRootPath, "uploads");
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_uploadDirectory);

        var storedFileName = $"{Guid.NewGuid()}.pdf";

        var fullPath = Path.Combine(_uploadDirectory, storedFileName);

        await using var outputStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        await fileStream.CopyToAsync(outputStream, cancellationToken);

        return Path.Combine("uploads", storedFileName);
    }

    public Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.GetFullPath(
            Path.Combine(_contentRootPath, filePath));

        var uploadRoot = Path.GetFullPath(_uploadDirectory)
            + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(uploadRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Invalid file path.");

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}