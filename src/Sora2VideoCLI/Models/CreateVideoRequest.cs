using System.Text.Json.Serialization;

namespace Sora2VideoCLI.Models;

/// <summary>
/// Represents a request to create a 
/// video from a textual prompt.
/// </summary>
/// <remarks>
/// Instances of this class are serialized to 
/// JSON when sent to a video-generation API.
/// Each property is annotated with 
/// <see cref="JsonPropertyNameAttribute"/> to control 
/// the JSON field names.
/// </remarks>
public sealed class CreateVideoRequest
{
    /// <summary>
    /// The textual prompt describing the 
    /// content to generate in the video.
    /// </summary>
    /// <remarks>
    /// Provide a clear, descriptive prompt that 
    /// communicates the desired scene, style, and motion.
    /// </remarks>
    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = default!;

    /// <summary>
    /// The model identifier to use 
    /// for generation.
    /// </summary>
    /// <remarks>
    /// This typically corresponds to a specific 
    /// video-generation model/version supported by the API.
    /// </remarks>
    [JsonPropertyName("model")]
    public string Model { get; set; } = default!;

    /// <summary>
    /// The requested output size for the 
    /// generated video.
    /// </summary>
    /// <remarks>
    /// Common representations include resolution strings 
    /// such as <c>"1280x720"</c> or shorthand like <c>"720p"</c>.
    /// </remarks>
    [JsonPropertyName("size")]
    public string Size { get; set; } = default!;

    /// <summary>
    /// The duration of the generated video in seconds.
    /// </summary>
    /// <remarks>
    /// Provide the duration in seconds 
    /// (for example, <c>"10"</c> for a ten-second video).
    /// Validation of allowed ranges (min/max) should be 
    /// performed by callers or the API.
    /// </remarks>
    [JsonPropertyName("seconds")]
    public string Seconds { get; set; } = default!;
}
