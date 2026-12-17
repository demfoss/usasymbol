using USASymbol.Models;
using USASymbol.Models.Content;
using USASymbol.Models.ViewModels;
using USASymbol.Services.Interface;
using usasymbol.Services.Interface;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace USASymbol.Services;

public sealed class StateLivingService : IStateLivingService
{
    private const string DataReviewedOn = "July 23, 2026";

    private static readonly string[] KeyMetricSlugs =
    {
        "cost-of-living", "home-value", "median-rent",
        "median-income", "violent-crime", "average-temperature"
    };

    private static readonly (string Name, string Icon, string[] Slugs)[] Groups =
    {
        ("Income & jobs", "fa-solid fa-briefcase", new[]
        {
            "median-income", "single-person-living-wage", "unemployment-rate",
            "job-growth", "poverty-rate", "purchasing-power"
        }),
        ("Cost, housing & taxes", "fa-solid fa-house", new[]
        {
            "cost-of-living", "home-value", "median-rent", "homeownership-rate",
            "tax-burden", "income-tax", "property-tax", "gas-price"
        }),
        ("Daily life & climate", "fa-solid fa-sun", new[]
        {
            "livability-score", "commute-time", "average-temperature",
            "sunny-days", "annual-precipitation", "water-quality", "road-quality"
        }),
        ("Safety & health", "fa-solid fa-shield-heart", new[]
        {
            "violent-crime", "property-crime", "life-expectancy",
            "best-healthcare", "uninsured-rate", "overdose-death-rate"
        }),
        ("Education", "fa-solid fa-graduation-cap", new[]
        {
            "public-school-rank", "hs-graduation-rate", "college-educated",
            "student-teacher-ratio", "school-spending", "teacher-salary"
        })
    };

    private readonly IStateService _stateService;
    private readonly IComparisonStatsService _statsService;
    private readonly IParkService _parkService;
    private readonly ICountyService _countyService;
    private readonly IBorderService _borderService;
    private readonly IWebHostEnvironment _environment;
    private readonly IMemoryCache _cache;

    public StateLivingService(
        IStateService stateService,
        IComparisonStatsService statsService,
        IParkService parkService,
        ICountyService countyService,
        IBorderService borderService,
        IWebHostEnvironment environment,
        IMemoryCache cache)
    {
        _stateService = stateService;
        _statsService = statsService;
        _parkService = parkService;
        _countyService = countyService;
        _borderService = borderService;
        _environment = environment;
        _cache = cache;
    }

