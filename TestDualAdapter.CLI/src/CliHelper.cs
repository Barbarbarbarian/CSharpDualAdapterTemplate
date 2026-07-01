using TestDualAdapter.Core;

namespace TestDualAdapter.CLI;

/// <summary>
/// Write a result line to stdout and return the process exit code: 1 if the line
/// starts with "Error:" (the prefix produced by ErrorResult.Error), 0 otherwise.
/// </summary>
/// <remarks>
/// System.CommandLine 3.0 lets SetAction return an int exit code directly, so
/// the exit-code contract is explicit rather than relying on Environment.ExitCode.
/// </remarks>
internal static class CliHelper
{
    // Must match the prefix produced by ErrorResult.Error()
    private const string ErrorPrefix = "Error:";

    /// <summary>Write the result to stdout; return 1 if it's an error line, else 0.</summary>
    public static int WriteResult(string result)
    {
        Console.WriteLine(result);
        return result.StartsWith(ErrorPrefix, StringComparison.Ordinal) ? 1 : 0;
    }
}
