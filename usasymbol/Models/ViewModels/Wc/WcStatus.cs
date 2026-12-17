namespace USASymbol.Models.ViewModels.Wc;

// Shared status cell contract (rankings, collections, others). Markup: Views/Shared/Wc/_WcStatusCell.cshtml,
// styles: wwwroot/css/wc-status.css. Colour, hatch and icon all carry the meaning, so it works without colour.

/// <summary>
/// One status of a law/category ranking.
/// Variant: "1".."5" (map scale #DCE3FA #A9B8F0 #6F86DE #1F3BB3 #14267A), "hatch" (#A9B8F0 + black diagonal),
/// "hatch-2" (#DCE3FA + cobalt cross-hatch), "dots" (#DCE3FA + ink dots), "none" (white, #7E838D border).
/// Icon: Font Awesome solid class without the "fa-solid" prefix, e.g. "fa-gavel".
/// Value: slug used by chips / filters (data-wc-tags).
/// </summary>
public sealed record WcStatus(string Label, string Variant, string Icon, string Value, int Count = 0);

/// <summary>Model of _WcStatusCell. ShowLabel=false renders swatch + icon only (legend keys, small-state tiles).</summary>
public sealed record WcStatusCell(WcStatus Status, bool ShowLabel = true, bool ShowIcon = true, string? Text = null);