    public async Task<StateLivingViewModel?> GetAsync(string stateSlug)
    {
        // Template text (FAQ answers, pros/cons, stat tiles) is always en-US, whatever the server culture.
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
        var state = await _stateService.GetStateBySlugAsync(stateSlug);
        if (state is null)
            return null;

        var states = await _stateService.GetAllStatesAsync();
        var statsBySlug = await _statsService.GetAllStatsAsync();
        statsBySlug.TryGetValue(state.Slug, out var stateStats);

        var metricCache = new Dictionary<string, StateLivingMetricViewModel>(StringComparer.OrdinalIgnoreCase);
        foreach (var slug in Groups.SelectMany(group => group.Slugs).Concat(KeyMetricSlugs).Distinct())
        {
            var metric = BuildMetric(slug, state, stateStats, states, statsBySlug);
            if (metric is not null)
                metricCache[slug] = metric;
        }

        var keyMetrics = KeyMetricSlugs
            .Where(metricCache.ContainsKey)
            .Select(slug => metricCache[slug])
            .ToList();

        var groups = Groups
            .Select(group => new StateLivingMetricGroupViewModel
            {
                Name = group.Name,
                Icon = group.Icon,
                Metrics = group.Slugs.Where(metricCache.ContainsKey).Select(slug => metricCache[slug]).ToList()
            })
            .Where(group => group.Metrics.Count > 0)
            .ToList();

        var parks = (await _parkService.GetAllNationalParksAsync())
            .Where(park => IsParkInState(park, state.Abbreviation))
            .OrderByDescending(park => park.Rankings.OverallScore)
            .ThenBy(park => park.Name)
            .ToList();
        var photos = BuildPhotos(parks).ToList();
        if (photos.Count < 4)
        {
            var importedPhotos = await GetImportedPhotosAsync(state.Slug);
            var seenPhotos = new HashSet<string>(photos.Select(photo => photo.ImageUrl), StringComparer.OrdinalIgnoreCase);
            photos.AddRange(importedPhotos.Where(photo => seenPhotos.Add(photo.ImageUrl)).Take(4 - photos.Count));
        }

        var scored = metricCache.Values
            .Where(metric => metric.AvailableStateCount > 1)
            .Select(metric => new ScoredMetric(
                metric,
                metric.AvailableStateCount <= 1
                    ? 50d
                    : 100d * (metric.AvailableStateCount - metric.Rank) / (metric.AvailableStateCount - 1)))
            .ToList();
        var strengths = scored.OrderByDescending(item => item.Score).Take(3).ToList();
        var tradeoffs = scored.OrderBy(item => item.Score).Take(3).ToList();
        var overview = BuildOverview(state, metricCache, strengths, tradeoffs);
        var movingOverview = BuildMovingOverview(state, metricCache, strengths, tradeoffs);
        var costSummary = BuildCostOfLivingSummary(state, metricCache);
        var (leadHeadline, leadDetail) = BuildLead(state, metricCache);
        var faqs = BuildFaqs(state, $"{leadHeadline}{leadDetail}", overview, movingOverview, costSummary, metricCache);
        var neighbors = await GetNeighborsAsync(state, states);
        var comparisonRows = new[] { state }
            .Concat(neighbors)
            .Select(item =>
            {
                statsBySlug.TryGetValue(item.Slug, out var itemStats);
                return new StateLivingNeighborRowViewModel
                {
                    State = item,
                    IsCurrent = item.Id == state.Id,
                    CostOfLiving = BuildMetric("cost-of-living", item, itemStats, states, statsBySlug)?.DisplayValue,
                    ViolentCrime = StripPer100k(BuildMetric("violent-crime", item, itemStats, states, statsBySlug)?.DisplayValue),
                    AverageTemperature = BuildMetric("average-temperature", item, itemStats, states, statsBySlug)?.DisplayValue,
                    Livability = BuildMetric("livability-score", item, itemStats, states, statsBySlug)?.DisplayValue
                };
            })
            .ToList();
        var sources = metricCache.Values
            .Where(metric => !string.IsNullOrWhiteSpace(metric.SourceName))
            .GroupBy(metric => $"{metric.SourceName}|{metric.SourceUrl}|{metric.DataYear}", StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var metric = group.First();
                return new StateLivingSourceViewModel
                {
                    Name = metric.SourceName,
                    Url = metric.SourceUrl,
                    DataPeriod = metric.DataYear,
                    ReviewedOn = metric.ReviewedOn
                };
            })
            .OrderBy(source => source.Name)
            .ToList();
        var countyHighlights = string.Equals(state.Abbreviation, "DC", StringComparison.OrdinalIgnoreCase)
            ? null
            : await _countyService.GetHighlightsAsync(state.Slug);

