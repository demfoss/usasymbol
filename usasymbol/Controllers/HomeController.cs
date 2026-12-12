using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using USASymbol.Data;
using USASymbol.Models.ViewModels;
using usasymbol.Models;
using System.Globalization;
using USASymbol.Services.Interface;
using YamlDotNet.Serialization;

namespace USASymbol.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;
        private readonly IComparisonStatsService _statsService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext dbContext, IComparisonStatsService statsService,
            IWebHostEnvironment environment, ILogger<HomeController> logger)
        {
            _dbContext = dbContext;
            _statsService = statsService;
            _environment = environment;
            _logger = logger;
        }

        [OutputCache(PolicyName = "SymbolDetail")]
        public async Task<IActionResult> Index()
        {
            var states = await _dbContext.States
                .AsNoTracking()
                .Where(state => state.Abbreviation != "DC")
                .OrderBy(state => state.Name)
                .Select(state => new HomeStateMapItem
                {
                    Name = state.Name,
                    Slug = state.Slug,
                    Abbreviation = state.Abbreviation,
                    Capital = state.Capital,
                    Population = state.Population
                })
                .ToListAsync();

            return View(new HomeViewModel { StateMapItems = states, MapMetrics = await BuildMapMetricsAsync(states) });
        }

        /// <summary>
        /// Layers for the home tile map. Ranks come from the same data as the linked ranking pages
        /// (state stats for computed tables, the YAML table otherwise), so "#12 of 50" matches the page.
        /// </summary>
        private async Task<List<HomeMapMetric>> BuildMapMetricsAsync(List<HomeStateMapItem> states)
        {
            var abbrBySlug = states.ToDictionary(s => s.Slug, s => s.Abbreviation, StringComparer.OrdinalIgnoreCase);
            var metrics = new List<HomeMapMetric>();
            var us = CultureInfo.GetCultureInfo("en-US");

            try
            {
                var stats = await _statsService.GetAllStatsAsync();

                HomeMapMetric FromStats(string key, string label, string url, string top, string bottom,
                    Func<USASymbol.Models.StateStats, double?> pick, Func<double, string> format)
                {
                    var metric = new HomeMapMetric { Key = key, Label = label, Url = url, TopLabel = top, BottomLabel = bottom };
                    var ordered = stats
                        .Where(p => abbrBySlug.ContainsKey(p.Key) && pick(p.Value).HasValue)
                        .Select(p => (Abbr: abbrBySlug[p.Key], Name: p.Key, Value: pick(p.Value)!.Value))
                        .OrderByDescending(e => e.Value).ThenBy(e => e.Name) // same order as RankingsController computed tables
                        .ToList();
                    for (var i = 0; i < ordered.Count; i++)
                        metric.Ranks[ordered[i].Abbr] = new HomeMapRank { Rank = i + 1, Value = format(ordered[i].Value) };
                    metric.Total = ordered.Count;
                    return metric;
                }

                metrics.Add(FromStats("cost", "Cost of living", "/rankings/economy/states-by-cost-of-living",
                    "Most expensive", "Least expensive", s => s.CostOfLivingIndex, v => $"Index {v.ToString("F1", us)}"));
                metrics.Add(FromStats("income", "Income", "/rankings/economy/states-by-median-income",
                    "Highest income", "Lowest income", s => s.MedianHouseholdIncome, v => $"{v.ToString("C0", us)} median"));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Home map: state stats unavailable");
            }

            var safety = FromYaml("safety", "Safety", "crime/safest-states-in-the-us", "/rankings/crime/safest-states-in-the-us",
                "Safest", "Least safe", "violent_crime_rate", v => $"{v} violent crimes per 100k", abbrBySlug);
            if (safety != null) metrics.Add(safety);
            var schools = FromYaml("schools", "Schools", "education/public-school-rankings-by-state", "/rankings/education/public-school-rankings-by-state",
                "Best schools", "Weakest schools", null, null, abbrBySlug);
            if (schools != null) metrics.Add(schools);

            return metrics.Where(m => m.Total >= 40).ToList();
        }

        private HomeMapMetric? FromYaml(string key, string label, string file, string url, string top, string bottom,
            string? valueKey, Func<string, string>? format, Dictionary<string, string> abbrBySlug)
        {
            try
            {
                var path = Path.Combine(_environment.ContentRootPath, "Content", "rankings", file + ".yml");
                if (!System.IO.File.Exists(path)) path = Path.ChangeExtension(path, ".yaml");
                if (!System.IO.File.Exists(path)) return null;
                var root = new DeserializerBuilder().IgnoreUnmatchedProperties().Build()
                    .Deserialize<Dictionary<string, object?>>(System.IO.File.ReadAllText(path));
                if (root?.GetValueOrDefault("table") is not Dictionary<object, object> table
                    || table.GetValueOrDefault("rows") is not List<object> rows) return null;

                var metric = new HomeMapMetric { Key = key, Label = label, Url = url, TopLabel = top, BottomLabel = bottom };
                foreach (var row in rows.OfType<Dictionary<object, object>>())
                {
                    var slug = row.GetValueOrDefault("state_slug")?.ToString();
                    if (slug == null || !abbrBySlug.TryGetValue(slug, out var abbr)) continue;
                    if (!int.TryParse(row.GetValueOrDefault("rank")?.ToString(), out var rank)) continue;
                    var raw = valueKey == null ? null : Convert.ToString(row.GetValueOrDefault(valueKey), CultureInfo.InvariantCulture);
                    metric.Ranks[abbr] = new HomeMapRank { Rank = rank, Value = string.IsNullOrWhiteSpace(raw) || format == null ? "" : format(raw) };
                }
                metric.Total = metric.Ranks.Count;
                return metric;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Home map: could not read ranking {File}", file);
                return null;
            }
        }

        [HttpGet("/editorial-policy")]
        public IActionResult EditorialPolicy() => View();

        [HttpGet("/accessibility")]
        public IActionResult Accessibility() => View();

        [HttpGet("/terms")]
        public IActionResult Terms() => View();

        [HttpGet("/about")]
        public IActionResult About() => View();

        [HttpGet("/about/artsiom-dusau")]
        public IActionResult ArtsiomDusau() => View();

        [HttpGet("/contact")]
        public IActionResult Contact() => View();

        [HttpGet("/privacy")]
        public IActionResult Privacy() => View();

        [HttpGet("/privacy-policy")]
        [HttpGet("/privacy-policy/")]
        [HttpGet("/privacy-policy.html")]
        [HttpGet("/privacy-policy.php")]
        [HttpGet("/privacy-policy.aspx")]
        [HttpGet("/privacy.html")]
        [HttpGet("/privacy.php")]
        [HttpGet("/privacy.aspx")]
        public IActionResult PrivacyRedirect() => RedirectPermanent("/privacy");

        public IActionResult Quiz() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewData["Robots"] = "noindex, nofollow";
            ViewData["NoCanonical"] = true;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("Error/{statusCode}")]
        public IActionResult Error(int statusCode)
        {
            ViewData["Robots"] = "noindex, nofollow";
            ViewData["NoCanonical"] = true;
            if (statusCode == 404)
            {
                ViewData["Title"] = "Page Not Found - USA Symbol";
                return View("NotFound");
            }

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
