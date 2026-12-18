namespace Softly.Logging;

/// <summary>
/// Configures and performs writing of Softly log files, so teams can upload one report per test to their reporting sites.
/// Files are written only when enabled via <see cref="Enabled"/> or the <c>SOFTLY_ENABLE_OUTPUT_LOGS</c> environment variable.
/// </summary>
public static class SoftlyLogFiles
{
    /// <summary>The environment variable that enables log files when set to <c>true</c> or <c>1</c>.</summary>
    public const string EnabledVariable = "SOFTLY_ENABLE_OUTPUT_LOGS";

    /// <summary>The environment variable that overrides the output directory.</summary>
    public const string DirectoryVariable = "SOFTLY_LOG_DIRECTORY";

    private const int MaxFileNamePrefixLength = 100;

    /// <summary>Gets or sets whether log files are written. When <see langword="null"/>, the environment variable decides.</summary>
    public static bool? Enabled { get; set; }

    /// <summary>
    /// Gets or sets the output directory. When <see langword="null"/>, the environment variable is used,
    /// falling back to <c>TestResults/Softly</c> under the current directory.
    /// </summary>
    public static string? Directory { get; set; }

    /// <summary>Gets or sets the formatter used to produce file contents. Defaults to <see cref="TextLogFormatter"/>.</summary>
    public static ILogFormatter Formatter { get; set; } = new TextLogFormatter();

    /// <summary>Gets whether log files are currently enabled.</summary>
    public static bool IsEnabled
    {
        get
        {
            if (Enabled is { } enabled)
            {
                return enabled;
            }

            var value = Environment.GetEnvironmentVariable(EnabledVariable);
            return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value == "1";
        }
    }

    /// <summary>Gets the directory log files are written to.</summary>
    public static string ResolveDirectory()
    {
        if (!string.IsNullOrWhiteSpace(Directory))
        {
            return Directory!;
        }

        var configured = Environment.GetEnvironmentVariable(DirectoryVariable);
        return string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(Environment.CurrentDirectory, "TestResults", "Softly")
            : configured;
    }

    /// <summary>Writes the log to a file when log files are enabled.</summary>
    /// <param name="log">The log to write.</param>
    /// <param name="testName">The test name used to name the file and label the report.</param>
    /// <returns>The file path, or <see langword="null"/> when log files are disabled.</returns>
    public static string? WriteIfEnabled(BaseLog log, string? testName = null) => IsEnabled ? Write(log, testName) : null;

    /// <summary>Writes the log to a uniquely named file, regardless of whether log files are enabled.</summary>
    /// <param name="log">The log to write.</param>
    /// <param name="testName">The test name used to name the file and label the report.</param>
    /// <returns>The full path of the file that was written.</returns>
    public static string Write(BaseLog log, string? testName = null)
    {
        var (path, content) = Prepare(log, testName);
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                File.WriteAllText(path, content);
                return path;
            } catch (IOException) when (attempt < 3)
            {
                Thread.Sleep(100 * (attempt + 1));
            }
        }
    }

    /// <summary>Asynchronously writes the log to a uniquely named file, regardless of whether log files are enabled.</summary>
    /// <param name="log">The log to write.</param>
    /// <param name="testName">The test name used to name the file and label the report.</param>
    /// <returns>The full path of the file that was written.</returns>
    public static async Task<string> WriteAsync(BaseLog log, string? testName = null)
    {
        var (path, content) = Prepare(log, testName);
        for (var attempt = 0; ; attempt++)
        {
            try
            {
#if NETSTANDARD2_0
                using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read, 4096, useAsync: true))
                {
                    var bytes = Encoding.UTF8.GetBytes(content);
                    await stream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
                }
#else
                await File.WriteAllTextAsync(path, content).ConfigureAwait(false);
#endif
                return path;
            } catch (IOException) when (attempt < 3)
            {
                await Task.Delay(100 * (attempt + 1)).ConfigureAwait(false);
            }
        }
    }

    private static (string Path, string Content) Prepare(BaseLog log, string? testName)
    {
        Guard.ThrowIfNull(log);

        var formatter = Formatter;
        var directory = ResolveDirectory();
        System.IO.Directory.CreateDirectory(directory);

        var unique = $"{DateTime.UtcNow:yyyyMMddHHmmssffffff}_{Guid.NewGuid().ToString("N").Substring(0, 8)}";
        var prefix = SanitizeFileName(testName);
        var fileName = prefix.Length == 0
            ? $"Output{unique}{formatter.FileExtension}"
            : $"{prefix}_{unique}{formatter.FileExtension}";

        return (Path.Combine(directory, fileName), formatter.Format(log, testName));
    }

    private const string ReservedCharacters = "<>:\"/\\|?*";

    private static string SanitizeFileName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        // Windows-reserved characters are always replaced so file names match on every OS.
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name!.Trim().Select(character => invalid.Contains(character) || ReservedCharacters.Contains(character) || char.IsWhiteSpace(character) ? '_' : character).ToArray());
        return cleaned.Length > MaxFileNamePrefixLength ? cleaned.Substring(0, MaxFileNamePrefixLength) : cleaned;
    }
}
