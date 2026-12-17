namespace USASymbol.Helpers;

/// <summary>
/// Where a compare metric is ranked for all 50 states. Used by the White Cube compare pages so every metric row
/// links to its ranking. Metrics with no dedicated /rankings page fall back to the compare category table
/// (/compare/{group}), which ranks all states on every metric of that group.
/// </summary>
public static class CompareRankingLinks
{
    private static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["population"] = "/rankings/demographics/states-by-population",
        ["density"] = "/rankings/demographics/states-by-population-density",
        ["domestic-migration"] = "/rankings/demographics/domestic-migration-by-state",
        ["college-educated"] = "/rankings/education/bachelors-degree-attainment-by-state",
        ["median-income"] = "/rankings/economy/states-by-median-income",
        ["poverty-rate"] = "/rankings/economy/states-by-poverty-rate",
        ["unemployment-rate"] = "/rankings/economy/states-by-unemployment",
        ["childcare-costs"] = "/rankings/economy/average-childcare-costs",
        ["regional-price-parity"] = "/rankings/economy/states-by-cost-of-living",
        ["purchasing-power"] = "/rankings/economy/purchasing-power-by-state",
        ["minimum-wage"] = "/rankings/economy/minimum-wage-by-state",
        ["unemployment-benefit"] = "/rankings/government/unemployment-benefits-by-state",
        ["cost-of-living"] = "/rankings/economy/states-by-cost-of-living",
        ["commute-time"] = "/rankings/infrastructure/longest-commute-by-state",
        ["gas-price"] = "/rankings/economy/states-by-gas-price",
        ["gas-tax"] = "/rankings/economy/gas-tax-by-state",
        ["electricity-rates"] = "/rankings/economy/average-electric-bill-by-state",
        ["car-insurance"] = "/rankings/economy/car-insurance-cost-by-state",
        ["average-temperature"] = "/rankings/geography/hottest-states-in-the-us",
        ["summer-temperature"] = "/rankings/geography/hottest-states-in-the-us",
        ["winter-temperature"] = "/rankings/geography/coldest-states-in-the-us",
        ["annual-precipitation"] = "/rankings/geography/average-rainfall-by-state",
        ["average-wind-speed"] = "/rankings/geography/windiest-states-in-the-us",
        ["lightning-density"] = "/rankings/geography/most-likely-to-be-struck-by-lightning",
        ["home-value"] = "/rankings/economy/states-by-home-value",
        ["median-rent"] = "/rankings/economy/average-rent-by-state",
        ["homeownership-rate"] = "/rankings/economy/homeownership-rate-by-state",
        ["home-insurance"] = "/rankings/economy/home-insurance-cost-by-state",
        ["income-tax"] = "/rankings/taxes/states-by-income-tax",
        ["sales-tax"] = "/rankings/taxes/sales-tax-by-state",
        ["property-tax"] = "/rankings/taxes/states-by-property-tax",
        ["tax-burden"] = "/rankings/taxes/tax-burden-by-state",
        ["grocery-tax"] = "/rankings/taxes/grocery-tax-by-state",
        ["death-tax"] = "/rankings/taxes/death-tax-states",
        ["vehicle-property-tax"] = "/rankings/taxes/vehicle-property-tax-by-state",
        ["political-lean"] = "/rankings/government/red-and-blue-states",
        ["presidential-voting-margin"] = "/rankings/government/red-and-blue-states",
        ["governor-party"] = "/rankings/government/trifecta-states-by-party-control",
        ["state-house-control"] = "/rankings/government/trifecta-states-by-party-control",
        ["state-senate-control"] = "/rankings/government/trifecta-states-by-party-control",
        ["trifecta"] = "/rankings/government/trifecta-states-by-party-control",
        ["electoral-votes"] = "/rankings/government/electoral-votes-by-state",
        ["alcohol-laws"] = "/rankings/law/alcohol-sales-laws",
        ["marijuana-legalization"] = "/rankings/law/marijuana-legality-by-state",
        ["marriage-age"] = "/rankings/law/marriage-age-by-state",
        ["gun-ownership"] = "/rankings/government/gun-ownership-by-state",
        ["abortion-laws"] = "/rankings/law/abortion-laws-by-state",
        ["right-to-work"] = "/rankings/law/right-to-work-states",
        ["land-area"] = "/rankings/geography/states-by-land-area",
        ["highest-point"] = "/rankings/geography/highest-point-by-state",
        ["capital"] = "/rankings/geography/states-capital-cities",
        ["life-expectancy"] = "/rankings/health/states-by-life-expectancy",
        ["uninsured-rate"] = "/rankings/health/states-by-uninsured-rate",
        ["obesity-rate"] = "/rankings/health/states-by-obesity-rate",
        ["best-healthcare"] = "/rankings/health/best-healthcare-by-state",
        ["infant-mortality"] = "/rankings/health/infant-mortality-rate-by-state",
        ["overdose-death-rate"] = "/rankings/health/drug-overdose-death-rate-by-state",
        ["violent-crime"] = "/rankings/crime/crime-rate-by-state",
        ["property-crime"] = "/rankings/crime/crime-rate-by-state",
        ["hs-graduation-rate"] = "/rankings/education/high-school-graduation-rates-by-state",
        ["student-teacher-ratio"] = "/rankings/education/student-teacher-ratio-by-state",
        ["school-spending"] = "/rankings/education/school-spending-by-state",
        ["teacher-salary"] = "/rankings/education/teacher-salary-by-state",
        ["public-school-rank"] = "/rankings/education/public-school-rankings-by-state",
        ["student-loan-debt"] = "/rankings/education/student-loan-debt-by-state",
        ["college-graduation-rate"] = "/rankings/education/college-graduation-rate-by-state",
        ["hurricane-risk"] = "/rankings/nature/hurricane-frequency-by-state",
        ["tornado-risk"] = "/rankings/nature/tornado-frequency-by-state",
        ["earthquake-risk"] = "/rankings/nature/earthquake-frequency-by-state",
        ["wildfire-risk"] = "/rankings/nature/wildfire-risk-by-state",
        ["aza-zoos"] = "/rankings/culture/zoos-by-state",
        ["single-person-living-wage"] = "/rankings/economy/single-person-living-wage",
        ["average-credit-score"] = "/rankings/economy/average-credit-score-by-state",
        ["water-quality"] = "/rankings/infrastructure/water-quality-by-state",
        ["power-outages"] = "/rankings/infrastructure/power-outages-by-state",
        ["road-quality"] = "/rankings/infrastructure/road-quality-by-state",
        ["renewable-electricity"] = "/rankings/infrastructure/renewable-energy-by-state",
        ["largest-airport"] = "/rankings/infrastructure/largest-airport-by-state",
        ["casinos"] = "/rankings/culture/casinos-by-state",
        ["ufo-sightings"] = "/rankings/culture/states-by-ufo-sightings",
        ["most-popular-car"] = "/rankings/culture/most-popular-car-by-state",
    };

    /// <summary>True when the metric has its own /rankings page (not the category fallback).</summary>
    public static bool HasRanking(string metricSlug) => Map.ContainsKey(metricSlug);

    /// <summary>Ranking URL for the metric, or the compare category table for its group.</summary>
    public static string For(string metricSlug, string groupSlug) =>
        Map.TryGetValue(metricSlug, out var url) ? url : $"/compare/{groupSlug}";

    public static IEnumerable<string> AllUrls => Map.Values.Distinct();
}

