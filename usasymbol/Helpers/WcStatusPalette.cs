using System.Text.RegularExpressions;
using USASymbol.Models.ViewModels.Wc;

namespace Usasymbol.Helpers;

/// <summary>
/// Assigns White Cube status swatches + Font Awesome icons to the categories of a law / yes-no / category
/// ranking. Data-driven: categories arrive in their configured order (map.category_order, then map.color_map,
/// then by count), a "no law / none / no" category becomes the white "none" swatch, the rest get a fixed
/// sequence that stays distinguishable in grey scale (fills of different lightness plus hatch patterns).
/// Icons follow the meaning of the label (ban, felon, penalty, permit, legal...), with a neutral default.
/// </summary>
public static class WcStatusPalette
{
    /// <summary>More categories than this are names (candy, TV show...), not statuses: no swatches.</summary>
    public const int MaxStatuses = 9;

    // Swatch sequence by number of non-"none" categories (strongest first). 3 = LawRanking mockup (5, 3, hatch).
    private static readonly string[][] Sequences =
    {
        Array.Empty<string>(),
        new[] { "4" },
        new[] { "4", "2" },
        new[] { "5", "3", "hatch" },
        new[] { "5", "3", "hatch", "1" },
        new[] { "5", "4", "3", "hatch", "1" },
        new[] { "5", "4", "3", "hatch", "2", "1" },
        new[] { "5", "4", "3", "hatch", "2", "1", "hatch-2" },
        new[] { "5", "4", "3", "hatch", "2", "1", "hatch-2", "dots" },
        new[] { "5", "4", "3", "hatch", "2", "1", "hatch-2", "dots", "none" },
    };

    private static readonly Regex NoneLabel = new(
        @"^(no|none|n/?a|0)$|no state law|federal law only|federal only|no statewide|not specified|no state[- ]specific|no state ban|^no state |no separate state|no routine|no rescue provision",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // First match wins. Order matters: specific meanings before generic "legal"/"restricted".
    private static readonly (Regex Pattern, string Icon)[] IconRules =
    {
        (Rx(@"^(no|none|n/?a|0)$|no state law|federal law only|federal only|no statewide|not specified|no state[- ]specific|no state ban|^no state |no separate|no routine|no rescue|no cap\b|no permit|no state death tax|^no tax|no tax on"), "fa-minus"),
        (Rx(@"felon"), "fa-user-slash"),
        (Rx(@"sales (banned|prohibited)"), "fa-store-slash"),
        (Rx(@"sales limited|limited sales"), "fa-ban"),
        (Rx(@"penalt|\bcrimes?\b|felony|misdemeanor|criminal|policing for profit"), "fa-gavel"),
        (Rx(@"moratorium|enjoined|paused|repealed|historical"), "fa-pause"),
        (Rx(@"total ban|full ban|functional ban|\bbann?ed\b|\bban\b|illegal|prohibit|not legal|not allowed|abolished|not authorized|never|fully illegal|none/prohibited"), "fa-ban"),
        (Rx(@"medical|cbd"), "fa-briefcase-medical"),
        (Rx(@"decriminal"), "fa-scale-balanced"),
        (Rx(@"licen[cs]e|permit|registration|required|\bid\b|presumption"), "fa-id-card"),
        (Rx(@"local|county|varies|depends|city"), "fa-location-dot"),
        (Rx(@"restrict|limit|condition|partial|only\b|threshold|\bcap\b|capped|special|ambiguous|tight"), "fa-sliders"),
        (Rx(@"very strict|^strict|strict both|red tape"), "fa-lock"),
        (Rx(@"moderate|middle|mixed|medium|sometimes|usually"), "fa-circle-half-stroke"),
        (Rx(@"lenient|relaxed|wild west|freedom"), "fa-feather"),
        (Rx(@"^yes$|\blegal\b|allowed|permitted|^open$|fully legal|universal|^full\b|unlimited|adopted|enacted|parity|protected|always|core|one-party|anyone"), "fa-check"),
        (Rx(@"\btax"), "fa-receipt"),
        (Rx(@"all-party|two-party"), "fa-user-group"),
        (Rx(@"duty to retreat|retreat"), "fa-person-walking-arrow-right"),
        (Rx(@"stand your ground"), "fa-shield-halved"),
    };

    private static Regex Rx(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static bool IsNone(string label) => NoneLabel.IsMatch(label.Trim());

    public static string IconFor(string label)
    {
        var text = label.Trim();
        foreach (var (pattern, icon) in IconRules)
            if (pattern.IsMatch(text)) return icon;
        return "fa-tag";
    }

    public static string Slug(string label)
    {
        var slug = Regex.Replace(label.Trim().ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
        return string.IsNullOrEmpty(slug) ? "status" : slug;
    }

    /// <summary>
    /// Builds the status list for categories in display order (strongest / configured first). Returns null when
    /// there are too many categories to read as statuses (then render plain text).
    /// </summary>
    public static IReadOnlyList<WcStatus>? Build(IReadOnlyList<(string Label, int Count)> categories,
        IReadOnlyDictionary<string, string>? colorMap = null)
    {
        if (categories.Count == 0 || categories.Count > MaxStatuses) return null;
        var noneIndex = -1;
        for (var i = 0; i < categories.Count; i++)
            if (IsNone(categories[i].Label)) { noneIndex = i; break; }

        var others = categories.Where((_, i) => i != noneIndex).ToList();
        if (others.Count >= Sequences.Length) return null;
        var sequence = Sequences[others.Count];
        var used = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<WcStatus>();
        var k = 0;
        for (var i = 0; i < categories.Count; i++)
        {
            var (label, count) = categories[i];
            var variant = i == noneIndex ? "none" : sequence[k++];
            // YAML map.color_map wins: the colours were chosen per ranking (green = legal, orange = illegal...).
            if (colorMap != null && colorMap.TryGetValue(label.Trim(), out var token)
                && WcMapPalette.TokenVariant(token) is string semantic)
                variant = semantic;
            var value = Slug(label);
            while (!used.Add(value)) value += "-x";
            result.Add(new WcStatus(label, variant, IconFor(label), value, count));
        }
        // "none" always reads last in legends and chips.
        return result.OrderBy(s => s.Variant == "none" ? 1 : 0).ToList();
    }
}
