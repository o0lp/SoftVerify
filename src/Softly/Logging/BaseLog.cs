namespace Softly.Logging;

/// <summary>
/// Provides base logging functionality for automation, including log entry management, output, and reporting.
/// </summary>
public class BaseLog
{
    private readonly object _logEntriesLock = new();
    private readonly List<BaseConsoleLog> _logEntries;
    private readonly object _assertionNumberLock = new();
    private int _assertionCount;
    private readonly object _outputLock = new();
    private readonly TextWriter _output;
    private readonly object _resultFilePathsLock = new();
    private readonly HashSet<string> _resultFilePaths = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Initializes a new log with optional initial entries and output writer.
    /// </summary>
    /// <param name="logEntries">Initial entries to copy into the log.</param>
    /// <param name="output">The writer for console-style log output. Defaults to <see cref="Console.Out"/>.</param>
    /// <param name="assertionOptions">Default options for assertions recorded by this log.</param>
    public BaseLog(IEnumerable<BaseConsoleLog>? logEntries = null, TextWriter? output = null, AssertionOptions? assertionOptions = null)
    {
        _logEntries = logEntries is null ? [] : [.. logEntries];
        _assertionCount = _logEntries.Count(entry => entry.IsAssertion);
        _output = output ?? Console.Out;
        AssertionOptions = assertionOptions ?? AssertionOptions.Default;
    }

    /// <summary>Gets the default assertion options for this log.</summary>
    public AssertionOptions AssertionOptions { get; }

    /// <summary>
    /// Gets a thread-safe snapshot of the log entries.
    /// </summary>
    public IReadOnlyList<BaseConsoleLog> LogEntries
    {
        get
        {
            lock (_logEntriesLock)
            {
                return [.. _logEntries];
            }
        }
    }

    /// <summary>
    /// Retrieves the list of log entries.
    /// </summary>
    /// <returns>List of <see cref="BaseConsoleLog"/> objects.</returns>
    public List<BaseConsoleLog> GetLogEntries()
    {
        return [.. LogEntries];
    }