/// <summary>
/// Whether a compare row may carry the "leader" check mark. Rows where more or less is neither better nor worse
/// (population, size, politics, laws, culture counts) never get one, so the mark always means "better here".
/// </summary>
public static class CompareLeadMark
{
    private static readonly HashSet<string> NeutralGroups = new(StringComparer.OrdinalIgnoreCase)
    {
        "politics", "laws", "geography", "culture"
    };
    private static readonly HashSet<string> NeutralMetrics = new(StringComparer.OrdinalIgnoreCase)
    {
        "population", "density", "population-growth", "capital", "statehood", "political-lean"
    };

    public static bool Show(USASymbol.Models.ComparisonMetricDefinition metric) =>
        !NeutralGroups.Contains(metric.GroupSlug) && !NeutralMetrics.Contains(metric.Slug);
}

/// <summary>One Font Awesome icon per compare metric group, used on every compare page (hub tiles, group headers, chips).</summary>
public static class CompareGroupIcons
{
    private static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["demographics"] = "fa-solid fa-people-group", ["economy"] = "fa-solid fa-sack-dollar", ["income"] = "fa-solid fa-sack-dollar",
        ["jobs"] = "fa-solid fa-briefcase", ["labor"] = "fa-solid fa-briefcase", ["quality-of-life"] = "fa-solid fa-heart-pulse",
        ["housing"] = "fa-solid fa-house", ["taxes"] = "fa-solid fa-file-invoice-dollar", ["politics"] = "fa-solid fa-landmark-dome",
        ["laws"] = "fa-solid fa-scale-balanced", ["geography"] = "fa-solid fa-map", ["climate"] = "fa-solid fa-temperature-half",
        ["safety"] = "fa-solid fa-shield-halved", ["health"] = "fa-solid fa-stethoscope", ["education"] = "fa-solid fa-graduation-cap",
        ["retirement"] = "fa-solid fa-person-cane", ["infrastructure"] = "fa-solid fa-road", ["disasters"] = "fa-solid fa-house-flood-water",
        ["culture"] = "fa-solid fa-masks-theater",
    };
    public static string For(string? groupSlug) => groupSlug != null && Map.TryGetValue(groupSlug, out var i) ? i : "fa-solid fa-chart-column";
}
