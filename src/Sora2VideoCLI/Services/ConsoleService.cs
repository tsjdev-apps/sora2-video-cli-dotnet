using Spectre.Console;

namespace Sora2VideoCLI.Services;

/// <summary>
/// Provides static helper methods for reading input from and writing output 
/// to the console using Spectre.Console for rich formatting and interactivity.
/// All methods are designed to work with the CLI application's workflow.
/// </summary>
public static class ConsoleService
{
    // Validation constants for user input
    private const int MinimumStringLength = 3;
    private const int MaximumStringLength = 2000;

    /// <summary>
    /// Displays the application header with title and author information.
    /// This method clears the console and shows a styled banner with ASCII art.
    /// </summary>
    public static void ShowHeader()
    {
        // Clear the console for a clean display
        AnsiConsole.Clear();

        // Create a grid layout for the header
        Grid grid = new();
        grid.AddColumn();

        // Add ASCII art title using Figlet font
        grid.AddRow(
            new FigletText("Sora2 Video CLI")
                .Centered()
                .Color(Color.Red));

        // Add author information with clickable link
        grid.AddRow(
            Align.Center(
                new Panel("[red]Sample by Thomas Sebastian Jensen " +
                "([link]https://www.tsjdev-apps.de[/])[/]")));

        // Render the header to console
        AnsiConsole.Write(grid);
        AnsiConsole.WriteLine();
    }

    /// <summary>
    /// Prompts the user to select an option from a list of choices.
    /// Displays a styled selection menu with arrow key navigation.
    /// </summary>
    /// <param name="options">
    /// The list of available options to choose from. Must not be empty.</param>
    /// <param name="prompt">
    /// The prompt message to display above the selection menu.</param>
    /// <returns>
    /// The selected option string.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when options is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when options list is empty.</exception>
    public static string SelectFromOptions(
        List<string> options,
        string prompt)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (options.Count == 0)
        {
            throw new ArgumentException(
                "Options list cannot be empty.",
                nameof(options));
        }

        // Show header before displaying the selection prompt
        ShowHeader();

        // Create and display an interactive selection prompt
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(prompt)
                .AddChoices(options));
    }

    /// <summary>
    /// Prompts the user to enter a string value with optional validation rules.
    /// Supports empty values and length validation based on the parameters.
    /// </summary>
    /// <param name="prompt">
    /// The prompt message to display to the user.</param>
    /// <param name="allowEmptyValue">
    /// If true, allows empty or whitespace values. Default is false.</param>
    /// <param name="validateLength">
    /// If true, validates that the value is between 3 and 2000 characters. Default is true.</param>
    /// <returns>
    /// The entered string value, or null if empty and allowed.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when prompt is null or empty.</exception>
    public static string? GetStringFromConsole(
        string prompt,
        bool allowEmptyValue = false,
        bool validateLength = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);

        // Show header before displaying the input prompt
        ShowHeader();

        // Create a text prompt with validation
        TextPrompt<string?> textPrompt = new TextPrompt<string?>(prompt)
            .PromptStyle("white")
            .ValidationErrorMessage("[red]Invalid input[/]")
            .Validate(value => ValidateInput(
                value, allowEmptyValue, validateLength));

        // Allow empty input if specified
        if (allowEmptyValue)
        {
            textPrompt = textPrompt.AllowEmpty();
        }

        return AnsiConsole.Prompt(textPrompt);
    }

    /// <summary>
    /// Writes an error message to the console in red color with proper spacing.
    /// Use this for displaying validation errors or operation failures.
    /// </summary>
    /// <param name="errorMessage">
    /// The error message to display. Should be descriptive and user-friendly.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when errorMessage is null or empty.</exception>
    public static void WriteError(
        string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
    }

    /// <summary>
    /// Writes a formatted markup string to the console.
    /// Supports Spectre.Console markup syntax for colors, styles, and links.
    /// </summary>
    /// <param name="markup">
    /// The markup string to write. Can include tags like [red], [bold], [link], etc.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when markup is null or empty.</exception>
    public static void WriteMarkup(
        string markup)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(markup);

        AnsiConsole.MarkupLine(markup);
    }

    /// <summary>
    /// Writes exception details to the console with formatted output.
    /// Shows shortened paths and clickable links for better readability.
    /// </summary>
    /// <param name="ex">
    /// The exception to display. Includes message, stack trace, and inner exceptions.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when ex is null.</exception>
    public static void WriteException(
        Exception ex)
    {
        ArgumentNullException.ThrowIfNull(ex);

        AnsiConsole.WriteException(
            ex,
            ExceptionFormats.ShortenEverything | ExceptionFormats.ShowLinks);
    }

    /// <summary>
    /// Waits for the user to press any key before continuing.
    /// Typically used before application exit to keep the console window open.
    /// </summary>
    public static void WaitForExit()
    {
        AnsiConsole.MarkupLine("[grey]Press any key to exit...[/]");
        Console.ReadKey();
    }

    /// <summary>
    /// Validates a user-provided string based on length and emptiness rules.
    /// This is used internally by GetStringFromConsole for input validation.
    /// </summary>
    /// <param name="value">
    /// The value to validate.</param>
    /// <param name="allowEmptyValue">
    /// If true, empty values are considered valid.</param>
    /// <param name="validateLength">
    /// If true, enforces minimum length of 3 and maximum of 2000 characters.</param>
    /// <returns>
    /// A ValidationResult indicating success or failure with an error message.</returns>
    private static ValidationResult ValidateInput(
        string? value,
        bool allowEmptyValue,
        bool validateLength)
    {
        // Check if value is too short when empty values are not allowed
        if (!allowEmptyValue && (string.IsNullOrWhiteSpace(value) || value.Length < MinimumStringLength))
        {
            return ValidationResult.Error(
                $"[red]Value must be at least {MinimumStringLength} characters long[/]");
        }

        // Check if value exceeds maximum length when length validation is enabled
        if (validateLength && value?.Length > MaximumStringLength)
        {
            return ValidationResult.Error(
                $"[red]Value must not exceed {MaximumStringLength} characters[/]");
        }

        return ValidationResult.Success();
    }
}
