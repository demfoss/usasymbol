using System.Globalization;
using System.Text.RegularExpressions;

namespace USASymbol.Models.ViewModels.Wc;

// White Cube state symbol page (stage 6). One shell for every symbol type:
// _WcSymHero (exhibit + label + tabs), _WcSymTail (across the states, FAQ, sources, prev/next),
// _WcSymRail (sidebar lists). Spec: docs/design/whitecube-2026-12/SYMBOL-TYPES.md

/// <summary>Hero of a symbol page: the "exhibit" on a plinth (left) and the "label" (right).</summary>
public sealed class WcSymHero
{
    public ISymbolDetailViewModel Page { get; set; } = null!;
    public List<WcCrumb> Crumbs { get; set; } = new();

    /// <summary>Code label on the plinth, e.g. "CA · FLAG · 1911".</summary>
    public string? Tag { get; set; }
    /// <summary>Font Awesome class of the round badge (fa-flag).</summary>
    public string Icon { get; set; } = "fa-star";

    /// <summary>flag | photo | contain | text | swatch</summary>
    public string Exhibit { get; set; } = "photo";
    public string? ImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    public int ImageWidth { get; set; } = 1200;
    public int ImageHeight { get; set; } = 900;
    /// <summary>Photo credit / caption shown under the plinth.</summary>
    public string? Credit { get; set; }

    /// <summary>Text exhibit (motto, nickname, plate slogan, song title...). Rendered in quotes unless <see cref="TextQuoted"/> is false.</summary>
    public string? Text { get; set; }
    public bool TextQuoted { get; set; } = true;
    /// <summary>Small mono label above the text exhibit ("LATIN").</summary>
    public string? TextLabel { get; set; }
    /// <summary>Line under the text exhibit (translation, "Words by ...").</summary>
    public string? TextNote { get; set; }

    /// <summary>Plinth background for the color exhibit.</summary>
    public string? Swatch { get; set; }
    /// <summary>Extra colors shown as a band on the color plinth.</summary>
    public List<WcSymColor> Palette { get; set; } = new();

    public string? Eyebrow { get; set; }
    public string H1 { get; set; } = "";
    /// <summary>Scientific name, shown italic under the H1.</summary>
    public string? H1Note { get; set; }
    /// <summary>Plain sub line under the H1 (action type, formula...).</summary>
    public string? H1Sub { get; set; }
    public string? Lead { get; set; }
    public List<QuickFactItem> Facts { get; set; } = new();

    /// <summary>Copy buttons (HEX / RGB / CMYK / Pantone) under the facts.</summary>
    public List<WcSymSpec> Specs { get; set; } = new();
    public string? SpecsNote { get; set; }

    public List<WcSymButton> Buttons { get; set; } = new();
    public string? ButtonsNote { get; set; }

    /// <summary>Audio offered in the label (only when the file exists).</summary>
    public string? AudioSrc { get; set; }
    public string? AudioLabel { get; set; }

    public List<WcSymTab> Tabs { get; set; } = new();
}

public sealed record WcSymColor(string Name, string Hex);
public sealed record WcSymSpec(string Label, string Value);
/// <summary>Label button. With <c>Items</c> it renders as a small disclosure menu (PNG sizes).</summary>
public sealed record WcSymButton(string Label, string Href, bool Primary = false, string? Icon = null, string? Download = null, bool External = false, IReadOnlyList<WcSymButton>? Items = null);
public sealed record WcSymTab(string Href, string Label);

/// <summary>Bottom of the main column + sidebar of a symbol page.</summary>
public sealed class WcSymTail
{
    public ISymbolDetailViewModel Page { get; set; } = null!;
    /// <summary>Page H1, used in the citation line.</summary>
    public string Title { get; set; } = "";
    /// <summary>Lower-case noun: "flag", "freshwater fish".</summary>
    public string Noun { get; set; } = "symbol";
    public string? QuizUrl { get; set; }
    public string? QuizLabel { get; set; }
    /// <summary>Hide "Across the states" (national symbols).</summary>
    public bool ShowAcross { get; set; } = true;
}

