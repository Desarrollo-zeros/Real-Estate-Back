namespace RealEstate.Application.Common.Interfaces.Services;

/// <summary>
/// Service for handling file storage operations
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Saves a file from base64 string to storage
    /// </summary>
    /// <param name="base64Data">Base64 encoded file data (can include data URI prefix)</param>
    /// <param name="folder">Folder name within uploads directory (e.g., "owners", "properties")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Relative URL path to the stored file</returns>
    Task<string> SaveFileAsync(string base64Data, string folder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a file from storage
    /// </summary>
    /// <param name="fileUrl">Relative URL path to the file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a file exists in storage
    /// </summary>
    /// <param name="fileUrl">Relative URL path to the file</param>
    /// <returns>True if file exists, false otherwise</returns>
    bool FileExists(string fileUrl);

    /// <summary>
    /// Gets the full physical path for a file URL
    /// </summary>
    /// <param name="fileUrl">Relative URL path to the file</param>
    /// <returns>Full physical path to the file</returns>
    string GetPhysicalPath(string fileUrl);
}