    /// <summary>
    /// Registers a result file path for later test result attachment.
    /// </summary>
    /// <param name="path">The artifact file path to register.</param>
    public void AddResultFilePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        lock (_resultFilePathsLock)
        {
            _resultFilePaths.Add(path);
        }
    }

    /// <summary>
    /// Gets a snapshot of registered result file paths.
    /// </summary>
    /// <returns>A list of registered result file paths.</returns>
    public List<string> GetResultFilePaths()
    {
        lock (_resultFilePathsLock)
        {
            return [.. _resultFilePaths];
        }
    }

    /// <summary>
    /// Clears all registered result file paths.
    /// </summary>
    public void ClearResultFilePaths()
    {
        lock (_resultFilePathsLock)
        {
            _resultFilePaths.Clear();
        }
    }

    /// <summary>
    /// Writes log entries to a timestamped file in the configured output directory (synchronous).
    /// The SOFTLY_LOG_DIRECTORY environment variable overrides the default TestResults/Softly directory.
    /// </summary>
    public void DisposeBaseLog(bool enableOutputLogs)
    {
        if (enableOutputLogs)
        {
            GenerateBaseLogOutputAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        } else
        {
            Console.WriteLine("Output logs are disabled. ENABLE_OUTPUT_LOGS is false. Ensure ENABLE_OUTPUT_LOGS is set to true in the configuration to enable output logs.");
        }
    }

    /// <summary>
    /// Writes log entries to a timestamped file in the configured output directory (asynchronous).
    /// The SOFTLY_LOG_DIRECTORY environment variable overrides the default TestResults/Softly directory.
    /// </summary>
    public async Task DisposeBaseLogAsync(bool enableOutputLogs)
    {
        if (enableOutputLogs)
        {
            await GenerateBaseLogOutputAsync();
        } else
        {
            Console.WriteLine("Output logs are disabled. ENABLE_OUTPUT_LOGS is false. Ensure ENABLE_OUTPUT_LOGS is set to true in the configuration to enable output logs.");
        }
    }

    /// <summary>
    /// Writes log entries to a timestamped file in the configured output directory.
    /// </summary>
    private async Task GenerateBaseLogOutputAsync()
    {
        var configuredPath = Environment.GetEnvironmentVariable("SOFTLY_LOG_DIRECTORY");
        var path = string.IsNullOrWhiteSpace(configuredPath)
            ? Path.Combine(Environment.CurrentDirectory, "TestResults", "Softly")
            : configuredPath;
        Directory.CreateDirectory(path);

        // Generate unique filename: Output{yyyyMMddHHmmssffffff}_{8-char-guid}.txt
        // Example: Output20260509185257766991_a1b2c3d4.txt
        // Uses UTC timestamp with femtosecond precision + 8-character GUID suffix for uniqueness
        var fileName = $"Output{DateTime.UtcNow:yyyyMMddHHmmssffffff}_{Guid.NewGuid().ToString("N")[..8]}.txt";
        var filePath = Path.Combine(path, fileName);
        var content = ToString();

        await WriteFileWithRetryAsync(filePath, content);
    }

    /// <summary>
    /// Writes content to a file with retry logic to handle transient file locking issues.
    /// </summary>
    /// <param name="filePath">The full path to the file.</param>
    /// <param name="content">The content to write.</param>
    /// <param name="maxRetries">Maximum number of retry attempts.</param>
    /// <param name="delayMilliseconds">Initial delay between retries in milliseconds.</param>
    private static async Task WriteFileWithRetryAsync(string filePath, string content, int maxRetries = 3, int delayMilliseconds = 100)
    {
        for (var attempt = 0; attempt <= maxRetries; attempt++)
        {
            try
            {
                await File.WriteAllTextAsync(filePath, content);
                return;
            } catch (IOException) when (attempt < maxRetries)
            {
                // Use Task.Delay instead of Thread.Sleep to avoid blocking the thread.
                // This allows the thread pool to handle other work during the delay,
                // improving overall throughput especially when multiple tests run in parallel.
                // Exponential backoff: delays increase with each retry (100ms, 200ms, 300ms).
                await Task.Delay(delayMilliseconds * (attempt + 1));
            }
        }
    }

    /// <summary>
    /// Writes specified content to a file at a given path.
    /// </summary>
    /// <param name="path">The directory path.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The content to write.</param>
    public static void DisposeBaseLog(string path, string fileName, string content)
    {
        File.WriteAllText(Path.Combine(path, fileName), content);
    }

    /// <summary>
    /// Gets the total count of log entries.
    /// </summary>
    public int Count => LogEntries.Count;

    /// <summary>
    /// Gets the number of failed assertions in the log.
    /// </summary>
    public int FailCount => LogEntries.Count(entry => entry.LogLevel == LogLevel.Fail);

    /// <summary>
    /// Gets the number of passing assertions in the log.
    /// </summary>
    public int PassCount => LogEntries.Count(entry => entry.IsAssertion && entry.LogLevel == LogLevel.Pass);

    /// <summary>
    /// Gets the number of failed assertions in the log.
    /// </summary>
    public int AssertionFailCount => LogEntries.Count(entry => entry.IsAssertion && entry.LogLevel == LogLevel.Fail);

    /// <summary>
    /// Returns and writes the assertion summary, then removes assertion entries so the next summary starts fresh.
    /// </summary>
    /// <returns>The counts of passing and failing assertions.</returns>
    public AssertionSummary TakeAssertionSummary()
    {
        AssertionSummary summary;
        lock (_logEntriesLock)
        {
            var passed = _logEntries.Count(entry => entry.IsAssertion && entry.LogLevel == LogLevel.Pass);
            var failed = _logEntries.Count(entry => entry.IsAssertion && entry.LogLevel == LogLevel.Fail);
            summary = new AssertionSummary(passed, failed);
            _logEntries.RemoveAll(entry => entry.IsAssertion);
        }

        WriteLine($"[SUMMARY] {summary.Passed} passed, {summary.Failed} failed ({summary.Total} total).", false);
        return summary;
    }

    /// <summary>
    /// Throws a <see cref="SoftAssertionException"/> containing every recorded failure.
    /// Call this once at the end of a test to make accumulated soft failures fail the test.
    /// </summary>
    /// <exception cref="SoftAssertionException">The log contains one or more failed assertions.</exception>
    public void ThrowIfFailed()
    {
        var failures = LogEntries.Where(entry => entry.LogLevel == LogLevel.Fail).ToArray();
        if (failures.Length > 0)
        {
            throw new SoftAssertionException(failures);
        }
    }

    private void AddEntry(BaseConsoleLog entry)
    {
        lock (_logEntriesLock)
        {
            _logEntries.Add(entry);
        }
    }

    /// <summary>
    /// Gets the count of log entries with the "Info" log level.
    /// </summary>
    public int InfoCount
    {
        get { return LogEntries.Count(logRecord => logRecord.LogLevel == LogLevel.Info); }
    }

    /// <summary>
    /// Gets the count of log entries with the "Error" log level.
    /// </summary>
    public int ErrorCount
    {
        get { return LogEntries.Count(logRecord => logRecord.LogLevel == LogLevel.Error); }
    }

    /// <summary>
    /// Gets the count of log entries with the "Warning" log level.
    /// </summary>
    public int WarningCount
    {
        get { return LogEntries.Count(logRecord => logRecord.LogLevel == LogLevel.Warning); }
    }

    /// <summary>
    /// Writes a message to the console and optionally adds it to log entries.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <param name="addToLogEntries">Whether to add the message to log entries.</param>
    public void Write(string message, bool addToLogEntries = true)
    {
        if (addToLogEntries)
        {
            AddEntry(new BaseConsoleLog(message));
        }
        lock (_outputLock)
        {
            _output.Write(message);
        }
    }

    /// <summary>
    /// Writes a message followed by a new line to the console and optionally adds it to log entries.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <param name="addToLogEntries">Whether to add the message to log entries.</param>
    public void WriteLine(string message, bool addToLogEntries = true)
    {
        if (addToLogEntries)
        {
            AddEntry(new BaseConsoleLog(message));
        }
        lock (_outputLock)
        {
            _output.WriteLine(message);
        }
    }

    /// <summary>
    /// Logs an informational message.
    /// </summary>
    /// <param name="msg">The informational message to log.</param>
    public void Info(string msg)
    {
        Write(msg);
        lock (_outputLock)
        {
            _output.WriteLine();
        }
    }

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    /// <param name="msg">The warning message to log.</param>
    public void Warning(string msg)
    {
        var message = new StringBuilder().Append($"WARNING: {msg}");
        WriteLine(message.ToString(), false);
        var line = new BaseConsoleLog(msg, LogLevel.Warning);
        AddEntry(line);
    }

    /// <summary>
    /// Writes a pass message and records assertion details in the log entry.
    /// </summary>
    /// <param name="msg">The message to log.</param>
    /// <param name="passReason">The reason for passing, retained when structured assertion details are not provided.</param>
    /// <param name="isAssertion">If log is from assertion.</param>
    /// <param name="assertionDetails">Optional assertion type and expected/actual values.</param>
    /// <param name="assertionOptions">Options for controlling the output of passing assertions.</param>
    public void Pass(string msg, string passReason, bool isAssertion, string? assertionDetails = null, AssertionOptions? assertionOptions = null)
    {
        var assertionLog = isAssertion ? TestLogs.Log : this;
        if (isAssertion)
        {
            var options = assertionOptions ?? assertionLog.AssertionOptions;
            RecordAssertion(assertionLog,
                number => new BaseConsoleLog(msg, LogLevel.Pass, assertionDetails ?? passReason, true) { AssertionNumber = number },
                entry => BaseConsoleLog.FormatPass(entry, options.LogDetailedPassingAssertions),
                options.LogPassingAssertions);
            return;
        }

        assertionLog.WriteLine($"[PASS] {msg}", false);
        AddEntry(new BaseConsoleLog(msg, LogLevel.Pass, passReason, false));
    }

    /// <summary>
    /// Logs a "Fail" message with an associated error.
    /// </summary>
    /// <param name="msg">The message to log.</param>
    /// <param name="error">The associated error.</param>
    /// <param name="isAssertion">If log is from assertion.</param>
    /// <param name="failHard">If the failure should be treated as a hard failure.</param>
    public void Fail(string msg, ErrorMessage error, bool isAssertion, bool failHard = false)
    {
        Fail(msg, error, isAssertion, failHard, assertionDetails: null, assertionOptions: null);
    }

    /// <summary>
    /// Logs a structured assertion failure, keeping diagnostic details and the consumer message together.
    /// </summary>
    /// <param name="msg">The consumer-provided assertion message.</param>
    /// <param name="error">The associated failure reason.</param>
    /// <param name="isAssertion">If log is from assertion.</param>
    /// <param name="failHard">If the failure should be treated as a hard failure.</param>
    /// <param name="assertionDetails">Optional assertion type and expected/actual values.</param>
    /// <param name="assertionOptions">Optional options overriding the active log defaults.</param>
    public void Fail(string msg, ErrorMessage error, bool isAssertion, bool failHard, string? assertionDetails, AssertionOptions? assertionOptions = null)
    {
        var assertionLog = isAssertion ? TestLogs.Log : this;
        var options = assertionOptions ?? assertionLog.AssertionOptions;
        BaseConsoleLog CreateEntry(int? assertionNumber) => assertionDetails is null
            ? new BaseConsoleLog(msg, LogLevel.Fail, error, isAssertion) { AssertionNumber = assertionNumber }
            : new BaseConsoleLog(msg, LogLevel.Fail, error, isAssertion, assertionDetails) { AssertionNumber = assertionNumber };

        var line = isAssertion
            ? RecordAssertion(assertionLog, CreateEntry, BaseConsoleLog.FormatFailure)
            : CreateEntry(null);
        if (!isAssertion)
        {
            assertionLog.WriteLine(BaseConsoleLog.FormatFailure(line), false);
            AddEntry(line);
        }

        if (failHard || (isAssertion && options.FailHard))
        {
            throw new SoftAssertionException([line]);
        }
    }

    private BaseConsoleLog RecordAssertion(BaseLog assertionLog, Func<int?, BaseConsoleLog> createEntry, Func<BaseConsoleLog, string> formatOutput, bool writeOutput = true)
    {
        lock (assertionLog._assertionNumberLock)
        {
            var entry = createEntry(++assertionLog._assertionCount);
            if (writeOutput)
            {
                assertionLog.WriteLine($"{formatOutput(entry)}{Environment.NewLine}", false);
            }
            AddEntry(entry);
            if (!ReferenceEquals(assertionLog, this))
            {
                assertionLog.AddEntry(entry);
            }

            return entry;
        }
    }

    /// <summary>
    /// Logs an error message with an associated error.
    /// </summary>
    /// <param name="msg">The error message to log.</param>
    /// <param name="error">The associated error details.</param>
    /// <param name="isAssertion">If log is from assertion.</param>
    public void Error(string msg, ErrorMessage error, bool isAssertion)
    {
        var message = new StringBuilder()
            .Append("ERROR:")
            .Append(error.FailureReason);

        if (!string.IsNullOrEmpty(error.StackTrace))
        {
            message
                .Append("Stack Trace:")
                .Append(error.StackTrace);
        }

        WriteLine(message.ToString(), false);

        var line = new BaseConsoleLog($"{msg} - {error.FailureReason}", LogLevel.Error, error, isAssertion);

        AddEntry(line);
    }

    /// <summary>
    /// Logs an error based on an <see cref="ErrorMessage"/> object.
    /// </summary>
    /// <param name="error">The <see cref="ErrorMessage"/> object to log.</param>
    public void Error(ErrorMessage error)
    {
        var message = new StringBuilder()
            .Append("ERROR:")
            .Append(error.FailureReason);

        if (!string.IsNullOrEmpty(error.StackTrace))
        {
            message
                .Append("Stack Trace:")
                .Append(error.StackTrace);
        }

        WriteLine(message.ToString(), false);

        var line = new BaseConsoleLog(error.FailureReason, LogLevel.Error, error, false);
        AddEntry(line);
    }

    /// <summary>
    /// Logs a simple error message.
    /// </summary>
    /// <param name="msg">The error message to log.</param>
    public void Error(string msg)
    {
        var error = new ErrorMessage(msg);
        var line = new BaseConsoleLog(error.FailureReason, LogLevel.Error, error, false);
        var message = new StringBuilder()
            .Append("ERROR:")
            .Append(error.FailureReason);

        if (!string.IsNullOrEmpty(error.StackTrace))
        {
            message
                .Append("Stack Trace:")
                .Append(error.StackTrace);
        }

        WriteLine(message.ToString(), false);
        AddEntry(line);
    }

    /// <summary>
    /// Logs a known issue message.
    /// </summary>
    /// <param name="msg">The known issue message to log.</param>
    public void KnownIssue(string msg)
    {
        var line = new BaseConsoleLog(msg, LogLevel.KnownIssue);
        var message = new StringBuilder()
            .Append("KNOWN ISSUE:")
            .Append(msg)
            .ToString();

        WriteLine(message, false);
        AddEntry(line);
    }

    /// <summary>
    /// Logs a bug message.
    /// </summary>
    /// <param name="msg">The bug message to log.</param>
    public void Bug(string msg)
    {
        var line = new BaseConsoleLog(msg, LogLevel.Bug);
        var message = new StringBuilder()
            .Append("ACTIVE BUG LINKED:")
            .Append(msg)
            .ToString();

        WriteLine(message, false);
        AddEntry(line);
    }

    /// <summary>
    /// Converts all log entries to a single string with line breaks.
    /// </summary>
    /// <returns>A concatenated string of log entry messages.</returns>
    public override string ToString() => string.Join("\r\n", LogEntries.Select(entry => entry.Message).ToArray());

    /// <summary>
    /// Outputs all error messages in the log with their failure reasons.
    /// </summary>
    public void OutputErrors()
    {
        var errorNum = 1;
        var message = new StringBuilder();

        LogEntries
            .Where(errorEntry => errorEntry.LogLevel == LogLevel.Error)
            .ToList()
            .ForEach(errorEntry =>
            {
                message
                    .Clear()
                    .Append("ERROR:")
                    .Append(errorNum);

                WriteLine(message.ToString(), false);
                WriteLine(errorEntry.Error?.FailureReason ?? string.Empty, false);
                errorNum++;
            });
    }

    /// <summary>
    /// Outputs all failure messages in the log with their failure reasons.
    /// </summary>
    public void OutputFailures()
    {
        LogEntries
            .Where(failEntry => failEntry.LogLevel == LogLevel.Fail)
            .ToList()
            .ForEach(failEntry =>
            {
                WriteLine($"{BaseConsoleLog.FormatFailure(failEntry)}{Environment.NewLine}", false);
            });
    }
}