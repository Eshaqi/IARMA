
using IARMA.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace IARMA.Infrastructure.Services;

public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _environment;

    public ImageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public Task DeleteImageAsync(string relativePath)
    {
        var fullPaht = Path.Combine(_environment.WebRootPath, relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
        if(File.Exists(fullPaht))
        {
            File.Delete(fullPaht);
        }
        return Task.CompletedTask;
    }

    public async Task<byte[]> ResizeImageAsync(Stream imageStream, int maxWidth = 800, int maxHeight = 800)
    {
        if(imageStream == null || imageStream.Length == 0)
        {
            throw new ArgumentException("Image stream is empty");
        } 
        using var image = await Image.LoadAsync<Rgba32>(imageStream);

        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Mode = ResizeMode.Max,
            Size = new Size(maxWidth, maxHeight)
        }));

        using var outputStream = new MemoryStream();
        await image.SaveAsJpegAsync(outputStream, new JpegEncoder { Quality = 75});
        outputStream.Position = 0;

        return outputStream.ToArray();
    }

    public async Task<string> SaveImageAsync(IFormFile file, string folderName, CancellationToken cancellationToken)
    {
       var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var folderPath = Path.Combine(_environment.WebRootPath, folderName);
        Directory.CreateDirectory(folderPath);

        var fullPath = Path.Combine(folderPath, fileName);
        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return Path.Combine(folderName, fileName).Replace("\\", "/");
    }

    public async Task<string> SaveResizedImageAsync(byte[] imageBytes, string folderName, string fileExtension, CancellationToken cancellationToken)
    {
        var fileName = $"{Guid.NewGuid()}{fileExtension}";
        var folderPath = Path.Combine(_environment.WebRootPath , folderName);

        Directory.CreateDirectory(folderPath);
        var fullPath = Path.Combine(folderPath , fileName);

        await File.WriteAllBytesAsync(fullPath, imageBytes, cancellationToken);

        return Path.Combine(folderName , fileName).Replace("\\", "/");
    }
}
