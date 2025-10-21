using Sora2VideoCLI.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Sora2VideoCLI.Services;

/// <summary>
/// Provides static methods for interacting 
/// with the OpenAI Video API, including video 
/// creation, status checking, and content downloading.
/// </summary>
public static class VideoApiClient
{
    /// <summary>
    /// JSON serialization options configured 
    /// for snake_case naming policy.
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = false
    };

    /// <summary>
    /// Sends a request to create a video using the OpenAI API.
    /// </summary>
    /// <param name="http">
    /// The HTTP client configured with authentication headers.</param>
    /// <param name="baseUrl">
    /// The base URL of the API endpoint.</param>
    /// <param name="request">
    /// The video creation request containing prompt, model, size, and duration.</param>
    /// <param name="ct">
    /// Cancellation token to cancel the operation.</param>
    /// <returns>
    /// A VideoResponse containing the video job details, or null if the request fails.</returns>
    public static async Task<VideoResponse?> CreateVideoAsync(
        this HttpClient http,
        string baseUrl,
        CreateVideoRequest request,
        CancellationToken ct = default)
    {
        string url = $"{baseUrl.TrimEnd('/')}/videos";
        using StringContent content = new(JsonSerializer.Serialize(request, JsonOptions));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        using HttpResponseMessage resp = await http.PostAsync(url, content, ct);
        if (!resp.IsSuccessStatusCode)
        {
            string body = await resp.Content.ReadAsStringAsync(ct);
            ThrowApiError("Video creation failed", resp, body);
        }

        string json = await resp.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<VideoResponse>(json, JsonOptions);
    }

    /// <summary>
    /// Retrieves the current video generation status from the API.
    /// </summary>
    /// <param name="http">
    /// The HTTP client configured with authentication headers.</param>
    /// <param name="baseUrl">
    /// The base URL of the API endpoint.</param>
    /// <param name="videoId">
    /// The unique identifier of the video job.</param>
    /// <param name="ct">
    /// Cancellation token to cancel the operation.</param>
    /// <returns>
    /// A VideoResponse containing the current status and progress, 
    /// or null if the request fails.</returns>
    public static async Task<VideoResponse?> GetVideoStatusAsync(
        this HttpClient http,
        string baseUrl,
        string videoId,
        CancellationToken ct = default)
    {
        string url = $"{baseUrl.TrimEnd('/')}/videos/{videoId}";
        using HttpResponseMessage resp = await http.GetAsync(url, ct);

        if (!resp.IsSuccessStatusCode)
        {
            string body = await resp.Content.ReadAsStringAsync(ct);
            ConsoleService.WriteMarkup($"[yellow]Warning:[/] " +
                $"Received status {resp.StatusCode} while checking " +
                $"video status. Details: {body}");
            return null;
        }

        string json = await resp.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<VideoResponse>(json, JsonOptions);
    }

    /// <summary>
    /// Downloads the final video content once generation is complete.
    /// </summary>
    /// <param name="http">
    /// The HTTP client configured with authentication headers.</param>
    /// <param name="baseUrl">
    /// The base URL of the API endpoint.</param>
    /// <param name="videoId">
    /// The unique identifier of the completed video job.</param>
    /// <param name="outputPath">
    /// The local file path where the video should be saved.</param>
    /// <param name="ct">
    /// Cancellation token to cancel the operation.</param>
    /// <returns>
    /// A task representing the asynchronous download operation.</returns>
    public static async Task DownloadVideoContentAsync(
        this HttpClient http,
        string baseUrl,
        string videoId,
        string outputPath,
        CancellationToken ct = default)
    {
        string url = $"{baseUrl.TrimEnd('/')}/videos/{videoId}/content";

        // Ensure the output directory exists
        string? dir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Accept.Clear();
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("video/mp4"));

        using HttpResponseMessage resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        if (!resp.IsSuccessStatusCode)
        {
            string body = await resp.Content.ReadAsStringAsync(ct);
            ThrowApiError("Video download failed", resp, body);
        }

        // Stream the video content directly to the output file
        await using Stream httpStream = await resp.Content.ReadAsStreamAsync(ct);
        await using FileStream fileStream = File.Create(outputPath);
        await httpStream.CopyToAsync(fileStream, ct);
    }

    /// <summary>
    /// Throws an HttpRequestException with detailed error information including
    /// HTTP status code, reason phrase, and response body.
    /// </summary>
    /// <param name="prefix">
    /// A descriptive prefix for the error message.</param>
    /// <param name="resp">
    /// The HTTP response message containing error details.</param>
    /// <param name="body">
    /// The response body content.</param>
    /// <exception cref="HttpRequestException">
    /// Always thrown with formatted error details.</exception>
    private static void ThrowApiError(string prefix, HttpResponseMessage resp, string body)
    {
        throw new HttpRequestException(
            $"{prefix}: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");
    }
}
