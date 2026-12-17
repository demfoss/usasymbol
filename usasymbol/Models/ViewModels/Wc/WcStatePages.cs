namespace USASymbol.Models.ViewModels.Wc;

// View models for the state-pages area partials (Views/Shared/Wc/State/*).

/// <summary>US map that highlights a few states (locator, borders). Not a data chart.</summary>
public sealed class WcHighlightMap
{
    public string Id { get; set; } = "wc-hmap";
    /// <summary>One sentence describing what is highlighted.</summary>
    public string AriaLabel { get; set; } = "Map of the United States";
    /// <summary>Postal code (upper case) -> fill color. Other states get the neutral fill.</summary>
    public Dictionary<string, string> Fills { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Postal code -> label color (defaults to muted grey).</summary>
    public Dictionary<string, string> LabelFills { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Postal code -> URL. Clicking the state shape opens it (mouse only; links also exist in text).</summary>
    public Dictionary<string, string> Links { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public bool Labels { get; set; } = true;
    public string? Caption { get; set; }
    /// <summary>Extra attributes for the &lt;figure&gt; (e.g. data hooks for page scripts).</summary>
    public string? DataAttributes { get; set; }
}
