namespace TestDualAdapter.Core;

/// <summary>
/// Central configuration constants. These can be overridden at runtime via the
/// environment variables shown on each property, making the tool tunable without
/// code changes (useful for AI agents that hit output limits).
/// </summary>
public static class TemplateConfig
{
    /// <summary>Default MCP output cap: 500 KB. Override via MCP_OUTPUT_MAX_LENGTH.</summary>
    public const int DefaultMcpOutputMaxLength = 500 * 1024;

    /// <summary>
    /// Maximum length (chars) of a string returned by an MCP tool before truncation.
    /// See McpOutput.Truncate. Override with the MCP_OUTPUT_MAX_LENGTH env var.
    /// </summary>
    public static int McpOutputMaxLength =>
        int.TryParse(Environment.GetEnvironmentVariable("MCP_OUTPUT_MAX_LENGTH"), out var v) && v > 0
            ? v
            : DefaultMcpOutputMaxLength;
}
