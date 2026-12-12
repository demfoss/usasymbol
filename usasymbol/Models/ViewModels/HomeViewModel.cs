namespace USASymbol.Models.ViewModels
{
    public class HomeStateMapItem
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Abbreviation { get; set; } = string.Empty;
        public string Capital { get; set; } = string.Empty;
        public int? Population { get; set; }
    }

    /// <summary>One switchable layer of the home tile map: each state's place in a published ranking.</summary>
    public class HomeMapMetric
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        /// <summary>Legend text for rank #1 (darkest tiles) and for the last rank (lightest).</summary>
        public string TopLabel { get; set; } = string.Empty;
        public string BottomLabel { get; set; } = string.Empty;
        public int Total { get; set; }
        /// <summary>Postal code → rank as shown on the ranking page, plus a display value (may be empty).</summary>
        public Dictionary<string, HomeMapRank> Ranks { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public class HomeMapRank
    {
        public int Rank { get; set; }
        public string Value { get; set; } = string.Empty;
    }

    public class HomeViewModel
    {
        public List<HomeStateMapItem> StateMapItems { get; set; } = new();
        public List<HomeMapMetric> MapMetrics { get; set; } = new();
    }
}
