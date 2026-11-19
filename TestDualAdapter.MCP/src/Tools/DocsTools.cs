using System.ComponentModel;
using ModelContextProtocol.Server;
using TestDualAdapter.Core;

namespace TestDualAdapter.MCP.Tools;

/// <summary>
/// Documentation tools serving the same embedded catalog as the CLI "docs" command
/// (DocCatalog over Docs/Embedded/*.md). No arguments returns the overview, which
/// lists every available topic. Replace the sample topics with your project's real
/// documentation.
/// </summary>
internal class DocsTools
{
    [McpServerTool]
    [Description("Get embedded documentation. Omit topic for the overview listing all topics.")]
    public string GetDocs(
        [Description("Topic name (see the overview for the list)")] string? topic = null)
    {
        var key = string.IsNullOrWhiteSpace(topic) ? "overview" : topic;

        var content = DocCatalog.Get(key);
        if (content != null) return McpOutput.Truncate(content);

        // Unknown topic: list what is available when the catalog is enumerable.
        var available = DocCatalog.ListTopics();
        return McpOutput.Truncate(available.Count > 0
            ? ErrorResult.Error($"Unknown topic '{key}'. Available: {string.Join(", ", available)}")
            : ErrorResult.Error($"Unknown topic '{key}'. Call without arguments for the overview."));
    }
}
