using System.CommandLine;
using System.Text;
using TestDualAdapter.CLI;
using TestDualAdapter.Core;

// MCP clients and other pipe consumers read stdout; keep it clean.
Console.OutputEncoding = Encoding.UTF8;

// ── Root command with a sample subcommand demonstrating the shared utilities ──
// Replace these with your project's real commands. The wiring below (CliHelper,
// ErrorResult, ProgressWriter) is the pattern to keep.
var rootCommand = new RootCommand("TestDualAdapter - dual CLI/MCP adapter template");

// Sample command: parse an integer (0x supported), echo it, show progress on stderr.
var echoCommand = new Command("echo", "Echo an integer value (demonstrates ParseHelper + output wiring)");
var valueOpt = new Option<string>("--value", "-v") { Description = "Integer to echo (supports 0x hex prefix)", Required = true };
echoCommand.Options.Add(valueOpt);
echoCommand.SetAction(parseResult =>
{
    // Progress goes to stderr only when stderr is a terminal (see ProgressWriter);
    // redirected stdout/stderr stays clean for machine consumers.
    ProgressWriter.Instance?.WriteLine("parsing value...");

    try
    {
        var value = ParseHelper.ParseInt64(parseResult.GetValue(valueOpt)!);
        // CliHelper writes the line and returns the exit code (1 if "Error:" prefix).
        return CliHelper.WriteResult(
            $"Value: {value} (0x{value:X})");
    }
    catch (Exception ex)
    {
        // ErrorResult.Error produces the "Error:" prefix; WriteResult returns 1 for it.
        return CliHelper.WriteResult(ErrorResult.FromException(ex));
    }
});
rootCommand.Subcommands.Add(echoCommand);

// ── Invoke: Parse(args).Invoke() returns the exit code directly ──
// In System.CommandLine 3.0, SetAction can return an int exit code, and
// Parse(args).Invoke() propagates it. No Math.Max/Environment.ExitCode hack needed.
try
{
    return rootCommand.Parse(args).Invoke();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Fatal error: [{ex.GetType().FullName}] {ex.Message}");
    return 1;
}
