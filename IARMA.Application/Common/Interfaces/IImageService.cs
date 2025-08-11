

using Microsoft.AspNetCore.Http;

namespace IARMA.Application.Common.Interfaces;

public interface IImageService
{
    Task<string> SaveImageAsync(IFormFile file, string folderName, CancellationToken cancellationToken);

    Task DeleteImageAsync(string relativePath);

    Task<byte[]> ResizeImageAsync(Stream imageStream, int maxWidth = 800, int maxHeight = 800);

    Task<string> SaveResizedImageAsync(byte[] imageBytes, string folderName, string fileExtension, CancellationToken cancellationToken);
}