        return new StateLivingViewModel
        {
            State = state,
            FlagImageUrl = ResolveFlagUrl(state),
            LeadHeadline = leadHeadline,
            LeadDetail = leadDetail,
            HeadlineStats = BuildHeadlineStats(keyMetrics),
            CostOfLivingIndex = metricCache.TryGetValue("cost-of-living", out var costIndex) ? costIndex.RawValue : null,
            KeyMetrics = keyMetrics,
            MetricGroups = groups,
            Pros = BuildProsCons(scored, metricCache, positive: true),
            Cons = BuildProsCons(scored, metricCache, positive: false),
            Faqs = faqs,
            Sources = sources,
            Parks = parks,
            Photos = photos,
            RelatedStates = neighbors,
            NeighborRows = comparisonRows,
            DataReviewedOn = DataReviewedOn,
            StateCount = states.Count,
            CountyHighlights = countyHighlights
        };
    }

    public async Task<StateLivingHubViewModel> GetHubAsync()
    {
        // Template text (FAQ answers, pros/cons, stat tiles) is always en-US, whatever the server culture.
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
        var states = (await _stateService.GetAllStatesAsync())
            .Where(state => !string.Equals(state.Abbreviation, "DC", StringComparison.OrdinalIgnoreCase))
            .OrderBy(state => state.Name)
            .ToList();
        var statsBySlug = await _statsService.GetAllStatsAsync();
        var cards = new List<StateLivingCardViewModel>(states.Count);

        foreach (var state in states)
        {
            statsBySlug.TryGetValue(state.Slug, out var stateStats);
            var cost = BuildMetric("cost-of-living", state, stateStats, states, statsBySlug);
            var safety = BuildMetric("violent-crime", state, stateStats, states, statsBySlug);
            var climate = BuildMetric("average-temperature", state, stateStats, states, statsBySlug);
            var quality = BuildMetric("livability-score", state, stateStats, states, statsBySlug);

            cards.Add(new StateLivingCardViewModel
            {
                State = state,
                FlagImageUrl = ResolveFlagUrl(state),
                Summary = BuildHubSummary(state, cost, safety, climate, quality),
                CostOfLiving = cost,
                Safety = safety,
                Climate = climate,
                QualityOfLife = quality,
                ClimateLabel = BuildClimateLabel(climate?.RawValue),
                IsAffordable = cost is not null && cost.RawValue <= 100,
                IsSafer = safety is not null && safety.Rank <= Math.Ceiling(safety.AvailableStateCount / 3d),
                IsWarm = climate is not null && climate.RawValue >= 60,
                IsHighQualityOfLife = quality is not null && quality.Rank <= Math.Ceiling(quality.AvailableStateCount / 3d)
            });
        }

        return new StateLivingHubViewModel
        {
            States = cards,
            DataReviewedOn = DataReviewedOn
        };
    }

    private static StateLivingMetricViewModel? BuildMetric(
        string slug,
        State state,
        StateStats? stateStats,
        IReadOnlyList<State> states,
        IReadOnlyDictionary<string, StateStats> statsBySlug)
    {
        var definition = ComparisonMetricsConfig.All.FirstOrDefault(
            metric => string.Equals(metric.Slug, slug, StringComparison.OrdinalIgnoreCase));
        if (definition?.GetNumericValue is null)
            return null;

        var values = states
            .Select(item =>
            {
                statsBySlug.TryGetValue(item.Slug, out var stats);
                return (State: item, Value: definition.GetNumericValue(item, stats));
            })
            .Where(item => item.Value.HasValue)
            .Select(item => (item.State, Value: item.Value!.Value))
            .ToList();

        var current = definition.GetNumericValue(state, stateStats);
        if (!current.HasValue || values.Count == 0)
            return null;

        var min = values.Min(item => item.Value);
        var max = values.Max(item => item.Value);
        var better = values.Count(item => definition.HigherIsBetter
            ? item.Value > current.Value
            : item.Value < current.Value);
        var lower = values.Count(item => item.Value < current.Value);
        var higher = values.Count(item => item.Value > current.Value);
        var position = max <= min ? 50 : ((current.Value - min) / (max - min)) * 100;

        return new StateLivingMetricViewModel
        {
            Slug = definition.Slug,
            Name = definition.Name,
            Description = definition.Description,
            DisplayValue = definition.GetDisplayValue(state, stateStats) ?? current.Value.ToString("N1"),
            RawValue = current.Value,
            MinValue = min,
            MaxValue = max,
            RangePosition = Math.Clamp(position, 0, 100),
            Rank = better + 1,
            LowestRank = lower + 1,
            HighestRank = higher + 1,
            AvailableStateCount = values.Count,
            HigherIsBetter = definition.HigherIsBetter,
            SourceName = definition.SourceName,
            SourceUrl = definition.SourceUrl,
            DataYear = definition.DataYear,
            ReviewedOn = definition.UpdatedAt
        };
    }

    private static bool IsParkInState(ParkContent park, string abbreviation)
    {
        if (string.Equals(park.Location.StateCode, abbreviation, StringComparison.OrdinalIgnoreCase))
            return true;
        return park.Location.StateCodes.Any(code =>
            string.Equals(code, abbreviation, StringComparison.OrdinalIgnoreCase));
    }

    private static IReadOnlyList<StateLivingPhotoViewModel> BuildPhotos(IReadOnlyList<ParkContent> parks)
    {
        var photos = new List<StateLivingPhotoViewModel>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // One photo per park first (hero), then extra photos, so several parks all get shown.
        foreach (var park in parks)
            Add(park.Media.HeroImage, park.Media.HeroAlt, park.Media.HeroCredit, park);
        foreach (var park in parks)
        {
            foreach (var highlight in park.Media.Highlights)
                Add(highlight.Image, highlight.Alt, highlight.Credit, park);
            foreach (var attraction in park.BestThingsToSeeItems)
                Add(attraction.Image, attraction.Alt, attraction.Credit, park);
            if (photos.Count >= 4)
                break;
        }

        return photos.Take(4).ToList();

        void Add(string? image, string? alt, string? credit, ParkContent park)
        {
            if (photos.Count >= 4 || string.IsNullOrWhiteSpace(image) || !seen.Add(image))
                return;
            photos.Add(new StateLivingPhotoViewModel
            {
                ImageUrl = image,
                Alt = string.IsNullOrWhiteSpace(alt) ? $"{park.Name} landscape" : alt,
                Credit = credit ?? string.Empty,
                LocationName = park.Name,
                LocationUrl = $"/national-parks/{park.Slug}",
                SourceName = "National park library"
            });
        }
    }

    private async Task<IReadOnlyList<StateLivingPhotoViewModel>> GetImportedPhotosAsync(string stateSlug)
    {
        const string cacheKey = "state-living:photo-manifest";
        if (!_cache.TryGetValue(cacheKey, out StateLivingPhotoManifest? manifest))
        {
            var path = Path.Combine(_environment.ContentRootPath, "Content", "state-living", "photos.json");
            if (!File.Exists(path))
                return Array.Empty<StateLivingPhotoViewModel>();

            try
            {
                var json = await File.ReadAllTextAsync(path);
                manifest = JsonSerializer.Deserialize<StateLivingPhotoManifest>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                _cache.Set(cacheKey, manifest, TimeSpan.FromHours(6));
            }
            catch (JsonException)
            {
                return Array.Empty<StateLivingPhotoViewModel>();
            }
        }

        if (manifest?.States is null ||
            !manifest.States.TryGetValue(stateSlug, out var photos))
            return Array.Empty<StateLivingPhotoViewModel>();

        return photos;
    }

    private static string ResolveFlagUrl(State state)
    {
        if (!string.IsNullOrWhiteSpace(state.FlagImageUrl))
            return state.FlagImageUrl;
        return $"/images/flags/{state.Slug}/flag.webp";
    }

    // Neighbours that share a land border (borders content); island/exclave states fall back to
    // their census region so the comparison table and sidebar are never empty.
    private async Task<IReadOnlyList<State>> GetNeighborsAsync(State state, IReadOnlyList<State> states)
    {
        var candidates = states
            .Where(item => item.Id != state.Id && !string.Equals(item.Abbreviation, "DC", StringComparison.OrdinalIgnoreCase))
            .ToList();
        var border = await _borderService.GetBorderContentAsync(state.Slug);
        var bordering = (border?.BorderSummary?.BorderingStatesList ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(name => candidates.FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)))
            .OfType<State>()
            .DistinctBy(item => item.Id)
            .OrderBy(item => item.Name)
            .ToList();
        if (bordering.Count > 0)
            return bordering;

        return candidates
            .Where(item => string.Equals(item.Region, state.Region, StringComparison.OrdinalIgnoreCase))
            .Take(4)
            .ToList();
    }

    // The answer to "is it cheap / what's the catch" in one line, from the same numbers as the tiles.
    private static (string Headline, string Detail) BuildLead(
        State state,
        IReadOnlyDictionary<string, StateLivingMetricViewModel> metrics)
    {
        if (!metrics.TryGetValue("cost-of-living", out var cost))
            return ($"Living in {state.Name} by the numbers", " — costs, income, safety and climate compared with every other state.");

        var cheap = cost.RawValue < 100;
        var headline = cost switch
        {
            { RawValue: < 100 } when cost.LowestRank <= 10 => "One of the cheapest states to live in",
            { RawValue: > 100 } when cost.HighestRank <= 10 => "One of the most expensive states to live in",
            { RawValue: < 97 } => "Cheaper to live in than the U.S. average",
            { RawValue: > 103 } => "Pricier to live in than the U.S. average",
            _ => "Close to the U.S. average cost of living"
        };
        var position = cheap ? $"#{cost.LowestRank} lowest" : $"#{cost.HighestRank} highest";

        var goods = new List<string>();
        var bads = new List<string>();
        if (metrics.TryGetValue("median-income", out var income))
            Classify(income, "incomes are higher", "incomes are lower");
        if (metrics.TryGetValue("violent-crime", out var crime))
            Classify(crime, "violent crime is lower", "violent crime is higher");

        var contrast = cheap ? bads : goods;
        var agree = cheap ? goods : bads;
        var tail = contrast.Count > 0
            ? $" — but {string.Join(" and ", contrast)} than in most states."
            : agree.Count > 0 ? $" — and {string.Join(" and ", agree)} than in most states." : ".";
        return (headline, $" — cost of living {cost.DisplayValue} (U.S. = 100, {position}){tail}");

        // "Most states" only when the state is clearly on one side (outer 40% of the field).
        void Classify(StateLivingMetricViewModel metric, string good, string bad)
        {
            var count = metric.AvailableStateCount;
            if (metric.Rank <= count * 0.4) goods.Add(good);
            else if (metric.Rank > count * 0.6) bads.Add(bad);
        }
    }

    private static IReadOnlyList<StateLivingStatTileViewModel> BuildHeadlineStats(
        IReadOnlyList<StateLivingMetricViewModel> metrics)
    {
        var labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["cost-of-living"] = "Cost of living",
            ["home-value"] = "Median home",
            ["median-rent"] = "Median rent",
            ["median-income"] = "Household income",
            ["violent-crime"] = "Violent crime",
            ["average-temperature"] = "Avg temperature"
        };

        return metrics.Select(metric =>
        {
            var n = metric.AvailableStateCount;
            var isTemperature = metric.Slug == "average-temperature";
            var note = isTemperature ? BuildClimateLabel(metric.RawValue).Replace(" annual", "").Replace(" climate", "").ToLowerInvariant() : RankLabel(metric);
            var value = metric.DisplayValue;
            if (metric.Slug == "violent-crime")
            {
                value = StripPer100k(value) ?? value;
                note += " · per 100k";
            }

            return new StateLivingStatTileViewModel
            {
                Label = labels.TryGetValue(metric.Slug, out var label) ? label : metric.Name,
                Value = value,
                Note = note,
                Tone = isTemperature || n < 3 ? string.Empty
                    : metric.Rank <= n / 3d ? "good"
                    : metric.Rank > n * 2 / 3d ? "bad" : string.Empty
            };
        }).ToList();
    }

    // "#5 lowest" / "#3 highest": counted from whichever end of the field the state is nearer.
    private static string RankLabel(StateLivingMetricViewModel metric)
        => metric.LowestRank <= metric.HighestRank ? $"#{metric.LowestRank} lowest" : $"#{metric.HighestRank} highest";

    private static string? StripPer100k(string? value)
        => value?.Replace(" per 100k", string.Empty, StringComparison.Ordinal);

    private static string Ordinal(int number)
    {
        var suffix = (number % 100) is 11 or 12 or 13 ? "th" : (number % 10) switch
        {
            1 => "st",
            2 => "nd",
            3 => "rd",
            _ => "th"
        };
        return $"{number}{suffix}";
    }

    private static string BuildOverview(
        State state,
        IReadOnlyDictionary<string, StateLivingMetricViewModel> metrics,
        IReadOnlyList<ScoredMetric> strengths,
        IReadOnlyList<ScoredMetric> tradeoffs)
    {
        var cost = metrics.TryGetValue("cost-of-living", out var costMetric)
            ? $"Its cost-of-living index is {costMetric.DisplayValue}, compared with a national benchmark of 100."
            : "Cost-of-living data is not available for this place.";
        var strength = strengths.Count > 0 ? strengths[0].Metric.Name.ToLowerInvariant() : "several statewide measures";
        var tradeoff = tradeoffs.Count > 0 ? tradeoffs[0].Metric.Name.ToLowerInvariant() : "local conditions";
        return $"{cost} In the current dataset, {state.Name}'s strongest relative area is {strength}; its biggest statewide trade-off is {tradeoff}. Use these numbers as a screening tool, then compare the city, county, and neighborhood you are considering.";
    }

    private static string BuildMovingOverview(
        State state,
        IReadOnlyDictionary<string, StateLivingMetricViewModel> metrics,
        IReadOnlyList<ScoredMetric> strengths,
        IReadOnlyList<ScoredMetric> tradeoffs)
    {
        var region = string.IsNullOrWhiteSpace(state.Region) ? "the United States" : $"the {state.Region}";
        var housing = metrics.TryGetValue("home-value", out var home)
            ? $"a typical statewide home value of {home.DisplayValue}"
            : "housing costs that vary by market";
        var income = metrics.TryGetValue("median-income", out var incomeMetric)
            ? $"median household income of {incomeMetric.DisplayValue}"
            : "local income conditions";
        var strength = strengths.FirstOrDefault()?.Metric.Name.ToLowerInvariant() ?? "its lifestyle profile";
        var tradeoff = tradeoffs.FirstOrDefault()?.Metric.Name.ToLowerInvariant() ?? "local costs and services";

        return $"Moving to {state.Name} means comparing {housing} with {income}. Within {region}, the state stands out most for {strength}, while {tradeoff} is the first issue to investigate for the county and city on your shortlist. Before signing a lease or buying, compare commute patterns, insurance, taxes, schools, and neighborhood-level safety—not only the statewide average.";
    }

    private static string BuildCostOfLivingSummary(
        State state,
        IReadOnlyDictionary<string, StateLivingMetricViewModel> metrics)
    {
        if (!metrics.TryGetValue("cost-of-living", out var cost))
            return $"A comparable statewide cost-of-living index is not available for {state.Name}; use the housing, income, tax, and local price measures shown below.";

        var relation = cost.RawValue switch
        {
            < 95 => "below",
            > 105 => "above",
            _ => "close to"
        };
        var rent = metrics.TryGetValue("median-rent", out var rentMetric)
            ? $" Median gross rent is {rentMetric.DisplayValue}"
            : string.Empty;
        var home = metrics.TryGetValue("home-value", out var homeMetric)
            ? $", and the typical statewide home value is {homeMetric.DisplayValue}."
            : ".";
        var income = metrics.TryGetValue("median-income", out var incomeMetric)
            ? $" Compare those costs with median household income of {incomeMetric.DisplayValue}."
            : string.Empty;

        return $"The {state.Name} cost-of-living index is {cost.DisplayValue}, which is {relation} the national benchmark of 100.{rent}{home}{income}";
    }

    private static IReadOnlyList<StateLivingFaqViewModel> BuildFaqs(
        State state,
        string verdict,
        string overview,
        string movingOverview,
        string costSummary,
        IReadOnlyDictionary<string, StateLivingMetricViewModel> metrics)
    {
        var safety = metrics.TryGetValue("violent-crime", out var safetyMetric)
            ? $"{safetyMetric.DisplayValue}, ranking #{safetyMetric.Rank} of {safetyMetric.AvailableStateCount} states with available data"
            : "not available in the current statewide dataset";
        var climate = metrics.TryGetValue("average-temperature", out var climateMetric)
            ? $"{climateMetric.DisplayValue} as a long-term statewide annual average"
            : "best checked through city-level climate normals";

        var faqs = new List<StateLivingFaqViewModel>
        {
            new StateLivingFaqViewModel
            {
                Question = $"Is {state.Name} a good place to live?",
                Answer = $"{verdict} {overview}"
            },
            new StateLivingFaqViewModel
            {
                Question = $"What is the cost of living in {state.Name}?",
                Answer = costSummary
            },
            new StateLivingFaqViewModel
            {
                Question = $"What should I know before moving to {state.Name}?",
                Answer = movingOverview
            },
            new StateLivingFaqViewModel
            {
                Question = $"How safe is {state.Name}?",
                Answer = $"The statewide violent crime measure is {safety}. Crime can differ substantially by county, city, and neighborhood, so use this as a first comparison rather than a local safety forecast."
            },
            new StateLivingFaqViewModel
            {
                Question = $"What is the climate like in {state.Name}?",
                Answer = $"The climate measure used here is {climate}. Statewide averages smooth out elevation, coastal, urban, and north–south differences."
            }
        };

        if (metrics.TryGetValue("median-rent", out var rent))
        {
            faqs.Insert(2, new StateLivingFaqViewModel
            {
                Question = $"How much is rent in {state.Name}?",
                Answer = $"Median gross rent in {state.Name} is {rent.DisplayValue}, {ExtremePlace(rent)} of {rent.AvailableStateCount} states. Rents in the biggest metro areas usually run above the statewide median, and small towns below it."
            });
        }

        if (metrics.TryGetValue("cost-of-living", out var cost) && cost.RawValue > 0)
        {
            var needed = Math.Round(60_000 * cost.RawValue / 100 / 10) * 10;
            var income = metrics.TryGetValue("median-income", out var incomeMetric)
                ? $" For reference, median household income in {state.Name} is {incomeMetric.DisplayValue}."
                : string.Empty;
            faqs.Insert(3, new StateLivingFaqViewModel
            {
                Question = $"What salary do you need to live in {state.Name}?",
                Answer = $"With a cost-of-living index of {cost.DisplayValue}, about ${needed:N0} in {state.Name} buys what $60,000 buys in an average-cost state.{income} Taxes, rent, and your household size shift the real number."
            });
        }

        return faqs;
    }

    private static string BuildHubSummary(
        State state,
        StateLivingMetricViewModel? cost,
        StateLivingMetricViewModel? safety,
        StateLivingMetricViewModel? climate,
        StateLivingMetricViewModel? quality)
    {
        var parts = new List<string>();
        if (cost is not null)
            parts.Add(cost.RawValue <= 100 ? "below-average statewide costs" : "above-average statewide costs");
        if (safety is not null && safety.Rank <= Math.Ceiling(safety.AvailableStateCount / 3d))
            parts.Add("a top-third safety standing");
        if (quality is not null && quality.Rank <= Math.Ceiling(quality.AvailableStateCount / 3d))
            parts.Add("a top-third livability score");
        if (climate is not null)
            parts.Add(BuildClimateLabel(climate.RawValue).ToLowerInvariant());

        var summary = parts.Take(2).ToList();
        return summary.Count switch
        {
            0 => $"Open the {state.Name} guide for costs, safety, climate, and quality-of-life data.",
            1 => $"{state.Name} combines {summary[0]}.",
            _ => $"{state.Name} combines {summary[0]} with {summary[1]}."
        };
    }

    private static string BuildClimateLabel(double? averageTemperature)
    {
        if (!averageTemperature.HasValue)
            return "Climate data unavailable";
        return averageTemperature.Value switch
        {
            < 45 => "Cool annual climate",
            < 55 => "Four-season climate",
            < 65 => "Mild-to-warm climate",
            _ => "Warm annual climate"
        };
    }

    // Metrics that only restate cost of living, or whose "better" direction is a matter of taste,
    // never become a pro or con on their own.
    private static readonly HashSet<string> ProsConsExcluded = new(StringComparer.OrdinalIgnoreCase)
    {
        "cost-of-living", "purchasing-power", "single-person-living-wage",
        "average-temperature", "annual-precipitation"
    };

    // Cost of living always leads (pro when below 100, con above), matching the lead line;
    // the rest are the metrics furthest toward the best / worst end of the field.
    private static IReadOnlyList<string> BuildProsCons(
        IReadOnlyList<ScoredMetric> scored,
        IReadOnlyDictionary<string, StateLivingMetricViewModel> metrics,
        bool positive)
    {
        var points = new List<string>();
        if (metrics.TryGetValue("cost-of-living", out var cost) && cost.RawValue != 100 && (cost.RawValue < 100) == positive)
            points.Add(BuildPoint(cost, positive));

        var candidates = scored.Where(item => !ProsConsExcluded.Contains(item.Metric.Slug));
        candidates = positive
            ? candidates.Where(item => item.Score > 50).OrderByDescending(item => item.Score)
            : candidates.Where(item => item.Score < 50).OrderBy(item => item.Score);
        points.AddRange(candidates.Take(3 - points.Count).Select(item => BuildPoint(item.Metric, positive)));
        return points;
    }

    private static string BuildPoint(StateLivingMetricViewModel metric, bool positive)
    {
        var n = metric.AvailableStateCount;
        if (metric.Slug == "cost-of-living")
        {
            var gap = Math.Abs(100 - metric.RawValue);
            return metric.RawValue < 100
                ? $"Cost of living is {gap:0}% below the U.S. average — {ExtremePlace(metric)} of {n}."
                : $"Cost of living is {gap:0}% above the U.S. average — {ExtremePlace(metric)} of {n}.";
        }

        // Rank-type metrics ("#8") already carry their place.
        if (metric.DisplayValue.StartsWith('#'))
            return $"{metric.Name}: {metric.DisplayValue} of {n}.";

        return $"{metric.Name}: {metric.DisplayValue} — {ExtremePlace(metric)} of {n}.";
    }

    // "the lowest" / "2nd highest", counted from the nearer end of the field.
    private static string ExtremePlace(StateLivingMetricViewModel metric)
    {
        var nearLow = metric.LowestRank <= metric.HighestRank;
        var rank = nearLow ? metric.LowestRank : metric.HighestRank;
        var word = nearLow ? "lowest" : "highest";
        return rank == 1 ? $"the {word}" : $"the {Ordinal(rank)} {word}";
    }

    private sealed record ScoredMetric(StateLivingMetricViewModel Metric, double Score);

    private sealed class StateLivingPhotoManifest
    {
        public Dictionary<string, List<StateLivingPhotoViewModel>> States { get; init; }
            = new(StringComparer.OrdinalIgnoreCase);
    }
}
