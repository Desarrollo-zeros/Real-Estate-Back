using Microsoft.Extensions.Configuration;
using RealEstate.Application.Common.Interfaces.Services;
using System.Text.RegularExpressions;

namespace RealEstate.Infrastructure.Shared.Services;

public class FileStorageService : IFileStoragePort, IFileStorageService
{
    private readonly string _storagePath;
    private readonly string _baseUrl;

    public FileStorageService(IConfiguration configuration)
    {
        _storagePath = configuration["FileStorage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        _baseUrl = configuration["FileStorage:BaseUrl"] ?? "/uploads";

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
        var filePath = Path.Combine(_storagePath, uniqueFileName);

        using var fileStreamOutput = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(fileStreamOutput, cancellationToken);

        return GetFileUrl(uniqueFileName);
    }

    public Task<bool> DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            var fileName = Path.GetFileName(fileUrl);
            var filePath = Path.Combine(_storagePath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task<Stream?> GetFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            var fileName = Path.GetFileName(fileUrl);
            var filePath = Path.Combine(_storagePath, fileName);

            if (File.Exists(filePath))
            {
                return Task.FromResult<Stream?>(new FileStream(filePath, FileMode.Open, FileAccess.Read));
            }

            return Task.FromResult<Stream?>(null);
        }
        catch
        {
            return Task.FromResult<Stream?>(null);
        }
    }

    public string GetFileUrl(string fileName)
    {
        return $"{_baseUrl}/{fileName}";
    }

    // IFileStorageService implementation
    public async Task<string> SaveFileAsync(string base64Data, string folder, CancellationToken cancellationToken = default)
    {
        // Remove data URI prefix if present (e.g., "data:image/png;base64,")
        var base64String = base64Data;
        string? extension = null;

        if (base64Data.Contains(','))
        {
            var parts = base64Data.Split(',');
            if (parts.Length == 2)
            {
                var dataUriPrefix = parts[0];
                base64String = parts[1];

                // Extract MIME type and determine extension
                var mimeMatch = Regex.Match(dataUriPrefix, @"data:([^;]+);base64");
                if (mimeMatch.Success)
                {
                    var mimeType = mimeMatch.Groups[1].Value;
                    extension = GetExtensionFromMimeType(mimeType);
                }
            }
        }

        // Default extension if not detected
        extension ??= ".bin";

        // Convert base64 to bytes
        byte[] fileBytes;
        try
        {
            fileBytes = Convert.FromBase64String(base64String);
        }
        catch (FormatException)
        {
            throw new ArgumentException("Invalid base64 string format");
        }

        // Create folder path
        var folderPath = Path.Combine(_storagePath, folder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // Generate unique filename
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        // Save file
        await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

        // Return relative URL
        return $"{_baseUrl}/{folder}/{fileName}";
    }

    async Task IFileStorageService.DeleteFileAsync(string fileUrl, CancellationToken cancellationToken)
    {
        await DeleteFileAsync(fileUrl, cancellationToken);
    }

    public bool FileExists(string fileUrl)
    {
        try
        {
            var physicalPath = GetPhysicalPath(fileUrl);
            return File.Exists(physicalPath);
        }
        catch
        {
            return false;
        }
    }

    public string GetPhysicalPath(string fileUrl)
    {
        // Remove base URL prefix
        var relativePath = fileUrl.Replace(_baseUrl + "/", "").Replace(_baseUrl, "");
        return Path.Combine(_storagePath, relativePath);
    }

    private static string GetExtensionFromMimeType(string mimeType)
    {
        return mimeType.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            "image/webp" => ".webp",
            "image/svg+xml" => ".svg",
            "application/pdf" => ".pdf",
            "text/plain" => ".txt",
            "application/json" => ".json",
            _ => Path.GetExtension(mimeType) ?? ".bin"
        };
    }
}
