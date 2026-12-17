using Microsoft.AspNetCore.Html;

namespace USASymbol.Models.ViewModels.Wc;

// View models for the White Cube state symbol BODY partials (Views/Shared/Wc/Symbol/_WcSym*.cshtml).
// They replace the old fp-* section partials (_FishSections ... _FpTextSection) and Components/* widgets.

/// <summary>One content section: H2, figures, prose, subsections, optional extra blocks, facts.</summary>
public sealed class WcSymSection
{
    public WcSymSection(IContentSection section) { Section = section; }
    public IContentSection Section { get; }
    /// <summary>Images placed in this section (YAML visual_assets with section: id).</summary>
    public IEnumerable<VisualAsset> Assets { get; set; } = Array.Empty<VisualAsset>();
    /// <summary>Rendered right after the prose (colour cards, comparison cards ...).</summary>
    public IHtmlContent? Lead { get; set; }
    /// <summary>Rendered after the subsections (versions, lyrics, maps, tables ...).</summary>
    public IHtmlContent? Extra { get; set; }
    /// <summary>Subsections as cards (e.g. "other nicknames") instead of H3 + text.</summary>
    public bool CardSubs { get; set; }
    /// <summary>true = facts use RenderListItem ("**Label:** text"), false = RenderAutoLinks.</summary>
    public bool FactsAsListItems { get; set; } = true;
    /// <summary>An H2 equal to the page H1 is dropped (the section keeps an aria-label).</summary>
    public string? H1 { get; set; }
    /// <summary>Anchor id; default "section-{id}".</summary>
    public string? Id { get; set; }
    /// <summary>Facts are rendered before Extra instead of after it.</summary>
    public bool FactsBeforeExtra { get; set; }
    /// <summary>H2 text override (default: Section.Title).</summary>
    public string? Title { get; set; }
    /// <summary>Rendered last, after the facts (flag versions ...).</summary>
    public IHtmlContent? Tail { get; set; }
    /// <summary>Trusted HTML from the YAML "content" field, shown when the section has no paragraphs.</summary>
    public string? RawHtml { get; set; }
    /// <summary>false = YAML subsections are not rendered.</summary>
    public bool ShowSubsections { get; set; } = true;
}

/// <summary>"In brief" lead block.</summary>
public sealed record WcSymBrief(string Text, string Label = "In brief", string Id = "overview");

/// <summary>Accent aside ("What the yellowhammer means").</summary>
public sealed record WcSymCallout(string Label, string Text, string? Id = null);

/// <summary>"X at a glance": key/value rows + optional recording.</summary>
public sealed class WcSymGlance
{
    public string Id { get; set; } = "at-a-glance";
    public string Title { get; set; } = "";
    public IReadOnlyList<QuickFactItem> Facts { get; set; } = Array.Empty<QuickFactItem>();
    public WcSymAudio? Audio { get; set; }
    /// <summary>Wider label column (flower/tree style glance tables).</summary>
    public bool Wide { get; set; }
}

/// <summary>Audio player block. LicenseHtml is shown under the player (e.g. CC licence line).</summary>
public sealed record WcSymAudio(string Src, string Title, string Type = "audio/mp3", IHtmlContent? Note = null, string? PlayerId = null, string Preload = "none");

/// <summary>Standard licence lines shown under recordings.</summary>
public static class WcSymAudioNote
{
    public static readonly IHtmlContent CcByNcSa = new HtmlString(
        "Audio licensed under\n                                <a href=\"https://creativecommons.org/licenses/by-nc-sa/4.0/\" target=\"_blank\" rel=\"nofollow noopener noreferrer\">CC BY-NC-SA 4.0</a>");
}

/// <summary>
/// A story block (expert quote, timeline, big stat, callout ...) placed after the section whose id is AfterId
/// or one of FallbackIds, or after the section at FallbackIndex. Unplaced blocks go to the end when AtEnd.
/// </summary>
public sealed class WcSymSlot
{
    public WcSymSlot(IHtmlContent html) { Html = html; }
    /// <summary>A queue slot: after each section the next item is shown; the rest go to the end.</summary>
    public WcSymSlot(IList<IHtmlContent> sequence) { Html = HtmlString.Empty; Sequence = sequence; }
    public IHtmlContent Html { get; }
    public IList<IHtmlContent>? Sequence { get; }
    public string? AfterId { get; set; }
    public string[] FallbackIds { get; set; } = Array.Empty<string>();
    public int FallbackIndex { get; set; } = -1;
    public bool AtEnd { get; set; } = true;

    public bool Matches(string? id, int index) =>
        (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(AfterId) && string.Equals(id, AfterId, StringComparison.OrdinalIgnoreCase))
        || (!string.IsNullOrWhiteSpace(id) && FallbackIds.Any(f => string.Equals(f, id, StringComparison.OrdinalIgnoreCase)))
        || (FallbackIndex >= 0 && index == FallbackIndex);
}

/// <summary>The whole body section list of a symbol page (replaces the old _XxxSections partials).</summary>
public sealed class WcSymSections
{
    public IList<IContentSection> Sections { get; set; } = new List<IContentSection>();
    /// <summary>All visual assets of the page; each section takes those with section: its id.</summary>
    public IEnumerable<VisualAsset> Assets { get; set; } = Array.Empty<VisualAsset>();
    /// <summary>Page H1: a section title equal to it is not repeated as H2.</summary>
    public string? H1 { get; set; }
    public bool FactsAsListItems { get; set; }
    public bool FactsBeforeExtra { get; set; }
    /// <summary>false = subsections in the YAML are not shown (types whose old template never showed them).</summary>
    public bool ShowSubsections { get; set; } = true;
    /// <summary>Per-section extras (maps, cards, raw HTML ...). Called with the section and its index.</summary>
    public Action<WcSymSection, int>? Configure { get; set; }
    public IList<WcSymSlot> Slots { get; set; } = new List<WcSymSlot>();
    /// <summary>Images after everything (assets without a section).</summary>
    public IEnumerable<VisualAsset> EndAssets { get; set; } = Array.Empty<VisualAsset>();
    /// <summary>Shown when there are no sections.</summary>
    public string? Empty { get; set; }
}

/// <summary>One marker on a symbol range / sites map.</summary>
public sealed record WcSymMapSite(string Name, string? Note, double Lat, double Lng, bool Primary);

/// <summary>Leaflet map of where a symbol lives or is found (fish range, fossil sites, mines ...).</summary>
public sealed class WcSymSitesMap
{
    public string Id { get; set; } = "sym-map";
    /// <summary>aria-label of the map ("Fighting tarpon range map").</summary>
    public string Label { get; set; } = "";
    public IReadOnlyList<WcSymMapSite> Sites { get; set; } = Array.Empty<WcSymMapSite>();
    public int Zoom { get; set; } = 7;
    /// <summary>Font Awesome icon inside the marker (fa-fish, fa-bone ...).</summary>
    public string Icon { get; set; } = "fa-location-dot";
    public string Color { get; set; } = "#0891b2";
    public string ColorDark { get; set; } = "#0e7490";

    public static WcSymSitesMap? From<T>(string id, string label, IEnumerable<T>? sites, Func<T, WcSymMapSite> map, string icon, string color, string colorDark, bool zoomByCount)
    {
        var list = sites?.Select(map).ToList();
        if (list == null || list.Count == 0) return null;
        return new WcSymSitesMap
        {
            Id = id, Label = label, Sites = list, Icon = icon, Color = color, ColorDark = colorDark,
            Zoom = zoomByCount && list.Count > 1 ? 6 : 7
        };
    }
}
