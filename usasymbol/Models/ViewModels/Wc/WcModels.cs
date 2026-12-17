namespace USASymbol.Models.ViewModels.Wc;

// View models for the White Cube shared partials (Views/Shared/Wc/*).
// See docs/design/whitecube-2026-12/COMPONENTS.md for usage.

/// <summary>Site-wide editorial constants. There was no shared C# source for the reviewer (it is a literal in
/// _FpTextMeta, _AuthorBox and the Reviewer() local function of _StructuredData); use these from now on.</summary>
public static class WcSite
{
    public const string Reviewer = "Artsiom Dusau";
    public const string ReviewerHref = "/about/artsiom-dusau";
    public const string AppStoreUrl = "https://apps.apple.com/us/app/usa-symbols-50-states-quiz/id6843498154";
}

/// <summary>One breadcrumb. Href null = current page (rendered with aria-current).</summary>
public sealed record WcCrumb(string Title, string? Href = null);

/// <summary>"[Topic] · Updated [date] · Reviewed by [editor] · Cite" line above H1.
/// Empty parts are skipped, so no placeholder text ever reaches the page.</summary>
public sealed class WcMetaLine
{
    public string? Topic { get; set; }
    public string? TopicHref { get; set; }
    public DateTime? Updated { get; set; }
    /// <summary>Defaults to the site reviewer (owner decision 2026-12-16). Set null to hide.</summary>
    public string? ReviewedBy { get; set; } = WcSite.Reviewer;
    public string? ReviewedByHref { get; set; } = WcSite.ReviewerHref;
    /// <summary>Anchor of the cite block. Null hides the "Cite" link.</summary>
    public string? CiteHref { get; set; } = "#cite";
}

public sealed record WcFaqItem(string Question, string Answer);

public sealed class WcFaq
{
    public string Title { get; set; } = "Quick answers";
    public string HeadingId { get; set; } = "faq";
    public IReadOnlyList<WcFaqItem> Items { get; set; } = Array.Empty<WcFaqItem>();
    /// <summary>Render answers through RenderMarkdown() (links, bold). Default true.</summary>
    public bool Markdown { get; set; } = true;
    /// <summary>Render answers through RenderAutoLinks() (also links state and symbol names, as the old symbol pages did).</summary>
    public bool AutoLink { get; set; }
}

public sealed class WcCite
{
    /// <summary>Page title as cited (usually the H1).</summary>
    public string Title { get; set; } = "";
    /// <summary>Absolute canonical URL.</summary>
    public string Url { get; set; } = "";
    public DateTime? Updated { get; set; }
    /// <summary>Person name, or null for "USA Symbol" as the author.</summary>
    public string? Author { get; set; }
    /// <summary>Plain text, e.g. "CDC, National Vital Statistics, 2025". Null hides the line.</summary>
    public string? OriginalData { get; set; }
    public string? OriginalDataUrl { get; set; }
    public string? MethodHref { get; set; } = "/editorial-policy";
    public string Id { get; set; } = "cite";
}

public sealed class WcCtaBand
{
    public string Title { get; set; } = "";
    public string? Text { get; set; }
    public string LinkText { get; set; } = "";
    public string Href { get; set; } = "#";
    public bool External { get; set; }
    public string HeadingId { get; set; } = "cta-band";
}

public sealed record WcLinkTile(string Title, string Href, string? Sub = null, string? Icon = null, bool Accent = false);

public sealed class WcLinkTiles
{
    public IReadOnlyList<WcLinkTile> Items { get; set; } = Array.Empty<WcLinkTile>();
    /// <summary>Accessible name of the list (optional).</summary>
    public string? Label { get; set; }
}

public sealed class WcFeaturedCard
{
    public string Title { get; set; } = "";
    public string Href { get; set; } = "#";
    public string? Sub { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageAlt { get; set; }
    /// <summary>Font Awesome class for the round badge, e.g. "fa-solid fa-dove". Null = no badge.</summary>
    public string? Icon { get; set; }
    /// <summary>"1 / 1" (default) or "3 / 2".</summary>
    public string Aspect { get; set; } = "1 / 1";
    public bool Lazy { get; set; } = true;
}

public sealed record WcChip(string Label, string Value, int? Count = null, bool Pressed = false);

public sealed class WcChips
{
    /// <summary>aria-label of the group.</summary>
    public string Label { get; set; } = "Filter";
    public IReadOnlyList<WcChip> Chips { get; set; } = Array.Empty<WcChip>();
    /// <summary>CSS selector of the list whose children carry data-wc-tags. Null = chips only toggle (listen for the "wc:chip" event).</summary>
    public string? Target { get; set; }
    /// <summary>CSS selector of an element whose text becomes the visible-item count.</summary>
    public string? CountTarget { get; set; }
}

public enum WcColType { Text, Number }

public sealed class WcTableColumn
{
    public string Label { get; set; } = "";
    public WcColType Type { get; set; } = WcColType.Text;
    public bool Sortable { get; set; } = true;
    /// <summary>Draws a bar from WcTableCell.BarPercent next to the value.</summary>
    public bool Bar { get; set; }
    /// <summary>CSS width, e.g. "72px" or "46%".</summary>
    public string? Width { get; set; }
    public bool AlignRight { get; set; }
    /// <summary>Initial sort shown by aria-sort: "ascending" / "descending" / null.</summary>
    public string? Sorted { get; set; }
    /// <summary>Hidden below 760px.</summary>
    public bool HideOnMobile { get; set; }
}

public sealed class WcTableCell
{
    public string Text { get; set; } = "";
    public string? Href { get; set; }
    /// <summary>Raw value used for sorting (number or text). Defaults to Text.</summary>
    public string? SortValue { get; set; }
    /// <summary>0-100, used when the column has Bar = true.</summary>
    public double? BarPercent { get; set; }

