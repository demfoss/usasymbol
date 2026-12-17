using System.Globalization;
using USASymbol.Models.Content;

namespace Usasymbol.Helpers;

/// <summary>
/// White Cube map palettes. Rankings set their map colours in Content YAML (map.color_scheme, map.color_map);
/// this maps them to 5-step accessible ramps (CSS classes wc-pal--{key} in wc-status.css override
/// --wc-map-1..5, so map fills, legend, small-states key, status swatches and chips change together).
/// Steps 1–3 carry dark labels, 4–5 white labels (all ≥ 4.5:1). Diverging ramps have dark ends (white labels).
/// No color_scheme (or the default "blue") falls back to the ranking category.
/// </summary>
public static class WcMapPalette
{
    public static readonly string[] Keys = ["cobalt", "green", "teal", "purple", "red", "orange", "amber", "redgreen", "diverging"];

    public static string For(PageMap? map, string? category)
    {
        var scheme = (map?.ColorScheme ?? "").Trim().ToLowerInvariant();
        var fromScheme = scheme switch
        {
            "green" => "green",
            "teal" => "teal",
            "purple" => "purple",
            "red" or "pink" => "red",
            "orange" => "orange",
            "amber" or "yellow" or "warm" => "amber",
            "red-green" => "redgreen",
            "diverging" => "diverging",
            _ => null
        };
        if (fromScheme != null) return fromScheme;
        return (category ?? "").Trim().ToLowerInvariant() switch
        {
            "agriculture" or "environment" or "nature" or "outdoors" or "parks" => "green",
            "crime" or "safety" or "disasters" or "health" => "red",
            _ => "cobalt"
        };
    }

    /// <summary>Diverging ramps have a dark first step (white label).</summary>
    public static bool DarkFirstStep(string palette) => palette is "redgreen" or "diverging";

    // color_map tokens (YAML) → swatch colours. Mid tones carry dark labels; "-dark" tones white labels.
    private static readonly Dictionary<string, string> Tokens = new(StringComparer.OrdinalIgnoreCase)
    {
        ["green"] = "#74C476", ["green-dark"] = "#1B7837", ["green-light"] = "#C7E9C0",
        ["red"] = "#E05A56", ["red-dark"] = "#A61B1B", ["red-light"] = "#F8C9C7",
        ["orange"] = "#F59E4C", ["orange-dark"] = "#B4470F", ["orange-light"] = "#FDD9B5",
        ["amber"] = "#F2C14E", ["yellow"] = "#F7DC6F",
        ["blue"] = "#6F86DE", ["blue-dark"] = "#1F3BB3", ["blue-light"] = "#DCE3FA",
        ["purple"] = "#A083DA", ["purple-dark"] = "#5B3AA6",
        ["teal"] = "#4FB3A9", ["teal-dark"] = "#0F766E",
        ["gray"] = "#A0A4AD", ["grey"] = "#A0A4AD", ["gray-light"] = "#E3E5EA", ["grey-light"] = "#E3E5EA",
        ["gray-dark"] = "#5A5F6B", ["slate"] = "#A0A4AD",
    };

    /// <summary>Status variant for a color_map token ("c-green"), or null when the token is unknown.</summary>
    public static string? TokenVariant(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var t = token.Trim().ToLowerInvariant();
        return Tokens.ContainsKey(t) ? "c-" + t : null;
    }

    public static string? VariantHex(string variant)
        => variant.StartsWith("c-", StringComparison.Ordinal) && Tokens.TryGetValue(variant[2..], out var hex) ? hex : null;

    /// <summary>Label colour on a fill: ink on light fills, white on dark fills.</summary>
    public static string LabelOn(string hex)
    {
        double Lin(int c) { var s = c / 255d; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); }
        var h = hex.TrimStart('#');
        if (h.Length != 6) return "#111111";
        var r = int.Parse(h[..2], NumberStyles.HexNumber);
        var g = int.Parse(h[2..4], NumberStyles.HexNumber);
        var b = int.Parse(h[4..], NumberStyles.HexNumber);
        var l = 0.2126 * Lin(r) + 0.7152 * Lin(g) + 0.0722 * Lin(b);
        return l > 0.18 ? "#111111" : "#FFFFFF";
    }
}
