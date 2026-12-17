using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using USASymbol.Data;
using USASymbol.Models.ViewModels;
using usasymbol.Models;
using System.Globalization;
using USASymbol.Services;
using USASymbol.Extensions;
using YamlDotNet.Serialization;

namespace USASymbol.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;
        private readonly RankingDirectoryService _rankingDirectory;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext dbContext, RankingDirectoryService rankingDirectory,
            IWebHostEnvironment environment, ILogger<HomeController> logger)
        {
            _dbContext = dbContext;
            _rankingDirectory = rankingDirectory;
            _environment = environment;
            _logger = logger;
        }

        [OutputCache(PolicyName = "SymbolDetail")]
        public async Task<IActionResult> Index()
        {
            var allStates = await _dbContext.States
                .AsNoTracking()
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

            var symbols = await _dbContext.Symbols
                .AsNoTracking()
                .Select(s => new HomeSymbolRow(s.Id, s.StateId, s.Type, s.Name, s.Slug, s.Designation, s.AdoptedYear, s.ImageUrl))
                .ToListAsync();
            var stateById = await _dbContext.States.AsNoTracking()
                .Select(s => new { s.Id, s.Name, s.Slug, s.Abbreviation })
                .ToDictionaryAsync(s => s.Id);
            var dcId = stateById.Values.FirstOrDefault(s => s.Abbreviation == "DC")?.Id;

            var model = new HomeViewModel
            {
                StateMapItems = allStates.Where(s => s.Abbreviation != "DC").ToList(),
                DistrictOfColumbia = allStates.FirstOrDefault(s => s.Abbreviation == "DC"),
                SymbolTypeCount = await _dbContext.SymbolCategories.CountAsync()
            };

            // ---- Symbol of the day: same pick for everyone on a given UTC date ----
            var living = new[] { "bird", "flower", "tree", "mammal", "insect", "fish", "reptile", "amphibian" };
            var pool = symbols
                .Where(s => living.Contains(s.Type) && !string.IsNullOrWhiteSpace(s.ImageUrl)
                    && !s.ImageUrl!.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
                    && stateById.ContainsKey(s.StateId) && s.StateId != dcId
                    && System.IO.File.Exists(Path.Combine(_environment.WebRootPath, s.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar))))
                .OrderBy(s => s.Id)
                .ToList();
            if (pool.Count > 0)
            {
                var day = (int)(DateTime.UtcNow.Date - new DateTime(2026, 1, 1)).TotalDays;
                var pick = pool[((day * 37) % pool.Count + pool.Count) % pool.Count];
                var st = stateById[pick.StateId];
                model.SymbolOfDay = new HomeSymbolOfDay
                {
                    Name = pick.Name,
                    StateName = st.Name,
                    TypeLabel = pick.Type,
                    AdoptedYear = pick.AdoptedYear,
                    ImageUrl = pick.ImageUrl,
                    Url = new USASymbol.Models.Symbol { Type = pick.Type, Slug = pick.Slug }.ToSymbolUrl(st.Slug),
                    MoreStates = symbols.Where(s => s.Type == pick.Type && s.StateId != pick.StateId && s.StateId != dcId
                            && string.Equals(s.Name, pick.Name, StringComparison.OrdinalIgnoreCase))
                        .Select(s => s.StateId).Distinct().Count()
                };
            }

            // ---- Symbol types with real state counts ----
            string CountText(Func<HomeSymbolRow, bool> match)
            {
                var ids = symbols.Where(match).Select(s => s.StateId).Distinct().ToList();
                var n = ids.Count(id => id != dcId);
                var dc = dcId.HasValue && ids.Contains(dcId.Value);
                if (n == 0) return "";
                var states = n == 50 ? "All 50 states" : n == 1 ? "1 state" : $"{n} states";
                return states + (dc ? " and D.C." : "");
            }
            bool Food(HomeSymbolRow s, params string[] words) =>
                s.Type == "food" && words.Any(w => (s.Designation ?? "").Contains(w, StringComparison.OrdinalIgnoreCase));

            model.FeaturedSymbols = new List<HomeSymbolType>
            {
                new() { Slug = "birds", Name = "State birds", Icon = "fa-solid fa-dove", ImageUrl = "/images/birds/eastern-bluebird.webp", CountText = CountText(s => s.Type == "bird") },
                new() { Slug = "flowers", Name = "State flowers", Icon = "fa-solid fa-spa", ImageUrl = "/images/flowers/sunflower.webp", CountText = CountText(s => s.Type == "flower") },
                new() { Slug = "flags", Name = "State flags", Icon = "fa-solid fa-flag", ImageUrl = "/images/states/flags/large/ca.webp", CountText = CountText(s => s.Type == "flag") },
                new() { Slug = "trees", Name = "State trees", Icon = "fa-solid fa-tree", ImageUrl = "/images/trees/california-redwood.webp", CountText = CountText(s => s.Type == "tree") }
            };
            model.SymbolTypes = new List<HomeSymbolType>
            {
                new() { Slug = "state-seals", Name = "State seals", Icon = "fa-solid fa-stamp", Group = "gov", CountText = CountText(s => s.Type == "state-seal") },
                new() { Slug = "mottos", Name = "State mottos", Icon = "fa-solid fa-quote-left", Group = "gov", CountText = CountText(s => s.Type == "motto") },
                new() { Slug = "nicknames", Name = "State nicknames", Icon = "fa-solid fa-tag", Group = "gov", CountText = CountText(s => s.Type == "nickname") },
                new() { Slug = "coats-of-arms", Name = "Coats of arms", Icon = "fa-solid fa-shield-halved", Group = "gov", CountText = "" },
                new() { Slug = "insects", Name = "State insects", Icon = "fa-solid fa-bug", Group = "nature", CountText = CountText(s => s.Type == "insect") },
                new() { Slug = "dogs", Name = "State dogs", Icon = "fa-solid fa-dog", Group = "nature", CountText = CountText(s => s.Type == "mammal" && (s.Designation ?? "").Contains("dog", StringComparison.OrdinalIgnoreCase)) },
                new() { Slug = "fossils", Name = "State fossils", Icon = "fa-solid fa-bone", Group = "earth", CountText = CountText(s => s.Type == "fossil") },
                new() { Slug = "gemstones", Name = "State gemstones", Icon = "fa-solid fa-gem", Group = "earth", CountText = CountText(s => s.Type == "gemstone") },
                new() { Slug = "minerals", Name = "State minerals", Icon = "fa-solid fa-mountain", Group = "earth", CountText = CountText(s => s.Type == "mineral") },
                new() { Slug = "beverages", Name = "State beverages", Icon = "fa-solid fa-mug-hot", Group = "food", CountText = CountText(s => s.Type == "beverage") },
                new() { Slug = "fruits", Name = "State fruits", Icon = "fa-solid fa-apple-whole", Group = "food", CountText = CountText(s => Food(s, "fruit", "berry")) },
                new() { Slug = "pies", Name = "State pies", Icon = "fa-solid fa-chart-pie", Group = "food", CountText = CountText(s => Food(s, "pie")) }
            };

            // ---- Rankings ----
            try
            {
                var categories = await _rankingDirectory.GetCategoriesAsync();
                var entries = categories.SelectMany(c => c.Entries)
                    .GroupBy(e => e.Url, StringComparer.OrdinalIgnoreCase)
                    .Select(g => g.FirstOrDefault(e => e.Url.StartsWith($"/rankings/{e.CategoryId}/", StringComparison.OrdinalIgnoreCase)) ?? g.First())
                    .ToDictionary(e => e.Url, StringComparer.OrdinalIgnoreCase);
                model.RankingCount = entries.Count;
                // Most-clicked rankings in Search Console (export of 2026-12-16) + the four layers of the old home map.
                foreach (var url in HomeRankingUrls)
                {
                    if (entries.TryGetValue(url, out var e))
                        model.Rankings.Add(new HomeRankingLink { Title = e.Title, Url = e.Url, Category = e.CategoryTitle });
                }
                var titles = categories.ToDictionary(c => c.Id, c => c.Title, StringComparer.OrdinalIgnoreCase);
                foreach (var id in new[] { "demographics", "economy", "geography", "government", "culture" })
                {
                    if (titles.TryGetValue(id, out var t))
                        model.RankingTopics.Add(new HomeRankingLink { Title = t, Url = $"/rankings/{id}" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Home: ranking directory unavailable");
            }

            model.Fact = BuildFactOfWeek();
            model.Collections = BuildCollections();

            return View(model);
        }

        private sealed record HomeSymbolRow(int Id, int StateId, string Type, string Name, string Slug, string? Designation, int? AdoptedYear, string? ImageUrl);

        private static readonly string[] HomeRankingUrls =
        {
            "/rankings/economy/states-by-cost-of-living",
            "/rankings/geography/state-capitals-by-elevation",
            "/rankings/economy/fortune-500-companies-by-state",
            "/rankings/sports/hunting-license-sales-by-state",
            "/rankings/taxes/cigarette-prices-by-state",
            "/rankings/law/alcohol-sales-laws",
            "/rankings/economy/states-by-median-income",
            "/rankings/crime/safest-states-in-the-us",
            "/rankings/education/public-school-rankings-by-state",
            "/rankings/geography/lighthouses-by-state"
        };

        // Fact of the week rotates through these rankings (ISO week number). Sentence follows the big number.
        private static readonly (string File, string Sentence, string? Year)[] FactCandidates =
        {
            ("demographics/birth-rate-by-state", "births per 1,000 residents in {0}, the highest of any state.", "2025"),
            ("economy/fortune-500-companies-by-state", "Fortune 500 headquarters in {0}, more than any other state.", null),
            ("sports/hunting-license-sales-by-state", "hunting license holders per 100 residents in {0}, the most of any state.", null),
            ("geography/lighthouses-by-state", "active and historic lighthouses in {0}, more than any other state.", null),
            ("food/mcdonalds-by-state", "McDonald's locations in {0}, more than any other state.", null)
        };

        private HomeFact? BuildFactOfWeek()
        {
            var week = ISOWeek.GetWeekOfYear(DateTime.UtcNow);
            for (var attempt = 0; attempt < FactCandidates.Length; attempt++)
            {
                var c = FactCandidates[(week + attempt) % FactCandidates.Length];
                try
                {
                    var fact = ReadFact(c.File, c.Sentence, c.Year);
                    if (fact != null) return fact;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Home: fact of the week from {File} failed", c.File);
                }
            }
            return null;
        }

        private HomeFact? ReadFact(string file, string sentence, string? year)
        {
            var path = Path.Combine(_environment.ContentRootPath, "Content", "rankings", file + ".yml");
            if (!System.IO.File.Exists(path)) return null;
            var root = new DeserializerBuilder().IgnoreUnmatchedProperties().Build()
                .Deserialize<Dictionary<string, object?>>(System.IO.File.ReadAllText(path));
            if (root?.GetValueOrDefault("table") is not Dictionary<object, object> table
                || table.GetValueOrDefault("rows") is not List<object> rows) return null;
            var key = table.GetValueOrDefault("metric_default")?.ToString();
            if (string.IsNullOrWhiteSpace(key)) return null;
            var fmt = (table.GetValueOrDefault("column_formats") as Dictionary<object, object>)?.GetValueOrDefault(key)?.ToString();
            var us = CultureInfo.GetCultureInfo("en-US");
            string Format(double v) => fmt switch
            {
                "0.0" or "N1" => v.ToString("0.0", us),
                "0.00" or "N2" => v.ToString("0.00", us),
                _ => v % 1 == 0 ? v.ToString("#,##0", us) : v.ToString("#,##0.#", us)
            };
            var data = rows.OfType<Dictionary<object, object>>()
                .Select(r => new
                {
                    State = r.GetValueOrDefault("state")?.ToString() ?? "",
                    Rank = int.TryParse(r.GetValueOrDefault("rank")?.ToString(), out var rk) ? rk : int.MaxValue,
                    Value = double.TryParse(Convert.ToString(r.GetValueOrDefault(key), CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : (double?)null
                })
                .Where(r => r.Value.HasValue && r.State.Length > 0 && r.State != "District of Columbia")
                .OrderBy(r => r.Rank)
                .ToList();
            if (data.Count < 10) return null;
            var max = data[0].Value!.Value;
            if (max <= 0) return null;
            var low = data[^1];
            return new HomeFact
            {
                Value = Format(max),
                Sentence = string.Format(sentence, data[0].State),
                Top = data.Take(3).Select(r => new HomeFactRow { State = r.State, Value = Format(r.Value!.Value), Percent = Math.Round(r.Value!.Value / max * 100, 1) }).ToList(),
                Year = year,
                LowestState = low.State,
                LowestValue = Format(low.Value!.Value),
                ZeroStates = data.Count(r => r.Value == 0),
                Url = $"/rankings/{file}"
            };
        }

        // Three collections for the blue band: the most-clicked collections in Search Console (2026-12-16)
        // that have a real photo/map cover. Title = page H1, line = first sentence of the meta description.
        private static readonly string[] HomeCollectionFiles =
        {
            "flags/states-with-stars-on-the-flag",
            "flags/states-with-animals-on-the-flag",
            "capitals/state-capitals-named-after-presidents"
        };

        private List<HomeCollectionCard> BuildCollections()
        {
            var list = new List<HomeCollectionCard>();
            foreach (var file in HomeCollectionFiles)
            {
                try
                {
                    var path = Path.Combine(_environment.ContentRootPath, "Content", "collections", file + ".yml");
                    if (!System.IO.File.Exists(path)) continue;
                    var yaml = System.IO.File.ReadAllText(path);
                    string? Field(string pattern)
                    {
                        var m = System.Text.RegularExpressions.Regex.Match(yaml, pattern, System.Text.RegularExpressions.RegexOptions.Multiline);
                        return m.Success ? m.Groups[1].Value.Trim().Trim('"', '\'') : null;
                    }
                    var title = Field(@"^  h1:\s*(.+?)\s*$");
                    var desc = Field(@"^  description:\s*(.+?)\s*$");
                    var image = Field(@"^hero_image:\s*(.+?)\s*$");
                    var alt = Field(@"^hero_image_alt:\s*(.+?)\s*$") ?? "";
                    if (title == null || image == null
                        || !System.IO.File.Exists(Path.Combine(_environment.WebRootPath, image.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)))) continue;
                    var line = desc ?? "";
                    var dot = line.IndexOf(". ", StringComparison.Ordinal);
                    if (dot > 0) line = line[..(dot + 1)];
                    list.Add(new HomeCollectionCard { Title = title, Url = $"/collections/{file}", Text = line, ImageUrl = image, ImageAlt = alt });
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Home: collection {File} unreadable", file);
                }
            }
            return list;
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
