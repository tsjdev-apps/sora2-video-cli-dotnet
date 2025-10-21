using System.Text.Json.Serialization;

namespace Sora2VideoCLI.Models;

/// <summary>
/// Represents the response returned by the 
/// video generation API.Contains metadata about 
/// the created video such as identifiers, timing,
/// status, model used, progress and size information.
/// </summary>
public sealed class VideoResponse
{
    /// <summary>
    /// Gets or sets the unique identifier 
    /// for the video resource.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    /// <summary>
    /// Gets or sets the type of the 
    /// returned object (for example, "video").
    /// </summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = default!;

    /// <summary>
    /// Gets or sets the creation time 
    /// as a Unix epoch timestamp
    /// </summary>
    [JsonPropertyName("created_at")]
    public long CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the current status of the 
    /// video generation request
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = default!;

    /// <summary>
    /// Gets or sets the completion time as a Unix 
    /// epoch timestamp if the job has finished; 
    /// otherwise <c>null</c>.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public long? CompletedAt { get; set; }

    /// <summary>
    /// Gets or sets an object describing any error 
    /// returned by the API. The concrete type/shape 
    /// can vary; it is preserved as a generic object.
    /// </summary>
    [JsonPropertyName("error")]
    public object? Error { get; set; }

    /// <summary>
    /// Gets or sets the expiration time as a Unix 
    /// epoch timestamp when the resource will no 
    /// longer be available; otherwise <c>null</c>.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public long? ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the model identifier used 
    /// to generate the video.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = default!;

    /// <summary>
    /// Gets or sets the progress of the video 
    /// generation as an integer percentage (0-100).
    /// </summary>
    [JsonPropertyName("progress")]
    public int Progress { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the source video 
    /// when this video was created as a remix; 
    /// otherwise <c>null</c>.
    /// </summary>
    [JsonPropertyName("remixed_from_video_id")]
    public string? RemixedFromVideoId { get; set; }

    /// <summary>
    /// Gets or sets the duration of the generated video 
    /// in seconds. Represented as a string to preserve 
    /// formatting from the API.
    /// </summary>
    [JsonPropertyName("seconds")]
    public string Seconds { get; set; } = default!;

    /// <summary>
    /// Gets or sets the size or resolution of the 
    /// generated video
    /// </summary>
    [JsonPropertyName("size")]
    public string Size { get; set; } = default!;
}
