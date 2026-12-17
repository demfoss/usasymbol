using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace USASymbol.Helpers;

/// <summary>Static geography data for the White Cube tile map and geo map.</summary>
public static class WcGeo
{
    /// <summary>Tile-map grid position (column, row) on an 11 x 8 grid, from the StatesHub mockup. DC sits under MD.</summary>
    public static readonly IReadOnlyDictionary<string, (int Col, int Row)> Tiles = new Dictionary<string, (int, int)>
    {
        ["AK"] = (1, 1), ["ME"] = (11, 1), ["VT"] = (10, 2), ["NH"] = (11, 2),
        ["WA"] = (1, 3), ["ID"] = (2, 3), ["MT"] = (3, 3), ["ND"] = (4, 3), ["MN"] = (5, 3), ["WI"] = (6, 3), ["IL"] = (7, 3), ["MI"] = (8, 3), ["NY"] = (9, 3), ["RI"] = (10, 3), ["MA"] = (11, 3),
        ["OR"] = (1, 4), ["NV"] = (2, 4), ["WY"] = (3, 4), ["SD"] = (4, 4), ["IA"] = (5, 4), ["IN"] = (6, 4), ["OH"] = (7, 4), ["PA"] = (8, 4), ["NJ"] = (9, 4), ["CT"] = (10, 4),
        ["CA"] = (1, 5), ["UT"] = (2, 5), ["CO"] = (3, 5), ["NE"] = (4, 5), ["MO"] = (5, 5), ["KY"] = (6, 5), ["WV"] = (7, 5), ["VA"] = (8, 5), ["MD"] = (9, 5), ["DE"] = (10, 5),
        ["AZ"] = (2, 6), ["NM"] = (3, 6), ["KS"] = (4, 6), ["AR"] = (5, 6), ["TN"] = (6, 6), ["NC"] = (7, 6), ["SC"] = (8, 6), ["DC"] = (9, 6),
        ["OK"] = (3, 7), ["LA"] = (4, 7), ["MS"] = (5, 7), ["AL"] = (6, 7), ["GA"] = (7, 7),
        ["HI"] = (1, 8), ["TX"] = (3, 8), ["FL"] = (9, 8),
    };

    public static readonly IReadOnlyDictionary<string, string> Names = new Dictionary<string, string>
    {
        ["AL"] = "Alabama", ["AK"] = "Alaska", ["AZ"] = "Arizona", ["AR"] = "Arkansas", ["CA"] = "California",
        ["CO"] = "Colorado", ["CT"] = "Connecticut", ["DE"] = "Delaware", ["FL"] = "Florida", ["GA"] = "Georgia",
        ["HI"] = "Hawaii", ["ID"] = "Idaho", ["IL"] = "Illinois", ["IN"] = "Indiana", ["IA"] = "Iowa",
        ["KS"] = "Kansas", ["KY"] = "Kentucky", ["LA"] = "Louisiana", ["ME"] = "Maine", ["MD"] = "Maryland",
        ["MA"] = "Massachusetts", ["MI"] = "Michigan", ["MN"] = "Minnesota", ["MS"] = "Mississippi", ["MO"] = "Missouri",
        ["MT"] = "Montana", ["NE"] = "Nebraska", ["NV"] = "Nevada", ["NH"] = "New Hampshire", ["NJ"] = "New Jersey",
        ["NM"] = "New Mexico", ["NY"] = "New York", ["NC"] = "North Carolina", ["ND"] = "North Dakota", ["OH"] = "Ohio",
        ["OK"] = "Oklahoma", ["OR"] = "Oregon", ["PA"] = "Pennsylvania", ["RI"] = "Rhode Island", ["SC"] = "South Carolina",
        ["SD"] = "South Dakota", ["TN"] = "Tennessee", ["TX"] = "Texas", ["UT"] = "Utah", ["VT"] = "Vermont",
        ["VA"] = "Virginia", ["WA"] = "Washington", ["WV"] = "West Virginia", ["WI"] = "Wisconsin", ["WY"] = "Wyoming",
        ["DC"] = "Washington, D.C.",
    };

    /// <summary>States too small to label on the geo map; shown in the small-states key instead.</summary>
    public static readonly string[] SmallStates = { "VT", "NH", "MA", "RI", "CT", "NJ", "DE", "MD", "DC" };

    /// <summary>Map scale (light -> dark), same as --wc-map-1..5.</summary>
    public static readonly string[] Scale = { "#DCE3FA", "#A9B8F0", "#6F86DE", "#1F3BB3", "#14267A" };
    public const string NoData = "#E3E5EA";

    public static string Fill(int bin) => bin >= 0 && bin < Scale.Length ? Scale[bin] : NoData;
    public static string Fg(int bin) => bin < 0 ? "#5A5F6B" : bin < 3 ? "#111111" : "#FFFFFF";

    /// <summary>Theme palettes for data maps (light -> dark, 5 steps): "blue" (default), "green" (nature,
    /// farming, environment), "warm" (crime, risk, disasters). Dark text on steps 0-2, white on 3-4 (AA contrast).</summary>
    public static readonly IReadOnlyDictionary<string, string[]> Palettes = new Dictionary<string, string[]>
    {
        ["blue"] = Scale,
        ["green"] = new[] { "#DDF1E4", "#A7DABA", "#5DB27F", "#23774A", "#134D2E" },
        ["warm"] = new[] { "#FDE6D3", "#F8BB8E", "#EE874B", "#B9461A", "#7E2A0D" },
    };

    public static string Fill(int bin, string? palette)
    {
        var p = palette != null && Palettes.TryGetValue(palette, out var arr) ? arr : Scale;
        return bin >= 0 && bin < p.Length ? p[bin] : NoData;
    }

    private static readonly ConcurrentDictionary<string, string> SvgCache = new();

    /// <summary>
    /// Inner markup of wwwroot/maps/us-states.svg (state paths, borders, labels) without its own
    /// &lt;svg&gt; wrapper and &lt;style&gt;. Each label &lt;text&gt; gets data-c="XX" so it can be colored per state.
    /// </summary>
    public static string UsStatesInner(string webRootPath)
    {
        var path = Path.Combine(webRootPath, "maps", "us-states.svg");
        return SvgCache.GetOrAdd(path, p =>
        {
            var svg = File.ReadAllText(p);
            var start = svg.IndexOf("</defs>", StringComparison.Ordinal);
            var end = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var inner = start >= 0 && end > start ? svg[(start + 7)..end] : svg;
            inner = Regex.Replace(inner, @"<text([^>]*)>([A-Z]{2})</text>", "<text$1 data-c=\"$2\">$2</text>");
            return inner;
        });
    }
}
