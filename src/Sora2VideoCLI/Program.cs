using OpenAI.Videos;
using Sora2VideoCLI.Extensions;
using Sora2VideoCLI.Models;
using Sora2VideoCLI.Services;
using Spectre.Console;
using System.ClientModel;
using System.Text;

#pragma warning disable OPENAI001

// --- Configuration Constants ---

// Available SORA models for video generation
string[] Models = ["sora-2", "sora-2-pro"];

// Supported video resolutions (Width x Height)
string[] NormalSizes = ["720x1280", "1280x720"];

// Supported video resolutions (Width x Height)
string[] ProSizes = ["720x1280", "1280x720", "1024x1792", "1792x1024"];

// Supported video durations in seconds
string[] Durations = ["4", "8", "12"];

// Display application header
ConsoleService.ShowHeader();

try
{
    // --- Step 1: Get API Key ---
    // Prompt user for their OpenAI API key (required for authentication)
    string? apiKey =
        ConsoleService.GetStringFromConsole(
            "Enter your OpenAI API Key:",
            allowEmptyValue: false,
            validateLength: false);

    if (string.IsNullOrWhiteSpace(apiKey))
    {
        ConsoleService.WriteError("No API key provided.");
        ConsoleService.WaitForExit();
        return;
    }

    // --- Step 2: Select Model ---
    // Let user choose between available SORA models
    string model =
        ConsoleService.SelectFromOptions(
            [.. Models],
            "Select the SORA model:");

    // --- Step 3: Select Video Size ---
    // Choose the output resolution for the generated video
    string size =
        ConsoleService.SelectFromOptions(
            model == "sora-2" ? [.. NormalSizes] : [.. ProSizes],
            "Select the video size (Width x Height):");

    // --- Step 4: Select Duration ---
    // Choose how long the video should be
    string seconds =
        ConsoleService.SelectFromOptions(
            [.. Durations],
            "Select the video duration (in seconds):");

    // --- Step 5: Enter Prompt ---
    // Get the text description for the video to generate
    string? prompt =
        ConsoleService.GetStringFromConsole(
            "Enter the prompt for your video:",
            allowEmptyValue: false,
            validateLength: true);

    // --- Step 6: Specify Output Path ---
    // Define where to save the generated video file
    string? outputPath =
        ConsoleService.GetStringFromConsole(
            "Enter the output file path (e.g. ./output.mp4):",
            allowEmptyValue: false,
            validateLength: false);

    // Validate required inputs
    if (string.IsNullOrWhiteSpace(prompt) || string.IsNullOrWhiteSpace(outputPath))
    {
        ConsoleService.WriteError("Prompt or output path is missing.");
        ConsoleService.WaitForExit();
        return;
    }

    // --- Main Video Generation Logic ---
    ConsoleService.ShowHeader();

    // Initialize the OpenAI Video client with the provided API key
    VideoClient videoClient = new(apiKey);

    // --- Step 7: Create Video Generation Job ---
    ConsoleService.WriteMarkup("[grey]Sending request to create video...[/]");

    // Build multipart/form-data payload for the video creation request
    // OpenAI's Video API requires form-data format with explicit boundary
    string boundary = Guid.NewGuid().ToString();
    string contentType = $"multipart/form-data; boundary=\"{boundary}\"";
    
    using MultipartFormDataContent multipart = new(boundary)
    {
        { new StringContent(model, Encoding.UTF8, "text/plain"), "model" },
        { new StringContent(size, Encoding.UTF8, "text/plain"), "size" },
        { new StringContent(seconds, Encoding.UTF8, "text/plain"), "seconds" },
        { new StringContent(prompt, Encoding.UTF8, "text/plain"), "prompt" }
    };

    // Convert multipart content to stream for API request
    using Stream bodyStream = await multipart.ReadAsStreamAsync();

    // Send the video creation request to OpenAI
    ClientResult createdResult = 
        await videoClient.CreateVideoAsync(
            BinaryContent.Create(bodyStream), 
            contentType);

    // Parse the API response into our model
    VideoResponse? created = createdResult.ToModel<VideoResponse>();

    // Validate that we received a valid video ID
    if (created is null || string.IsNullOrWhiteSpace(created.Id))
    {
        ConsoleService.WriteError(
            "Could not retrieve video ID from API response. " +
            "The request may have failed or the response format is unexpected.");
        ConsoleService.WaitForExit();
        return;
    }

    ConsoleService.WriteMarkup(
        $"\n[green]Job created.[/] ID: [yellow]{created.Id}[/]  Status: [yellow]{created.Status}[/]\n");

    // --- Step 8: Wait for Video Generation to Complete ---
    // Set up cancellation support (user can press Ctrl+C to abort)
    using CancellationTokenSource cts = new();
    Console.CancelKeyPress += (_, e) =>
    {
        e.Cancel = true;
        cts.Cancel();
    };

    // Poll the API until video generation is complete
    VideoResponse? completed =
        await WaitForCompletionAsync(videoClient, created.Id, cts.Token);

    // Verify that the video generation succeeded
    if (completed is null
        || !string.Equals(completed.Status, "completed", StringComparison.OrdinalIgnoreCase))
    {
        ConsoleService.WriteError(
            $"The video was not completed successfully. Final status: {completed?.Status ?? "unknown"}");
        ConsoleService.WaitForExit();
        return;
    }

    // --- Step 9: Download the Generated Video ---
    ConsoleService.WriteMarkup("[grey]Downloading video...[/]");
    
    ClientResult downloadResult = 
        await videoClient.DownloadVideoAsync(completed.Id);

    // Save the video content to the specified file path
    await downloadResult.SaveToFileAsync(outputPath, cts.Token);

    // --- Success! ---
    ConsoleService.WriteMarkup(
        $"\n[green]Done![/] Video saved to: [yellow]{outputPath}[/]\n");
    ConsoleService.WaitForExit();
}
catch (OperationCanceledException)
{
    // User pressed Ctrl+C to cancel the operation
    ConsoleService.WriteError("Operation canceled by user.");
    ConsoleService.WaitForExit();
}
catch (Exception ex)
{
    // Catch any unexpected errors and display them
    ConsoleService.WriteException(ex);
    ConsoleService.WaitForExit();
}