    public WcTableCell() { }
    public WcTableCell(string text, string? href = null, string? sortValue = null, double? barPercent = null)
    {
        Text = text; Href = href; SortValue = sortValue; BarPercent = barPercent;
    }
}

public sealed class WcTableRow
{
    public IReadOnlyList<WcTableCell> Cells { get; set; } = Array.Empty<WcTableCell>();
    /// <summary>Grey background (top 3 in rankings).</summary>
    public bool Top { get; set; }
    /// <summary>Outlined row (the state the reader picked).</summary>
    public bool Picked { get; set; }
    public string? Id { get; set; }
}

public sealed class WcTable
{
    public string Id { get; set; } = "wc-table";
    public string Caption { get; set; } = "";
    /// <summary>Accessible name of the scroll region.</summary>
    public string? Label { get; set; }
    public IReadOnlyList<WcTableColumn> Columns { get; set; } = Array.Empty<WcTableColumn>();
    public IReadOnlyList<WcTableRow> Rows { get; set; } = Array.Empty<WcTableRow>();
    /// <summary>Index of the column rendered as &lt;th scope="row"&gt; (the state name).</summary>
    public int RowHeaderIndex { get; set; } = 1;
    /// <summary>Note under the table (ties, source).</summary>
    public string? Note { get; set; }
    /// <summary>Show the "Filter states" search box above the table.</summary>
    public bool Filter { get; set; }
    public string FilterLabel { get; set; } = "Filter states";
    public string FilterPlaceholder { get; set; } = "Type a state name";
    /// <summary>48px rows (short tables). Default 44px.</summary>
    public bool Roomy { get; set; }
    public string? MinWidth { get; set; } = "520px";
}

public sealed record WcMapBin(string Label, string Range);

/// <summary>Bin = 0..4 (index into Bins and the map scale), -1 = no data.</summary>
public sealed record WcMapValue(int Bin, string Display);

public sealed class WcGeoMap
{
    public string Id { get; set; } = "wc-map";
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string HeadingTag { get; set; } = "h2";
    /// <summary>Up to 5 bins, light to dark.</summary>
    public IReadOnlyList<WcMapBin> Bins { get; set; } = Array.Empty<WcMapBin>();
    /// <summary>Postal code (upper case, incl. "DC") -> value.</summary>
    public IReadOnlyDictionary<string, WcMapValue> Values { get; set; } = new Dictionary<string, WcMapValue>();
    /// <summary>Text alternative of the map (one sentence: where it is high and low).</summary>
    public string AriaLabel { get; set; } = "Map of the United States";
    public string? Caption { get; set; }
    /// <summary>Anchor of the table with the same data ("View as table").</summary>
    public string? TableHref { get; set; }
    public string? PngHref { get; set; }
    public string? SvgHref { get; set; }
    public string? EmbedHref { get; set; }
    /// <summary>Unit shown in the legend count, e.g. "states".</summary>
    public string CountUnit { get; set; } = "states";
    /// <summary>Colour theme: "blue" (default), "green" (nature, farming, environment), "warm" (crime, risk, disasters).</summary>
    public string? Palette { get; set; }
    /// <summary>Optional per-state popover data (postal code -> entry). When set, states and small-state key tiles
    /// become buttons: hover/focus previews, click/tap/Enter opens a .wc-mappop card, Esc/outside closes (wc.js).</summary>
    public IReadOnlyDictionary<string, WcMapEntry>? Entries { get; set; }
    /// <summary>Font Awesome class shown in the popover image box when an entry has no image.</summary>
    public string? PopIcon { get; set; }
    /// <summary>true = images are flags/seals (contain on white), false = photos (cover).</summary>
    public bool PopWideImage { get; set; }
    /// <summary>One line above the map, e.g. "Hover over or tap a state to see its bird."</summary>
    public string? Hint { get; set; }
    /// <summary>Small-state key shows the value text in a row (code + name) instead of a 56px tile.</summary>
    public bool KeyRows { get; set; }
}

/// <summary>Popover content for one state on a data map. Sub = short detail ("Adopted 1927").</summary>
public sealed record WcMapEntry(string State, string Title, string? Sub = null, string? Image = null,
    string? Href = null, string? LinkLabel = null, string? StateHref = null, bool Muted = false);

public enum WcTileSize { Entry, Map, Mini }

/// <summary>Variant: "on" (cobalt), "off" (grey), "line" (white with border), "bin0".."bin4" (map scale).</summary>
public sealed record WcTile(string? Href = null, string? Name = null, string Variant = "line", string? Value = null);

public sealed class WcTileMap
{
    public WcTileSize Size { get; set; } = WcTileSize.Map;
    public string Label { get; set; } = "States";
    /// <summary>Postal code -> tile. Codes without an entry render as "off" tiles without a link.</summary>
    public IReadOnlyDictionary<string, WcTile> Tiles { get; set; } = new Dictionary<string, WcTile>();
    public bool IncludeDc { get; set; }
}
