using System.ComponentModel;
using ModelContextProtocol.Server;
using TestDualAdapter.Core;

namespace TestDualAdapter.MCP.Tools;

/// <summary>
/// Sample MCP tools demonstrating the shared output conventions:
/// - McpOutput.Truncate to cap output length
/// - ErrorResult.FromException for uniform "Error:" handling
/// Replace these with your project's real tools.
/// </summary>
internal class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public string GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        try
        {
            if (min >= max)
                return McpOutput.Truncate(ErrorResult.Error($"min ({min}) must be less than max ({max})."));
            var value = Random.Shared.Next(min, max);
            return McpOutput.Truncate($"Random number: {value}");
        }
        catch (Exception ex)
        {
            return ErrorResult.FromException(ex);
        }
    }
}
