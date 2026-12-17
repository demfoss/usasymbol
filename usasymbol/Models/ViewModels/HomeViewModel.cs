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

    /// <summary>"Symbol of the day" in the home hero: picked by date from real symbol rows.</summary>
    public class HomeSymbolOfDay
    {
        public string Name { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        /// <summary>Lower-case type label, e.g. "bird", "flower".</summary>
        public string TypeLabel { get; set; } = string.Empty;
        public int? AdoptedYear { get; set; }
        public string Url { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        /// <summary>Other states that chose the same symbol.</summary>
        public int MoreStates { get; set; }
    }

    /// <summary>One symbol type link (featured card or list row) with a real state count.</summary>
    public class HomeSymbolType
    {
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string CountText { get; set; } = string.Empty;
    }

    public class HomeRankingLink
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class HomeFactRow
    {
        public string State { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public double Percent { get; set; }
    }

    /// <summary>"Fact of the week": top of a published ranking, read from its YAML table.</summary>
    public class HomeFact
    {
        public string Value { get; set; } = string.Empty;
        public string Sentence { get; set; } = string.Empty;
        public List<HomeFactRow> Top { get; set; } = new();
        public string? Year { get; set; }
        public string LowestState { get; set; } = string.Empty;
        public string LowestValue { get; set; } = string.Empty;
        /// <summary>States with a value of 0 (count rankings); when &gt; 0 the footer says "N states have none".</summary>
        public int ZeroStates { get; set; }
        public string Url { get; set; } = string.Empty;
    }

    public class HomeCollectionCard
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ImageAlt { get; set; } = string.Empty;
    }

    public class HomeViewModel
    {
        public List<HomeStateMapItem> StateMapItems { get; set; } = new();
        public HomeStateMapItem? DistrictOfColumbia { get; set; }
        public HomeSymbolOfDay? SymbolOfDay { get; set; }
        public List<HomeSymbolType> FeaturedSymbols { get; set; } = new();
        public List<HomeSymbolType> SymbolTypes { get; set; } = new();
        public int SymbolTypeCount { get; set; }
        public int RankingCount { get; set; }
        public List<HomeRankingLink> Rankings { get; set; } = new();
        public List<HomeRankingLink> RankingTopics { get; set; } = new();
        public HomeFact? Fact { get; set; }
        public List<HomeCollectionCard> Collections { get; set; } = new();
    }
}
