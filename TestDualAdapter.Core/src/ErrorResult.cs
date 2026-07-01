namespace TestDualAdapter.Core;

/// <summary>
/// Unified error output format. CLI checks the "Error:" prefix to set a non-zero
/// exit code (see CliHelper); MCP wraps exceptions via FromException.
/// Keeping the prefix stable is a contract across CLI, MCP, and callers.
/// </summary>
public static class ErrorResult
{
    public static string Error(string message) => $"Error: {message}";

    /// <summary>
    /// Map common exceptions to user-friendly "Error:" strings.
    /// Order matters: more specific types first.
    /// </summary>
    public static string FromException(Exception ex)
    {
        return ex switch
        {
            FileNotFoundException fnf =>
                Error($"File not found: {fnf.FileName}. Check the file path."),
            DirectoryNotFoundException =>
                Error($"Directory not found. Check the path and try again. ({ex.Message})"),
            UnauthorizedAccessException =>
                Error($"Permission denied. Check file access permissions. ({ex.Message})"),
            PathTooLongException =>
                Error($"Path too long. Move the file or use a shorter path. ({ex.Message})"),
            FormatException =>
                Error($"Invalid input format. Check the parameter value. ({ex.Message})"),
            ArgumentOutOfRangeException =>
                Error($"Value out of range. Check offset/length parameters. ({ex.Message})"),
            ArgumentException =>
                Error($"Invalid argument. ({ex.Message})"),
            InvalidOperationException =>
                Error($"Operation failed. {ex.Message}"),
            IOException =>
                Error($"I/O error. The file may be locked or corrupt. ({ex.Message})"),
            _ =>
                Error($"An unexpected error occurred. ({ex.GetType().FullName}: {ex.Message})")
        };
    }
}
