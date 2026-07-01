namespace TestDualAdapter.Core;

/// <summary>
/// Truncate tool output to TemplateConfig.McpOutputMaxLength, reserving room for
/// a truncation note and cutting at a newline boundary to avoid mid-line breaks.
/// </summary>
public static class McpOutput
{
    public static string Truncate(string output)
    {
        var maxLength = TemplateConfig.McpOutputMaxLength;
        if (output.Length <= maxLength) return output;

        // Reserve ~200 chars for the truncation note
        var cut = maxLength - 200;
        // Cut at the last newline to avoid mid-line break
        var lastNewline = output.LastIndexOf('\n', cut);
        if (lastNewline > cut / 2) cut = lastNewline;

        return output[..cut]
               + $"\n\n[Output truncated at {maxLength / 1024} KB."
               + " Use CLI or narrow search parameters for full results.]";
    }
}
