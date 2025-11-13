using System.Text.Json.Serialization;

namespace Sora2VideoCLI.Models;

/// <summary>
/// Represents the response returned by the OpenAI Video Generation API.
/// Contains comprehensive metadata about the video generation job including
/// identifiers, timing information, status, model used, progress tracking, 
/// and size information.
/// </summary>
/// <remarks>
/// This model is designed to deserialize JSON responses from the OpenAI API
/// that use snake_case naming convention. All properties are mapped using
/// JsonPropertyName attributes to match the API's response format.
/// </remarks>
public sealed class VideoResponse
{
    /// <summary>
    /// Gets or sets the unique identifier for the video resource.
    /// This ID is used to query status, download content, or create remixes.
    /// </summary>
    /// <example>vid_abc123xyz</example>
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    /// <summary>
    /// Gets or sets the type of the returned object.
    /// Typically set to "video" for video generation responses.
    /// </summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = default!;

    /// <summary>
    /// Gets or sets the creation timestamp as a Unix epoch timestamp (seconds since 1970-01-01).
    /// Indicates when the video generation job was initially created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public long CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the current status of the video generation request.
    /// Common values include: "pending", "processing", "completed", "failed", "error".
    /// </summary>
    /// <remarks>
    /// Poll this status to determine when the video is ready for download.
    /// </remarks>
    [JsonPropertyName("status")]
    public string Status { get; set; } = default!;

    /// <summary>
    /// Gets or sets the completion timestamp as a Unix epoch timestamp.
    /// This value is null while the video is still being generated,
    /// and is populated once the generation finishes (successfully or with failure).
    /// </summary>
    [JsonPropertyName("completed_at")]
    public long? CompletedAt { get; set; }

    /// <summary>
    /// Gets or sets an object describing any error that occurred during generation.
    /// The concrete type and shape can vary depending on the error.
    /// This is null when no errors have occurred.
    /// </summary>
    /// <remarks>
    /// Check this property when Status is "failed" or "error" to get error details.
    /// </remarks>
    [JsonPropertyName("error")]
    public object? Error { get; set; }

    /// <summary>
    /// Gets or sets the expiration timestamp as a Unix epoch timestamp.
    /// Indicates when the generated video resource will no longer be available for download.
    /// This value is null if no expiration is set or the video hasn't been generated yet.
    /// </summary>
    /// <remarks>
    /// OpenAI typically provides temporary access to generated videos.
    /// Download the video before this timestamp to avoid data loss.
    /// </remarks>
    [JsonPropertyName("expires_at")]
    public long? ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the model identifier used to generate the video.
    /// Examples include "sora-2" or "sora-2-pro".
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = default!;

    /// <summary>
    /// Gets or sets the progress of the video generation as an integer percentage (0-100).
    /// This value increases as the video generation progresses and reaches 100 when complete.
    /// </summary>
    /// <remarks>
    /// Use this property to display progress indicators to users during generation.
    /// </remarks>
    [JsonPropertyName("progress")]
    public int Progress { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the source video when this video was created as a remix.
    /// This is null for videos created from scratch using only a text prompt.
    /// </summary>
    [JsonPropertyName("remixed_from_video_id")]
    public string? RemixedFromVideoId { get; set; }

    /// <summary>
    /// Gets or sets the duration of the generated video in seconds.
    /// Represented as a string to preserve the exact formatting from the API.
    /// Common values are "4", "8", or "12" seconds.
    /// </summary>
    [JsonPropertyName("seconds")]
    public string Seconds { get; set; } = default!;

    /// <summary>
    /// Gets or sets the size or resolution of the generated video.
    /// Format is typically "WidthxHeight" (e.g., "1280x720", "720x1280").
    /// </summary>
    /// <remarks>
    /// Different models may support different resolution options.
    /// Vertical videos use portrait dimensions (e.g., 720x1280).
    /// Horizontal videos use landscape dimensions (e.g., 1280x720).
    /// </remarks>
    [JsonPropertyName("size")]
    public string Size { get; set; } = default!;
}
