namespace TestDualAdapter.Core;

/// <summary>
/// Returns Console.Error when stderr is a real terminal, null when redirected
/// (pipe or file). Human users see progress dots; agents consuming stdout get
/// clean output. Use as <c>ProgressWriter.Instance?.WriteLine("...")</c>.
/// </summary>
public static class ProgressWriter
{
    /// <summary>
    /// Console.Error if stderr is a terminal, null if redirected.
    /// </summary>
    public static TextWriter? Instance =>
        Console.IsErrorRedirected ? null : Console.Error;
}
