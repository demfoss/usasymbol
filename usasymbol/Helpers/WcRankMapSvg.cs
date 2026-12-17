using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using USASymbol.Helpers;

namespace Usasymbol.Helpers;

/// <summary>State outlines from wwwroot/maps/us-states.svg, by postal code, for drawing an outline on top of
/// the white "no law" states of a status map (the shared borders are white, so white states would vanish).</summary>
public static class WcRankMapSvg
{
    private static readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string[]>> Cache = new();
    private static readonly Regex PathRx = new(@"<path\s+class=""([a-z]{2})""[^>]*?\sd=""([^""]+)""", RegexOptions.Compiled);

    public static IReadOnlyDictionary<string, string[]> Paths(string webRootPath)
    {
        return Cache.GetOrAdd(webRootPath, root =>
        {
            var inner = WcGeo.UsStatesInner(root);
            return PathRx.Matches(inner)
                .GroupBy(m => m.Groups[1].Value.ToUpperInvariant())
                .ToDictionary(g => g.Key, g => g.Select(m => m.Groups[2].Value).ToArray(), StringComparer.OrdinalIgnoreCase);
        });
    }
}
