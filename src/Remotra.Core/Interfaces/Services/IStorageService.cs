namespace Remotra.Core.Interfaces.Services;

public interface IStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string folder, CancellationToken cancellationToken = default);
    Task<string> UploadImageAsync(Stream imageStream, string fileName, string folder, int? maxWidth = null, int? maxHeight = null, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default);
    Task<Stream?> GetFileAsync(string fileUrl, CancellationToken cancellationToken = default);
    string GetPublicUrl(string filePath);
    Task<bool> FileExistsAsync(string fileUrl, CancellationToken cancellationToken = default);
}
