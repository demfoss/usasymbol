using USASymbol.Models.Content;

namespace USASymbol.Models.ViewModels;

public class StateLivingViewModel
{
    public State State { get; init; } = new();
    public string FlagImageUrl { get; init; } = string.Empty;
    /// <summary>Bold first half of the lead line ("One of the cheapest states to live in").</summary>
    public string LeadHeadline { get; init; } = string.Empty;
    /// <summary>Rest of the lead line: cost index, rank and the main catch.</summary>
    public string LeadDetail { get; init; } = string.Empty;
    public IReadOnlyList<StateLivingStatTileViewModel> HeadlineStats { get; init; } = Array.Empty<StateLivingStatTileViewModel>();
    /// <summary>Cost-of-living index (U.S. = 100) for the salary calculator; null hides it.</summary>
    public double? CostOfLivingIndex { get; init; }
    public IReadOnlyList<StateLivingNeighborRowViewModel> NeighborRows { get; init; } = Array.Empty<StateLivingNeighborRowViewModel>();
    public IReadOnlyList<StateLivingMetricViewModel> KeyMetrics { get; init; } = Array.Empty<StateLivingMetricViewModel>();
    public IReadOnlyList<StateLivingMetricGroupViewModel> MetricGroups { get; init; } = Array.Empty<StateLivingMetricGroupViewModel>();
    public IReadOnlyList<string> Pros { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Cons { get; init; } = Array.Empty<string>();
    public IReadOnlyList<StateLivingFaqViewModel> Faqs { get; init; } = Array.Empty<StateLivingFaqViewModel>();
    public IReadOnlyList<StateLivingSourceViewModel> Sources { get; init; } = Array.Empty<StateLivingSourceViewModel>();
    public IReadOnlyList<StateLivingPhotoViewModel> Photos { get; init; } = Array.Empty<StateLivingPhotoViewModel>();
    public IReadOnlyList<ParkContent> Parks { get; init; } = Array.Empty<ParkContent>();
    public IReadOnlyList<State> RelatedStates { get; init; } = Array.Empty<State>();
    public string DataReviewedOn { get; init; } = string.Empty;
    public int StateCount { get; init; }
    public StateCountyHighlightsViewModel? CountyHighlights { get; init; }
}

public class StateLivingHubViewModel
{
    public IReadOnlyList<StateLivingCardViewModel> States { get; init; } = Array.Empty<StateLivingCardViewModel>();
    public string DataReviewedOn { get; init; } = string.Empty;
    public int StateCount => States.Count;
}

public class StateLivingCardViewModel
{
    public State State { get; init; } = new();
    public string FlagImageUrl { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public StateLivingMetricViewModel? CostOfLiving { get; init; }
    public StateLivingMetricViewModel? Safety { get; init; }
    public StateLivingMetricViewModel? Climate { get; init; }
    public StateLivingMetricViewModel? QualityOfLife { get; init; }
    public string ClimateLabel { get; init; } = string.Empty;
    public bool IsAffordable { get; init; }
    public bool IsSafer { get; init; }
    public bool IsWarm { get; init; }
    public bool IsHighQualityOfLife { get; init; }
}

public class StateLivingMetricGroupViewModel
{
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public IReadOnlyList<StateLivingMetricViewModel> Metrics { get; init; } = Array.Empty<StateLivingMetricViewModel>();
}

public class StateLivingMetricViewModel
{
    public string Slug { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string DisplayValue { get; init; } = string.Empty;
    public double RawValue { get; init; }
    public double MinValue { get; init; }
    public double MaxValue { get; init; }
    public double RangePosition { get; init; }
    public int Rank { get; init; }
    /// <summary>Position counted from the lowest raw value (1 = lowest), ties share a place.</summary>
    public int LowestRank { get; init; }
    /// <summary>Position counted from the highest raw value (1 = highest).</summary>
    public int HighestRank { get; init; }
    public int AvailableStateCount { get; init; }
    public bool HigherIsBetter { get; init; }
    public string SourceName { get; init; } = string.Empty;
    public string SourceUrl { get; init; } = string.Empty;
    public string DataYear { get; init; } = string.Empty;
    public string ReviewedOn { get; init; } = string.Empty;
}

public class StateLivingStatTileViewModel
{
    public string Label { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string Note { get; init; } = string.Empty;
    /// <summary>"good", "bad" or empty: colours the note.</summary>
    public string Tone { get; init; } = string.Empty;
}

public class StateLivingNeighborRowViewModel
{
    public State State { get; init; } = new();
    public bool IsCurrent { get; init; }
    public string? CostOfLiving { get; init; }
    public string? ViolentCrime { get; init; }
    public string? AverageTemperature { get; init; }
    public string? Livability { get; init; }
}

public class StateLivingFaqViewModel
{
    public string Question { get; init; } = string.Empty;
    public string Answer { get; init; } = string.Empty;
}

public class StateLivingSourceViewModel
{
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string DataPeriod { get; init; } = string.Empty;
    public string ReviewedOn { get; init; } = string.Empty;
}

public class StateLivingPhotoViewModel
{
    public string ImageUrl { get; init; } = string.Empty;
    public string Alt { get; init; } = string.Empty;
    public string Credit { get; init; } = string.Empty;
    public string CreditUrl { get; init; } = string.Empty;
    public string LocationName { get; init; } = string.Empty;
    public string LocationUrl { get; init; } = string.Empty;
    public string SourceName { get; init; } = string.Empty;
}