/// <summary>
/// Polls the OpenAI API to check the video generation status until completion.
/// Uses exponential backoff for polling to reduce API calls over time.
/// Displays a real-time progress bar with elapsed time and percentage.
/// </summary>
/// <param name="videoClient">
/// The VideoClient instance to use for API calls.</param>
/// <param name="videoId">
/// The unique identifier of the video generation job.</param>
/// <param name="ct">
/// Cancellation token to allow early termination.</param>
/// <returns>
/// The final VideoResponse when generation is complete, or null if canceled.</returns>
/// <exception cref="Exception">
/// Thrown when the video generation fails or encounters an error.</exception>
static async Task<VideoResponse?> WaitForCompletionAsync(
    VideoClient videoClient,
    string videoId,
    CancellationToken ct)
{
    // Polling configuration constants for exponential backoff
    TimeSpan initialPollingDelay = TimeSpan.FromSeconds(2);
    TimeSpan maximumPollingDelay = TimeSpan.FromSeconds(15);
    const double pollingDelayMultiplier = 1.5;

    return await AnsiConsole.Progress()
        .AutoClear(true)
        .HideCompleted(true)
        .Columns(
        [
            new TaskDescriptionColumn(),    // Shows "Waiting for video..."
            new ProgressBarColumn(),        // Visual progress bar
            new PercentageColumn(),         // Shows percentage complete
            new ElapsedTimeColumn(),        // Shows time elapsed
            new SpinnerColumn()             // Animated spinner
        ])
        .StartAsync(async ctx =>
        {
            // Create a progress task with 0-100 range
            ProgressTask task =
                ctx.AddTask("[white]Waiting for video...[/]", autoStart: true, maxValue: 100);

            // Initialize polling delay with exponential backoff
            TimeSpan delay = initialPollingDelay;

            while (!ct.IsCancellationRequested)
            {
                // Query the current status of the video generation job
                ClientResult? clientResult =
                    await videoClient.GetVideoAsync(videoId);

                if (clientResult is null)
                {
                    // API call failed, wait and retry with backoff
                    await Task.Delay(delay, ct);
                    delay = TimeSpan.FromSeconds(
                        Math.Min(maximumPollingDelay.TotalSeconds, 
                                delay.TotalSeconds * pollingDelayMultiplier));
                    continue;
                }

                // Parse the status response
                VideoResponse? status = clientResult.ToModel<VideoResponse>();

                if (status is null)
                {
                    // Failed to parse response, wait and retry
                    await Task.Delay(delay, ct);
                    delay = TimeSpan.FromSeconds(
                        Math.Min(maximumPollingDelay.TotalSeconds, 
                                delay.TotalSeconds * pollingDelayMultiplier));
                    continue;
                }

                // Update the progress bar with current completion percentage
                task.Value = Math.Clamp(status.Progress, 0, 100);

                // Check if video generation is complete
                if (string.Equals(status.Status, "completed", StringComparison.OrdinalIgnoreCase))
                {
                    task.Value = 100;
                    return status;
                }

                // Check if video generation failed
                if (string.Equals(status.Status, "failed", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(status.Status, "error", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        $"The video generation job failed with status: {status.Status}. " +
                        $"Error details: {status.Error ?? "No additional information provided."}");
                }

                // Wait before next status check, with exponential backoff
                await Task.Delay(delay, ct);
                delay = TimeSpan.FromSeconds(
                    Math.Min(maximumPollingDelay.TotalSeconds, 
                            delay.TotalSeconds * pollingDelayMultiplier));
            }

            // Operation was canceled by user
            ct.ThrowIfCancellationRequested();
            return null;
        });
}

#pragma warning restore OPENAI001
