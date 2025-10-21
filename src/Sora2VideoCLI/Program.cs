using Sora2VideoCLI.Models;
using Sora2VideoCLI.Services;
using Spectre.Console;
using System.Net.Http.Headers;

// --- Configuration ---
const string BaseUrl = "https://api.openai.com/v1";
string[] Models = ["sora-2", "sora-2-pro"];
string[] Sizes = ["720x1280", "1280x720", "1024x1792", "1792x1024"];
string[] Durations = ["4", "8", "12"];

ConsoleService.ShowHeader();

try
{
    // 1) API Key
    string? apiKey =
        ConsoleService.GetStringFromConsole(
            "Enter your OpenAI API Key:",
            allowEmptyValue: false,
            validateLength: false);

    if (string.IsNullOrWhiteSpace(apiKey))
    {
        ConsoleService.WriteError(
            "No API key provided.");
        ConsoleService.WaitForExit();
        return;
    }

    // 2) Model
    string model =
        ConsoleService.SelectFromOptions(
            [.. Models],
            "Select the SORA model:");

    // 3) Size
    string size =
        ConsoleService.SelectFromOptions(
            [.. Sizes],
            "Select the video size (Width x Height):");

    // 4) Duration
    string seconds =
        ConsoleService.SelectFromOptions(
            [.. Durations],
            "Select the video duration (in seconds):");

    // 5) Prompt
    string? prompt =
        ConsoleService.GetStringFromConsole(
            "Enter the prompt for your video:",
            allowEmptyValue: false,
            validateLength: true);

    // 6) Output path
    string? outputPath =
        ConsoleService.GetStringFromConsole(
            "Enter the output file path (e.g. ./output.mp4):",
            allowEmptyValue: false,
            validateLength: false);

    if (string.IsNullOrWhiteSpace(prompt)
        || string.IsNullOrWhiteSpace(outputPath))
    {
        ConsoleService.WriteError(
            "Prompt or output path is missing.");
        ConsoleService.WaitForExit();
        return;
    }

    // --- Main logic ---
    ConsoleService.ShowHeader();

    // Prepare HttpClient
    using HttpClient http = new()
    {
        Timeout = TimeSpan.FromMinutes(15)
    };

    http.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", apiKey);
    http.DefaultRequestHeaders.UserAgent.ParseAdd("Sora2VideoCli/1.0");

    // Create video job
    ConsoleService.WriteMarkup("[grey]Sending request to create video...[/]");
    CreateVideoRequest createRequest = new()
    {
        Prompt = prompt,
        Model = model,
        Size = size,
        Seconds = seconds
    };

    VideoResponse? created =
        await http.CreateVideoAsync(BaseUrl, createRequest);

    if (created is null || string.IsNullOrWhiteSpace(created.Id))
    {
        ConsoleService.WriteError(
            "Could not retrieve video ID from API response.");
        ConsoleService.WaitForExit();
        return;
    }

    ConsoleService.WriteMarkup(
        $"\n[green]Job created.[/] ID: [yellow]{created.Id}[/]  Status: [yellow]{created.Status}[/]\n");

    // Wait for completion (with progress)
    using CancellationTokenSource cts = new();
    Console.CancelKeyPress += (_, e) =>
    {
        e.Cancel = true;
        cts.Cancel();
    };

    VideoResponse? completed =
        await WaitForCompletionAsync(http, created.Id, cts.Token);

    if (completed is null
        || !string.Equals(completed.Status, "completed", StringComparison.OrdinalIgnoreCase))
    {
        ConsoleService.WriteError(
            "The video was not completed successfully.");
        ConsoleService.WaitForExit();
        return;
    }

    // Download video
    await http.DownloadVideoContentAsync(BaseUrl, completed.Id, outputPath, cts.Token);

    ConsoleService.WriteMarkup(
        $"\n[green]Done![/] Video saved to: [yellow]{outputPath}[/]\n");
    ConsoleService.WaitForExit();
}
catch (OperationCanceledException)
{
    ConsoleService.WriteError(
        "Operation canceled by user.");
}
catch (Exception ex)
{
    ConsoleService.WriteException(ex);
    ConsoleService.WaitForExit();
}

// --- Local method for polling video status ---
static async Task<VideoResponse?> WaitForCompletionAsync(
    HttpClient http,
    string videoId,
    CancellationToken ct)
{
    return await AnsiConsole.Progress()
        .AutoClear(true)
        .HideCompleted(true)
        .Columns(
        [
            new TaskDescriptionColumn(),
            new ProgressBarColumn(),
            new PercentageColumn(),
            new ElapsedTimeColumn(),
            new SpinnerColumn()
        ])
        .StartAsync(async ctx =>
        {
            ProgressTask task =
                ctx.AddTask("[white]Waiting for video...[/]", autoStart: true, maxValue: 100);

            TimeSpan delay = TimeSpan.FromSeconds(2);
            TimeSpan maxDelay = TimeSpan.FromSeconds(15);

            while (!ct.IsCancellationRequested)
            {
                VideoResponse? status =
                    await http.GetVideoStatusAsync(BaseUrl, videoId, ct);

                if (status is null)
                {
                    await Task.Delay(delay, ct);
                    delay = TimeSpan.FromSeconds(Math.Min(maxDelay.TotalSeconds, delay.TotalSeconds * 1.5));
                    continue;
                }

                task.Value = Math.Clamp(status.Progress, 0, 100);

                if (string.Equals(status.Status, "completed", StringComparison.OrdinalIgnoreCase))
                {
                    task.Value = 100;
                    return status;
                }

                if (string.Equals(status.Status, "failed", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(status.Status, "error", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("The video job failed.");
                }

                await Task.Delay(delay, ct);
                delay = TimeSpan.FromSeconds(Math.Min(maxDelay.TotalSeconds, delay.TotalSeconds * 1.5));
            }

            ct.ThrowIfCancellationRequested();
            return null;
        });
}
