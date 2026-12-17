using USASymbol.Models.Content;
using USASymbol.Models.ViewModels.Wc;
using Usasymbol.Helpers;

namespace USASymbol.Models.ViewModels.WcRanking;

/// <summary>Shape of a ranking page. Numeric = sortable values with bars; Status = law / yes-no / category
/// statuses (swatch + icon + label); Text = lists without a ranked number (capitals, names, mysteries).</summary>
public enum WcRankKind { Numeric, Status, Text }

/// <summary>Hero number tile. Accent = cobalt value (the #1 of the ranking).</summary>
public sealed record WcRankStat(string Label, string Value, string? Sub, bool Accent = false);

/// <summary>A takeaway bullet; States (optional) render as a "View states" disclosure.</summary>
public sealed record WcRankBullet(string Text, IReadOnlyList<(string Name, string Slug)>? States = null);

/// <summary>One legend group of the geo map. Variant: "0".."4" (map scale bins) or a status variant
/// ("1".."5", "hatch", "hatch-2", "dots", "none"), or "nodata".</summary>
public sealed record WcRankMapGroup(string Label, string? Range, int Count, string Variant, string? Icon, string? Value);

public sealed record WcRankMapValue(int Group, string Display);

public sealed class WcRankMap
{
    public string Id { get; set; } = "rk-map";
    public string Title { get; set; } = "";
    public string? Subtitle { get; set; }
    public string AriaLabel { get; set; } = "Map of the United States";
    public string? Caption { get; set; }
    /// <summary>true = status swatches (fills + SVG hatch patterns) instead of the numeric scale.</summary>
    public bool StatusMode { get; set; }
    /// <summary>Too many categories to colour: every state with data gets one fill, no legend.</summary>
    public bool Flat { get; set; }
    public List<WcRankMapGroup> Groups { get; set; } = new();
    public Dictionary<string, WcRankMapValue> Values { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public string? PngHref { get; set; }
    public string? PngFileName { get; set; }
    public bool Embed { get; set; }
    /// <summary>Static image when the page has no table data for a choropleth.</summary>
    public string? ImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    public string TableHref { get; set; } = "#ranking-table";
    public string? SourceLine { get; set; }
}

public sealed class WcRankingPage
{
    public PageDetailViewModel Model { get; init; } = null!;
    public PageContent Content => Model.Content;
    public WcRankKind Kind { get; set; }
    public string H1 { get; set; } = "";
    public string? Lead { get; set; }
    public string CategoryTitle { get; set; } = "";
    /// <summary>Map palette key (Helpers/WcMapPalette): body class wc-pal--{Palette}.</summary>
    public string Palette { get; set; } = "cobalt";
    public string CategoryHref { get; set; } = "";
    public List<WcCrumb> Crumbs { get; set; } = new();
    public WcMetaLine Meta { get; set; } = new();
    public string? Disclaimer { get; set; }

    public RankingPresentation? Ranking { get; set; }
    public RankingTakeaways? Takeaways { get; set; }
    /// <summary>Metric is a position (order of statehood, succession): no bars, First / Last tiles.</summary>
    public bool OrderedList { get; set; }
    public List<WcRankStat> Stats { get; set; } = new();
    public List<WcRankBullet> Bullets { get; set; } = new();

    /// <summary>Status list (null when the page has no status column).</summary>
    public IReadOnlyList<WcStatus>? Statuses { get; set; }
    public string? StatusKey { get; set; }
    public int StatusTotal { get; set; }
    public WcStatus? StatusFor(string? label) => string.IsNullOrWhiteSpace(label) || Statuses == null
        ? null
        : Statuses.FirstOrDefault(s => string.Equals(s.Label, label.Trim(), StringComparison.OrdinalIgnoreCase));

    public WcRankMap? Map { get; set; }

    public string CanonicalUrl { get; set; } = "";
    public string HistoryQuery { get; set; } = "";
    public string CsvHref { get; set; } = "";
    public string TableAnchor { get; set; } = "ranking-table";

    public string RelatedHeading { get; set; } = "Related rankings";
    public List<WcLinkTile> Related { get; set; } = new();
    public List<RankingChip> Topics { get; set; } = new();
    public InlineMoreViewModel? InlineMore { get; set; }

    public WcFaq? Faq { get; set; }
    public WcCite Cite { get; set; } = new();
}
