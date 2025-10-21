using Spectre.Console;

namespace Sora2VideoCLI.Services;

/// <summary>
/// Provides static helper methods for reading input 
/// from and writing output to the console
/// used by the CLI application.
/// </summary>
public static class ConsoleService
{
    /// <summary>
    /// Displays the application header 
    /// with title and author information.
    /// </summary>
    public static void ShowHeader()
    {
        AnsiConsole.Clear();

        Grid grid = new();
        grid.AddColumn();

        grid.AddRow(
            new FigletText("Sora2 Video CLI")
                .Centered()
                .Color(Color.Red));

        grid.AddRow(
            Align.Center(
                new Panel("[red]Sample by Thomas Sebastian Jensen " +
                "([link]https://www.tsjdev-apps.de[/])[/]")));

        AnsiConsole.Write(grid);
        AnsiConsole.WriteLine();
    }

    /// <summary>
    /// Prompts the user to select an option from a list of choices.
    /// </summary>
    /// <param name="options">
    /// The list of available options.</param>
    /// <param name="prompt">
    /// The prompt message to display to the user.</param>
    /// <returns>
    /// The selected option string.</returns>
    public static string SelectFromOptions(
        List<string> options,
        string prompt)
    {
        ShowHeader();

        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(prompt)
                .AddChoices(options));
    }

    /// <summary>
    /// Prompts the user to enter a string value with optional validation.
    /// </summary>
    /// <param name="prompt">
    /// The prompt message to display to the user.</param>
    /// <param name="allowEmptyValue">
    /// If true, allows empty or whitespace values.</param>
    /// <param name="validateLength">
    /// If true, validates that the value is between 3 and 2000 characters.</param>
    /// <returns>
    /// The entered string value, or null if empty and allowed.</returns>
    public static string? GetStringFromConsole(
        string prompt,
        bool allowEmptyValue = false,
        bool validateLength = true)
    {
        ShowHeader();

        TextPrompt<string?> textPrompt = new TextPrompt<string?>(prompt)
            .PromptStyle("white")
            .ValidationErrorMessage("[red]Invalid input[/]")
            .Validate(value => ValidateInput(value, allowEmptyValue, validateLength));

        if (allowEmptyValue)
        {
            textPrompt = textPrompt.AllowEmpty();
        }

        return AnsiConsole.Prompt(textPrompt);
    }

    /// <summary>
    /// Writes an error message to the console in red color.
    /// </summary>
    /// <param name="errorMessage">
    /// The error message to display.</param>
    public static void WriteError(
        string errorMessage)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
    }

    /// <summary>
    /// Writes a formatted markup string to the console.
    /// </summary>
    /// <param name="markup">
    /// The markup string to write (supports Spectre.Console markup syntax).</param>
    public static void WriteMarkup(
        string markup)
    {
        AnsiConsole.MarkupLine(markup);
    }

    /// <summary>
    /// Writes exception details to the console with formatting.
    /// </summary>
    /// <param name="ex">
    /// The exception to display.</param>
    public static void WriteException(
        Exception ex)
    {
        AnsiConsole.WriteException(
            ex,
            ExceptionFormats.ShortenEverything | ExceptionFormats.ShowLinks);
    }

    /// <summary>
    /// Waits for the user to press any key before continuing.
    /// Typically used before application exit.
    /// </summary>
    public static void WaitForExit()
    {
        AnsiConsole.MarkupLine("[grey]Press any key to exit...[/]");
        Console.ReadKey();
    }

    /// <summary>
    /// Validates a user-provided string based on length and emptiness rules.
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
        if (!allowEmptyValue && (string.IsNullOrWhiteSpace(value) || value.Length < 3))
        {
            return ValidationResult.Error("[red]Value too short[/]");
        }

        // Check if value exceeds maximum length when length validation is enabled
        return validateLength && value?.Length > 2000
            ? ValidationResult.Error("[red]Value too long[/]")
            : ValidationResult.Success();
    }
}
