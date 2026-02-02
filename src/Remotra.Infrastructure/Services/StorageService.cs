using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Remotra.Core.Interfaces.Services;

namespace Remotra.Infrastructure.Services;

public class StorageService : IStorageService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<StorageService> _logger;
    private readonly string _basePath;
    private readonly string _baseUrl;

    public StorageService(IConfiguration configuration, ILogger<StorageService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        _basePath = configuration["Storage:LocalPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        _baseUrl = configuration["Storage:BaseUrl"] ?? "/uploads";

        // Normalize the base path for consistent comparison
        _basePath = Path.GetFullPath(_basePath);

        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder, CancellationToken cancellationToken = default)
    {
        // Sanitize folder and filename to prevent path traversal
        var sanitizedFolder = SanitizePathSegment(folder);
        var sanitizedFileName = SanitizePathSegment(fileName);

        var folderPath = Path.Combine(_basePath, sanitizedFolder);

        // Verify the path is within bounds
        if (!IsPathWithinBounds(folderPath))
        {
            _logger.LogWarning("Attempted path traversal attack. Folder: {Folder}", folder);
            throw new InvalidOperationException("Invalid folder path");
        }

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var uniqueFileName = $"{Guid.NewGuid()}_{sanitizedFileName}";
        var filePath = Path.Combine(folderPath, uniqueFileName);

        // Double-check final path is within bounds
        if (!IsPathWithinBounds(filePath))
        {
            _logger.LogWarning("Attempted path traversal attack. FilePath: {FilePath}", filePath);
            throw new InvalidOperationException("Invalid file path");
        }

        await using var fileStreamOutput = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(fileStreamOutput, cancellationToken);

        _logger.LogInformation("File uploaded: {FilePath}", filePath);

        return $"{_baseUrl}/{sanitizedFolder}/{uniqueFileName}";
    }

    public async Task<string> UploadImageAsync(Stream imageStream, string fileName, string folder, int? maxWidth = null, int? maxHeight = null, CancellationToken cancellationToken = default)
    {
        // Validate image content type
        // For production, implement image resizing with ImageSharp
        return await UploadFileAsync(imageStream, fileName, "image/*", folder, cancellationToken);
    }

    public async Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(fileUrl))
            return;

        var filePath = GetSafeFilePath(fileUrl);
        if (filePath == null)
        {
            _logger.LogWarning("Attempted to delete file outside bounds: {FileUrl}", fileUrl);
            return;
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            _logger.LogInformation("File deleted: {FilePath}", filePath);
        }

        await Task.CompletedTask;
    }

    public async Task<Stream?> GetFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(fileUrl))
            return null;

        var filePath = GetSafeFilePath(fileUrl);
        if (filePath == null)
        {
            _logger.LogWarning("Attempted to access file outside bounds: {FileUrl}", fileUrl);
            return null;
        }

        if (!File.Exists(filePath))
            return null;

        return await Task.FromResult<Stream>(new FileStream(filePath, FileMode.Open, FileAccess.Read));
    }

    public string GetPublicUrl(string filePath)
    {
        var sanitized = SanitizePathSegment(filePath);
        return $"{_baseUrl}/{sanitized}";
    }

    public async Task<bool> FileExistsAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(fileUrl))
            return false;

        var filePath = GetSafeFilePath(fileUrl);
        if (filePath == null)
            return false;

        return await Task.FromResult(File.Exists(filePath));
    }

    /// <summary>
    /// Converts a file URL to a safe file path, returning null if path traversal is detected.
    /// </summary>
    private string? GetSafeFilePath(string fileUrl)
    {
        var relativePath = fileUrl.Replace(_baseUrl, "").TrimStart('/');

        // Check for path traversal attempts
        if (relativePath.Contains("..") || Path.IsPathRooted(relativePath))
        {
            return null;
        }

        var filePath = Path.GetFullPath(Path.Combine(_basePath, relativePath));

        // Verify the resolved path is within the base path
        if (!IsPathWithinBounds(filePath))
        {
            return null;
        }

        return filePath;
    }

    /// <summary>
    /// Checks if the given path is within the allowed base path.
    /// </summary>
    private bool IsPathWithinBounds(string path)
    {
        var fullPath = Path.GetFullPath(path);
        return fullPath.StartsWith(_basePath, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Removes dangerous characters from path segments.
    /// </summary>
    private static string SanitizePathSegment(string segment)
    {
        if (string.IsNullOrEmpty(segment))
            return string.Empty;

        // Remove any path separators and parent directory references
        var invalid = Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\' }).ToArray();
        var sanitized = string.Join("_", segment.Split(invalid, StringSplitOptions.RemoveEmptyEntries));

        // Remove any remaining dangerous patterns
        sanitized = sanitized.Replace("..", "_");

        return sanitized;
    }
}