public static class WcSym
{
    private static readonly Dictionary<string, string> Icons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["flag"] = "fa-flag", ["bird"] = "fa-dove", ["flower"] = "fa-spa", ["tree"] = "fa-tree",
        ["nickname"] = "fa-tag", ["motto"] = "fa-quote-left", ["state-seal"] = "fa-stamp", ["seal"] = "fa-stamp",
        ["coat-of-arms"] = "fa-shield-halved", ["color"] = "fa-palette", ["amphibian"] = "fa-frog",
        ["insect"] = "fa-bug", ["mammal"] = "fa-paw", ["fish"] = "fa-fish", ["song"] = "fa-music",
        ["dance"] = "fa-music", ["fossil"] = "fa-bone", ["dinosaur"] = "fa-dragon", ["mineral"] = "fa-gem",
        ["gemstone"] = "fa-gem", ["rock"] = "fa-mountain", ["beverage"] = "fa-mug-hot", ["food"] = "fa-utensils",
        ["soil"] = "fa-layer-group", ["firearm"] = "fa-crosshairs", ["license-plate"] = "fa-car",
        ["sport"] = "fa-trophy", ["sports"] = "fa-trophy", ["reptile"] = "fa-staff-snake",
    };

    public static string Icon(string? type) => type != null && Icons.TryGetValue(type, out var i) ? i : "fa-star";

    /// <summary>"State Freshwater Fish" -> "freshwater fish".</summary>
    public static string Noun(string? designation, string fallback = "symbol")
    {
        var d = (designation ?? "").Trim();
        if (d.StartsWith("State ", StringComparison.OrdinalIgnoreCase)) d = d[6..];
        if (d.StartsWith("Official ", StringComparison.OrdinalIgnoreCase)) d = d[9..];
        d = d.Trim();
        return string.IsNullOrWhiteSpace(d) ? fallback : d.ToLowerInvariant();
    }

    public static string Plural(string noun)
    {
        if (string.IsNullOrWhiteSpace(noun)) return "symbols";
        if (noun.EndsWith("fish", StringComparison.OrdinalIgnoreCase) || noun.EndsWith("s", StringComparison.OrdinalIgnoreCase)) return noun;
        if (noun.EndsWith("y", StringComparison.OrdinalIgnoreCase) && noun.Length > 2 && !"aeiou".Contains(char.ToLowerInvariant(noun[^2]))) return noun[..^1] + "ies";
        if (noun.EndsWith("ch", StringComparison.OrdinalIgnoreCase) || noun.EndsWith("sh", StringComparison.OrdinalIgnoreCase)) return noun + "es";
        return noun + "s";
    }

    /// <summary>Title case that keeps short joining words lower case ("Coat of Arms").</summary>
    public static string Title(string s)
    {
        var t = CultureInfo.InvariantCulture.TextInfo.ToTitleCase((s ?? "").ToLowerInvariant());
        return Regex.Replace(t, @"(?<=\S )(Of|And|The|In|On|For|A|An)(?= )", m => m.Value.ToLowerInvariant());
    }

    /// <summary>"CA · FLAG · 1911" (parts that are empty are skipped).</summary>
    public static string Tag(string? abbr, string noun, int? year)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(abbr)) parts.Add(abbr.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(noun)) parts.Add(noun.Trim().ToUpperInvariant());
        if (year is > 0) parts.Add(year.Value.ToString(CultureInfo.InvariantCulture));
        return string.Join(" · ", parts);
    }

    /// <summary>Markdown/HTML to plain text (for leads and attributes).</summary>
    public static string Plain(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var t = Regex.Replace(s, @"\[(.*?)\]\((.*?)\)", "$1");
        t = Regex.Replace(t, "<.*?>", " ");
        t = Regex.Replace(t, @"\*\*(.*?)\*\*", "$1");
        t = Regex.Replace(t, @"(?<!\w)\*(?!\s)(.+?)(?<!\s)\*(?!\w)", "$1");
        t = System.Net.WebUtility.HtmlDecode(t);
        return Regex.Replace(t, @"\s+", " ").Trim();
    }

    /// <summary>First markdown link in a string: (label, url), or null.</summary>
    public static (string Label, string Url)? FirstLink(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        var m = Regex.Match(s, @"\[(.*?)\]\((https?://[^)\s]+|/[^)\s]*)\)");
        return m.Success ? (m.Groups[1].Value, m.Groups[2].Value) : null;
    }

    /// <summary>Default crumbs: Home / State / Symbols / Type. Type is singular (plan) and links to its list page.</summary>
    public static List<WcCrumb> Crumbs(ISymbolDetailViewModel m, string? typeSingular = null)
    {
        var single = string.IsNullOrWhiteSpace(typeSingular) ? Title(Noun(m.SymbolTypeName)) : typeSingular;
        if (m.IsNationalSymbol)
        {
            return new List<WcCrumb> { new("Home", "/"), new("National symbols", "/national-symbols"), new(single) };
        }
        var list = new List<WcCrumb> { new("Home", "/") };
        if (!string.IsNullOrWhiteSpace(m.State?.Name)) list.Add(new(m.State!.Name, $"/states/{m.State.Slug}"));
        list.Add(new("Symbols", "/symbols"));
        var plural = (m.SymbolTypePlural ?? "").Trim();
        list.Add(new(single, string.IsNullOrWhiteSpace(plural) ? null : $"/symbols/{plural}"));
        return list;
    }
}

