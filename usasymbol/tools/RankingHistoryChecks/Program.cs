using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using USASymbol.Services;

var root = Directory.GetCurrentDirectory();
using var cache = new MemoryCache(new MemoryCacheOptions());
var env = new CheckEnvironment { ContentRootPath = root };
var logger = NullLogger<PageContentService>.Instance;
var history = new RankingHistoryService(env, cache, logger);
var current = new RankingsContentService(logger, env, cache);
var checks = 0;
void Check(bool condition, string message)
{
    checks++;
    if (!condition) throw new InvalidOperationException(message);
}

var pages = new[] { "governor-races-2026-by-state", "senate-seats-up-in-2026-by-state",
    "trifecta-states-by-party-control", "red-and-blue-states", "senate-classes-by-state",
    "midterm-turnout-by-state", "voter-turnout-by-state" };
foreach (var slug in pages)
{
    var dates = history.GetDates("government", slug);
    Check(dates.Count == 1, $"Original dated snapshot: {slug}");
    var saved = await history.GetContentAsync("government", slug, dates[0]);
    var live = await current.GetContentAsync("government", slug);
    Check(saved?.Table?.Rows.Count > 0 && live?.Table?.Rows.Count > 0, $"Both versions load: {slug}");
    Check(saved!.DateModified?.ToString("yyyy-MM-dd") == dates[0], $"Snapshot date retained: {slug}");
    Check(live!.DateModified?.ToString("yyyy-MM-dd") == "2026-11-29", $"Current date retained: {slug}");
    Check(saved.Slug == live.Slug && saved.Url == live.Url, $"Stable page identity: {slug}");
    Check(!ReferenceEquals(saved, live), $"Separate cache entries: {slug}");
    Check(await history.GetContentAsync("government", slug, "1900-01-01") == null, "Unknown dates do not fall back");
}
foreach (var invalid in new[] { "../2026-10-10", "2026-02-30", "2026", "2026-10-10.yml", "2026-10-10/../../x" })
    Check(await history.GetContentAsync("government", pages[0], invalid) == null, "Reject invalid date: " + invalid);
Check(history.GetDates("..", pages[0]).Count == 0, "Reject category traversal");
Check(history.GetDates("government", "../government").Count == 0, "Reject slug traversal");
Check(history.GetDates("government", "electoral-votes-by-state").Count == 0, "No invented history");

foreach (var (slug, count, democrats, flips) in new[] { (pages[0], 36, 24, 6), (pages[1], 35, 22, 9) })
{
    var live = (await current.GetContentAsync("government", slug))!;
    var saved = (await history.GetContentAsync("government", slug, history.GetDates("government", slug)[0]))!;
    Check(live.Table!.Rows.Count == count, "Full race coverage");
    Check(live.Table.Rows.Count(r => r.GetString("winning_party") == "Democratic") == democrats, "Party total");
    Check(live.Table.Rows.Count(r => r.GetNumber("result_code") == 2) == flips, "Party changes");
    Check(saved.Table!.Rows.All(r => !r.Has("winner")), "Historical table remains before election");
    Check(live.Table.Rows.All(r => !string.IsNullOrWhiteSpace(r.GetString("winner"))), "Every race has a winner");
}
var trifectas = (await current.GetContentAsync("government", pages[2]))!;
Check(trifectas.Table!.Rows.Count == 50, "All fifty states in incoming control");
Check(trifectas.Table.Rows.Count(r => r.GetNumber("code") == 1) == 22, "22 incoming Democratic trifectas");
Check(trifectas.Table.Rows.Count(r => r.GetNumber("code") == 3) == 18, "18 incoming Republican trifectas");
Check(trifectas.Table.Rows.All(r => r.Has("before_control")), "Pre-election control retained");
var classes = (await current.GetContentAsync("government", pages[4]))!;
Check(classes.Table!.Rows.All(r => !r.GetString("next_election_years").Contains("2026")), "Next Senate cycle rolled forward");
Console.WriteLine($"PASS: {checks} history and political content checks.");

sealed class CheckEnvironment : IWebHostEnvironment
{
    public string ApplicationName { get; set; } = "RankingHistoryChecks";
    public string EnvironmentName { get; set; } = "Development";
    public string ContentRootPath { get; set; } = "";
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    public string WebRootPath { get; set; } = "";
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
}
