using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace TestDualAdapter.Core;

/// <summary>
/// Embedded documentation catalog. Markdown files under Docs/Embedded/ are compiled
/// into this assembly as resources (see the EmbeddedResource wildcard in the csproj)
/// and read here by topic — the topic is the file name without the .md extension.
/// The external .md files are the single source of truth; the content inside the
/// binary is a build artifact. Never hand-write documentation strings in code.
/// Consumers: the CLI "docs" command and the MCP "get_docs" tool.
/// </summary>
public static class DocCatalog
{
    private const string ResourcePrefix = "TestDualAdapter.Core.DocEmbedded.";

    private static readonly object Gate = new();
    private static Dictionary<string, string>? _cache;

    /// <summary>Get a topic's markdown, or null if the topic is unknown.</summary>
    /// <remarks>
    /// Single-file bundles return an empty set from GetManifestResourceNames, but
    /// fetching by exact resource name still works — so a cache miss falls through
    /// to a name-computed resource fetch, then to a disk fallback, before giving up.
    /// </remarks>
    public static string? Get(string topic)
    {
        var key = Normalize(topic);
        lock (Gate)
        {
            var cache = EnsureLoaded();
            if (cache.TryGetValue(key, out var content)) return content;

            var fetched = ReadResource(key) ?? ReadFromDisk(key);
            if (fetched != null) cache[key] = fetched;
            return fetched;
        }
    }

    /// <summary>
    /// List known topics (sorted). May be empty when resources are not enumerable
    /// and the docs directory is not on disk (published single-file) — the overview
    /// topic is the authoritative hand-written index in that case.
    /// </summary>
    public static IReadOnlyList<string> ListTopics()
    {
        lock (Gate)
        {
            var cache = EnsureLoaded();
            if (cache.Count == 0)
            {
                // Enumeration unavailable (single-file): fall back to a disk scan.
                foreach (var path in Directory.EnumerateFiles(DocsRoot(), "*.md"))
                {
                    var key = Normalize(Path.GetFileNameWithoutExtension(path));
                    if (!cache.ContainsKey(key)) cache[key] = File.ReadAllText(path);
                }
            }

            var topics = new List<string>(cache.Keys);
            topics.Sort(StringComparer.OrdinalIgnoreCase);
            return topics;
        }
    }

    private static Dictionary<string, string> EnsureLoaded()
    {
        if (_cache != null) return _cache;

        var cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var asm = typeof(DocCatalog).Assembly;
        foreach (var name in asm.GetManifestResourceNames())
        {
            if (!name.StartsWith(ResourcePrefix, StringComparison.Ordinal)) continue;
            if (!name.EndsWith(".md", StringComparison.Ordinal)) continue;

            var content = ReadResource(asm, name);
            if (content != null) cache[name[ResourcePrefix.Length..^3]] = content;
        }

        _cache = cache;
        return cache;
    }

    /// <summary>Fetch by exact resource name — reliable under single-file bundles.</summary>
    private static string? ReadResource(string key)
        => ReadResource(typeof(DocCatalog).Assembly, $"{ResourcePrefix}{key}.md");

    private static string? ReadResource(Assembly asm, string resourceName)
    {
        try
        {
            using var stream = asm.GetManifestResourceStream(resourceName);
            if (stream == null) return null;
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }
        catch
        {
            return null; // a missing resource is not fatal — disk fallback follows
        }
    }

    /// <summary>
    /// Disk fallback for when the embedded resource is missing (dev runs without a
    /// rebuild, single-file edge shapes): read Docs/Embedded/ from the app
    /// directory, the working directory, or the repo root relative to the build
    /// output. Returns null when none match.
    /// </summary>
    private static string? ReadFromDisk(string key)
    {
        try
        {
            foreach (var root in DiskRoots())
            {
                var path = Path.Combine(root, key + ".md");
                if (File.Exists(path)) return File.ReadAllText(path);
            }
        }
        catch
        {
            // fallback paths never throw
        }
        return null;
    }

    private static IEnumerable<string> DiskRoots()
    {
        yield return Path.Combine(AppContext.BaseDirectory, "Docs", "Embedded");
        yield return Path.Combine(Environment.CurrentDirectory, "Docs", "Embedded");
        // Dev runs execute from <repo>/<project>/bin/<config>/<tfm>: walk up to the repo root.
        yield return Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "Docs", "Embedded");
    }

    /// <summary>First docs root that exists on disk (for ListTopics' disk scan).</summary>
    private static string DocsRoot()
    {
        foreach (var root in DiskRoots())
        {
            if (Directory.Exists(root)) return root;
        }
        return DiskRoots().First();
    }

    private static string Normalize(string key)
        => key.Trim().Trim('/').Replace('\\', '/').ToLowerInvariant();
}