/// <summary>Color cards block (flag colors, state colors): HEX from data, RGB/CMYK converted from it.</summary>
public sealed class WcSymColors
{
    public string? Heading { get; set; }
    public string HeadingTag { get; set; } = "h3";
    public string? Id { get; set; }
    public List<WcSymColorSpec> Items { get; set; } = new();
    public string? Note { get; set; }
}

public sealed record WcSymColorSpec(string Name, string Hex, string? Pantone = null, string? Rgb = null, string? Cmyk = null)
{
    public static (int R, int G, int B)? Parse(string? hex)
    {
        var h = (hex ?? "").Trim().TrimStart('#');
        if (h.Length == 3) h = string.Concat(h.Select(c => new string(c, 2)));
        if (h.Length != 6 || !int.TryParse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v)) return null;
        return ((v >> 16) & 255, (v >> 8) & 255, v & 255);
    }

    public string RgbText => !string.IsNullOrWhiteSpace(Rgb) ? Rgb! : Parse(Hex) is { } c ? $"{c.R}, {c.G}, {c.B}" : "";

    public string CmykText
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Cmyk)) return Cmyk!;
            if (Parse(Hex) is not { } c) return "";
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            var k = 1 - Math.Max(r, Math.Max(g, b));
            if (k >= 0.999) return "0, 0, 0, 100";
            int P(double x) => (int)Math.Round(x * 100);
            return $"{P((1 - r - k) / (1 - k))}, {P((1 - g - k) / (1 - k))}, {P((1 - b - k) / (1 - k))}, {P(k)}";
        }
    }

    public string HexText => "#" + (Hex ?? "").Trim().TrimStart('#').ToUpperInvariant();
}

public static class WcSymTabs
{
    /// <summary>Same rules as the old _FpTextTabs: leading tabs, one per rendered section (minus skipped), trailing, then Quick answers.</summary>
    public static List<WcSymTab> FromSections(ISymbolDetailViewModel m, object? leading, object? skip, object? trailing)
    {
        var tabs = new List<WcSymTab>();
        if (leading is List<(string Href, string Label)> l) tabs.AddRange(l.Select(x => new WcSymTab(x.Href, x.Label)));
        var skipIds = skip as HashSet<string> ?? new HashSet<string>();
        foreach (var s in m.Sections ?? new List<IContentSection>())
        {
            if (skipIds.Contains(s.Id ?? "")) continue;
            var label = (string.IsNullOrWhiteSpace(s.NavLabel) ? (s.Title ?? "") : s.NavLabel!).Trim();
            if (string.IsNullOrWhiteSpace(label)) continue;
            if (label.Length > 30) label = label[..30].TrimEnd() + "…";
            tabs.Add(new WcSymTab($"#section-{s.Id}", label));
        }
        if (trailing is List<(string Href, string Label)> t) tabs.AddRange(t.Select(x => new WcSymTab(x.Href, x.Label)));
        if (m.HasFaq) tabs.Add(new WcSymTab("#faq", "Quick answers"));
        return tabs;
    }
}
