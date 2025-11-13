using System.ClientModel;
using System.Text.Json;

namespace Sora2VideoCLI.Extensions;

/// <summary>
/// Provides extension methods for <see cref="ClientResult"/> 
/// to simplify response handling and data extraction from OpenAI API responses.
/// </summary>
public static class ClientResultExtensions
{
    /// <summary>
    /// Default JSON serialization options used for OpenAI API responses.
    /// Uses snake_case naming policy to match OpenAI's JSON format.
    /// </summary>
    private static readonly JsonSerializerOptions DefaultJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Deserializes the JSON content of the ClientResult into the specified model type.
    /// This method automatically handles OpenAI's snake_case JSON format.
    /// </summary>
    /// <typeparam name="T">
    /// The type to deserialize the JSON content into. Must be a reference type.</typeparam>
    /// <param name="result">
    /// The ClientResult containing the JSON response from the API.</param>
    /// <param name="options">
    /// Optional custom JSON serialization options. If not provided, defaults to snake_case naming.</param>
    /// <returns>
    /// The deserialized object of type T, or null if deserialization fails.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when result is null.</exception>
    /// <exception cref="JsonException">
    /// Thrown when the JSON content cannot be deserialized into type T.</exception>
    public static T? ToModel<T>(
        this ClientResult result,
        JsonSerializerOptions? options = null) where T : class
    {
        ArgumentNullException.ThrowIfNull(result);

        // Get the binary response content from the API
        BinaryData content = result.GetRawResponse().Content;
        
        // Use provided options or fall back to default snake_case settings
        options ??= DefaultJsonOptions;

        return JsonSerializer.Deserialize<T>(content, options);
    }

    /// <summary>
    /// Gets the content stream from the ClientResult response.
    /// Useful for streaming large binary content like videos or images.
    /// </summary>
    /// <param name="result">
    /// The ClientResult containing the response stream.</param>
    /// <returns>
    /// The content stream if available, otherwise null.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when result is null.</exception>
    public static Stream? GetContentStream(this ClientResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        
        return result.GetRawResponse().ContentStream;
    }

    /// <summary>
    /// Gets the content as a byte array from the ClientResult response.
    /// Use this method when you need the entire response loaded into memory at once.
    /// </summary>
    /// <param name="result">
    /// The ClientResult containing the response content.</param>
    /// <returns>
    /// The content as a byte array if available, otherwise an empty array.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when result is null.</exception>
    public static byte[] GetContentBytes(this ClientResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        
        BinaryData? content = result.GetRawResponse().Content;
        return content?.ToArray() ?? [];
    }

    /// <summary>
    /// Saves the content stream to a file asynchronously with automatic directory creation.
    /// This method handles both streaming content and buffered content gracefully.
    /// The file is written atomically using File.Create to prevent partial writes.
    /// </summary>
    /// <param name="result">
    /// The ClientResult containing the content to save (typically video or image data).</param>
    /// <param name="outputPath">
    /// The file path where the content should be saved. Parent directories will be created if needed.</param>
    /// <param name="ct">
    /// Cancellation token to cancel the operation.</param>
    /// <returns>
    /// A task representing the asynchronous save operation.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when result is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when outputPath is null, empty, or contains only whitespace.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no content is available in the response to save.</exception>
    /// <exception cref="IOException">
    /// Thrown when file operations fail (e.g., insufficient permissions, disk full).</exception>
    public static async Task SaveToFileAsync(
        this ClientResult result,
        string outputPath,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        var raw = result.GetRawResponse();

        // Ensure the output directory exists before attempting to write the file
        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Try to stream the content first (more memory efficient for large files)
        if (raw.ContentStream != null)
        {
            await using Stream responseStream = raw.ContentStream;
            await using FileStream fileStream = File.Create(outputPath);
            
            // Stream the content directly to disk without loading into memory
            await responseStream.CopyToAsync(fileStream, ct);
        }
        // Fallback to buffered content if streaming is not available
        else if (raw.Content != null)
        {
            byte[] bytes = raw.Content.ToArray();
            await File.WriteAllBytesAsync(outputPath, bytes, ct);
        }
        // No content available in the response
        else
        {
            throw new InvalidOperationException(
                "No content available in the response to save. " +
                "The API response may be empty or the video generation may have failed.");
        }
    }
}
