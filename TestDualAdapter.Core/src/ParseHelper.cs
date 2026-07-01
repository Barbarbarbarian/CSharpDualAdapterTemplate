using System.Globalization;

namespace TestDualAdapter.Core;

/// <summary>
/// Shared parameter parsing for CLI and MCP. Supports 0x-prefixed hex integers
/// (e.g. "0x401000"), decimal, and hex-string / hex-pattern parsing for byte data.
/// </summary>
public static class ParseHelper
{
    public static long ParseInt(object? value)
    {
        if (value is null)
            throw new ArgumentNullException(nameof(value), "Required option is missing. Use --help for usage.");
        return value switch
        {
            int i => i,
            long l => l,
            string s => ParseIntString(s),
            _ => throw new FormatException($"Cannot parse integer from {value.GetType().Name}: {value}")
        };
    }

    public static int ParseInt32(object value) => (int)ParseInt(value);

    public static long ParseInt64(string value) => ParseIntString(value);

    /// <summary>Parse a hex string like "90 90 50" or "9090-50" into bytes.</summary>
    public static byte[] ParseHexString(string hex)
    {
        var cleaned = hex.Replace(" ", "").Replace("-", "");
        if (cleaned.Length % 2 != 0)
            throw new FormatException($"Hex string must have even length, got {cleaned.Length}");
        return Convert.FromHexString(cleaned);
    }

    /// <summary>
    /// Parse a hex pattern with ?? wildcards into (pattern, mask).
    /// Mask byte is 0xFF for a literal byte, 0x00 for a wildcard.
    /// </summary>
    public static (byte[] Pattern, byte[] Mask) ParseHexPattern(string hex)
    {
        var cleaned = hex.Replace(" ", "");
        if (cleaned.Length % 2 != 0)
            throw new FormatException($"Hex pattern must have even length, got {cleaned.Length}");

        var len = cleaned.Length / 2;
        var pattern = new byte[len];
        var mask = new byte[len];

        for (var i = 0; i < len; i++)
        {
            var seg = cleaned.AsSpan(i * 2, 2);
            if (seg[0] == '?' && seg[1] == '?')
            {
                pattern[i] = 0;
                mask[i] = 0;
            }
            else
            {
                pattern[i] = byte.Parse(seg, NumberStyles.HexNumber);
                mask[i] = 0xFF;
            }
        }

        return (pattern, mask);
    }

    private static long ParseIntString(string s)
    {
        s = s.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return long.Parse(s[2..], NumberStyles.HexNumber);
        return long.Parse(s);
    }
}
