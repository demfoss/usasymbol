using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Usasymbol.Helpers;
using USASymbol.Models.Content;
using USASymbol.Models.ViewModels;
using USASymbol.Options;
using USASymbol.Services;
using USASymbol.Services.Images;

var root = new DirectoryInfo(AppContext.BaseDirectory);
while (root != null && !File.Exists(Path.Combine(root.FullName, "usasymbol.csproj"))) root = root.Parent;
if (root == null) throw new InvalidOperationException("Run from a checkout of usasymbol.");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    ApplicationName = typeof(PageContentService).Assembly.GetName().Name,
    ContentRootPath = root.FullName,
    WebRootPath = Path.Combine(root.FullName, "wwwroot"),
    EnvironmentName = "Development"
});
builder.Logging.ClearProviders();
builder.Services.AddControllersWithViews().AddApplicationPart(typeof(PageContentService).Assembly);
builder.Services.AddSingleton<IImagePathNormalizer, ImagePathNormalizer>();
builder.Services.AddSingleton(Options.Create(new BunnyOptions()));
builder.Services.AddSingleton<IImageUrlService, ImageUrlService>();
await using var app = builder.Build();
using var cache = new MemoryCache(new MemoryCacheOptions());
var service = new RankingsContentService(NullLogger<PageContentService>.Instance, builder.Environment, cache);
var checks = 0;
void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException(description);
    checks++;
}
bool Near(double actual, double expected) => Math.Abs(actual - expected) < .000001;

var area = await service.GetContentAsync("geography", "area-codes-by-state")
    ?? throw new InvalidOperationException("Area codes fixture could not be loaded.");
var ranking = RankingPresentation.Create(area.Table)!;
var extremes = new RankingExtremesPresentation(area, ranking, true, true);
Check(ranking.Ordered.Count == 50, "Real fixture contains all 50 states.");
Check(area.Table!.Columns.Single(c => c.Key == "area_codes").Type == "text", "Code lists must remain wrappable text.");
Check(extremes.Bottom!.Grouped && extremes.Bottom.Rows.Count == 11, "The lowest group includes all 11 tied states.");
Check(extremes.Bottom.Groups.Single().Heading == "States with just 1 area code (11)", "The tied group has a meaningful unit and count.");
Check(extremes.Bottom.Rows[0].State == "Alaska" && extremes.Bottom.Rows[^1].State == "Wyoming", "Ties run alphabetically, including in the bottom list.");
Check(extremes.Top!.Grouped && extremes.Top.Rows.Count == 12, "The four states tied at rank 9 are not cut at ten.");
Check(extremes.Top.Rows.Count(p => p.Value == 10) == 4, "The complete top boundary group is shown.");
Check(Near(extremes.Bar(1).Width, 100d / 41) && Near(extremes.Bar(41).Width, 100), "Both sides share a zero-to-41 scale.");
var alaska = ranking.Ordered.Single(p => p.State == "Alaska");
Check(ranking.For(alaska.Row)!.Label == "40" && ranking.For(alaska.Row)!.TieCount == 11, "Sequential position preserves equal-value group size.");
Check(ranking.For(alaska.Row)!.Tooltip == "Ranked #40 of 50 states.", "The tooltip uses the sequential position.");
var takeaways = RankingTakeawaysBuilder.Build(new PageDetailViewModel { Content = area })!;
Check(takeaways.Options.Single(p => p.Slug == "alaska").Context == ranking.For(alaska.Row)!.Context,
    "The state picker and table share the same rank context.");
Check(takeaways.Options.Single(p => p.Slug == "alaska").RankLabel == "40", "The picker shares the sequential position.");

var height = await service.GetContentAsync("demographics", "average-height-by-state")
    ?? throw new InvalidOperationException("Height fixture could not be loaded.");
var heightRanking = RankingPresentation.Create(height.Table)!;
Check(heightRanking.Ordered[0].DisplayValue == "70.7", "Height leaders display tenths.");
Check(heightRanking.Ordered.Single(p => p.State == "Nebraska").DisplayValue == "70.6", "Nebraska displays tenths.");
Check(height.Table!.Columns.Single(c => c.Key == "avg_female_height_in").Format == "N1", "Women's heights also display tenths.");
Check(heightRanking.Ordered.Select(p => heightRanking.For(p.Row)!.Rank).SequenceEqual(Enumerable.Range(1, 50)), "Height positions have no duplicates or gaps.");
var heightHero = PageDataHeroBuilder.Build(new PageDetailViewModel { Content = height },
    "Rankings", "/rankings", "Demographics", "/rankings/demographics", "#ranking-table");
Check(heightHero.Items[0].Value == "70.7", "The hero shares the decimal height format.");

// Exercise the loader with numeric keys, inferred keys, missing values and explicit formats.
var parseTable = typeof(PageContentService).GetMethod("ParseTable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
PageTable PrecisionFixture(string key, string? format = null)
{
    var data = new Dictionary<object, object>
    {
        ["columns"] = new Dictionary<object, object> { [key] = key },
        ["rows"] = new List<object>
        {
            new Dictionary<object, object> { [key] = "7.25" },
            new Dictionary<object, object> { [key] = "8.5" },
            new Dictionary<object, object> { [key] = "—" }
        }
    };
    if (format != null) data["column_formats"] = new Dictionary<object, object> { [key] = format };
    return (PageTable)parseTable.Invoke(service, new object[] { data })!;
}
Check(PrecisionFixture("rate").Columns[0].Format == "N2", "Numeric columns retain fractions despite missing values.");
Check(PrecisionFixture("rate", "N1").Columns[0].Format == "N1", "Explicit precision remains authoritative.");

var auditedPages = 0;
var auditedTables = 0;
var decimalColumns = 0;
foreach (var file in Directory.EnumerateFiles(Path.Combine(root.FullName, "Content", "rankings"), "*.yml", SearchOption.AllDirectories))
{
    var category = new DirectoryInfo(Path.GetDirectoryName(file)!).Name;
    var page = await service.GetContentAsync(category, Path.GetFileNameWithoutExtension(file));
    Check(page != null, $"Ranking loads: {category}/{Path.GetFileNameWithoutExtension(file)}");
    auditedPages++;
    foreach (var table in page!.Tables)
    {
        auditedTables++;
        decimalColumns += table.Columns.Count(c => c.Type == "number" && c.Format != "N0" && c.Format != "0");
        var positions = RankingPresentation.Create(table);
        if (positions == null) continue;
        Check(positions.Ordered.Select(p => positions.For(p.Row)!.Rank).SequenceEqual(Enumerable.Range(1, positions.Ordered.Count)),
            $"Sequential positions: {page.Slug}/{table.Title}");
    }
}
Console.WriteLine($"Audited {auditedPages} ranking pages, {auditedTables} tables, {decimalColumns} numeric columns with fractional formats.");

PageContent Fixture(double[] values, string direction = "desc", string key = "value")
{
    var table = new PageTable
    {
        DefaultColumn = key, SortDefault = direction,
        Columns = new List<TableColumn> { new() { Key = key, Label = key, Type = "number", Format = "N1" } },
        Rows = values.Select((value, i) => new TableRow { Data = new Dictionary<string, object?>
        {
            [key] = value, ["state"] = ranking.Ordered[i].State, ["state_slug"] = ranking.Ordered[i].StateSlug
        } }).ToList()
    };
    return new PageContent { Tables = new List<PageTable> { table }, ExtremesMode = "both" };
}
RankingExtremesPresentation Present(PageContent content) => new(content, RankingPresentation.Create(content.Table)!, true, true);
var acrossFifth = Present(Fixture(new double[] { 20, 19, 18, 17, 10, 10, 10, 10, 10, 10, 10, 5, 4, 3, 2, 1 }));
Check(acrossFifth.Top!.Grouped && acrossFifth.Top.Rows.Count == 11, "A tie spanning fifth through eleventh place is complete.");
var equal = Present(Fixture(Enumerable.Repeat(1d, 14).ToArray()));
Check(equal.Top!.Rows.Count == 14 && equal.Bottom!.Rows.Count == 14, "All-equal fixtures never discard states.");
Check(equal.Ranking.Ordered.Select(p => equal.Ranking.For(p.Row)!.Rank).SequenceEqual(Enumerable.Range(1, 14)), "Equal values receive sequential positions.");
var zero = Present(Fixture(Enumerable.Repeat(0d, 14).ToArray()));
Check(Near(zero.Bar(0).Width, 0), "All-zero bars are empty, not full.");
var mixed = Present(Fixture(new double[] { -10, 0, 10, 20 }));
Check(Near(mixed.Bar(0).Width, 0) && Near(mixed.Bar(-10).Left, 0), "Negative values extend left of the shared zero baseline.");
var asc = Present(Fixture(new double[] { 8, 2, 2, 10, 1 }, "asc"));
Check(!asc.Top!.Highest && asc.Top.Rows[0].Value == 1 && asc.Bottom!.Rows[0].Value == 10, "Ascending rankings label both extremes correctly.");
Check(asc.Ranking.Ordered.Where(p => p.Value == 2).Select(p => p.State).SequenceEqual(
    asc.Ranking.Ordered.Where(p => p.Value == 2).Select(p => p.State).OrderBy(name => name, StringComparer.OrdinalIgnoreCase)),
    "Ascending ties also stay alphabetical.");
var twoValues = Present(Fixture(new double[] { 10, 10, 10, 10, 10, 1, 1, 1, 1, 1 }));
Check(twoValues.Top!.Grouped && twoValues.Bottom!.Grouped, "Fewer than three distinct values use grouped rendering.");
var unique = Present(Fixture(Enumerable.Range(1, 16).Select(i => (double)i).ToArray()));
Check(!unique.Top!.Grouped && !unique.Bottom!.Grouped, "Varied, untied data retains bar rows.");
var cancer = await service.GetContentAsync("health", "cancer-rate-by-state")
    ?? throw new InvalidOperationException("Cancer-rate fixture could not be loaded.");
var rates = Present(cancer);
Check(rates.Diverging && Near(rates.BaselinePercent, 50), "Rates use a shared mean baseline.");
Check(Near(rates.Bar(rates.Mean).Width, 0), "The mean has no deviation bar.");
Check(rates.Bar(rates.Ranking.Insights.Lowest.Value).Left < 50 && Near(rates.Bar(rates.Ranking.Insights.Highest.Value).Left, 50),
    "Rates extend below and above the mean in opposite directions.");
Check(rates.Tone(cancer.Table!, true) == "ranking-extreme-list--bad", "Higher harmful rates retain the worse-outcome tone.");
Check(!Present(Fixture(new double[] { 1, 2, 3 }, key: "corporate_tax")).Diverging, "Substring 'rate' inside another word does not select rate bars.");

async Task<string> Render(string path, object model)
{
    using var scope = app.Services.CreateScope();
    var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
    context.Request.Scheme = "http";
    context.Request.Host = new HostString("localhost");
    var action = new ActionContext(context, new Microsoft.AspNetCore.Routing.RouteData(), new ActionDescriptor());
    var engine = scope.ServiceProvider.GetRequiredService<ICompositeViewEngine>();
    var view = engine.GetView(null, path, false);
    if (!view.Success) throw new InvalidOperationException("View not found: " + path);
    using var writer = new StringWriter(CultureInfo.InvariantCulture);
    var data = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary()) { Model = model };
    var temp = new TempDataDictionary(context, scope.ServiceProvider.GetRequiredService<ITempDataProvider>());
    await view.View.RenderAsync(new ViewContext(action, view.View, data, temp, writer, new HtmlHelperOptions()));
    return writer.ToString();
}

var model = new PageDetailViewModel { Content = area };
var html = await Render("/Views/Rankings/_RankingExtremesBlock.cshtml", model);
Check(!html.Contains("T-") && html.Contains(">#40</span>"), "Extremes use sequential positions without tie prefixes.");
Check(html.Contains("width:2.439%"), "The rendered bottom group bar uses the global scale.");
var bottomHtml = html[(html.IndexOf("id=\"ranking-extremes-lowest\"", StringComparison.Ordinal))..];
Check(Regex.Matches(bottomHtml, "href=\"/states/").Count == 11, "The bottom group renders exactly 11 state links.");
var tableHtml = await Render("/Views/Shared/Components/Tables/_Table.cshtml", model.ToTableSection());
Check(!tableHtml.Contains("T-") && tableHtml.Contains("Ranked #50 of 50 states."), "The table renders sequential positions.");
Check(tableHtml.Contains("data-rank=\"40\""), "Machine-readable rank stays numeric for sorting.");
var cardsHtml = await Render("/Views/Shared/Components/Tables/_Cards.cshtml", model.ToTableSection());
Check(!cardsHtml.Contains("T-") && cardsHtml.Contains("Ranked #50 of 50 states."), "Cards share sequential table positions.");
var rateHtml = await Render("/Views/Rankings/_RankingExtremesBlock.cshtml", new PageDetailViewModel { Content = cancer });
Check(rateHtml.Contains("Each state has equal weight.") && rateHtml.Contains("ranking-extreme-row__track--diverging"),
    "Rate charts explain and render the state-mean baseline.");
var singleSide = new RankingExtremesPresentation(area, ranking, false, true);
Check(singleSide.Top == null && singleSide.Bottom!.Rows.Count == 11, "Bottom-only mode retains complete ties.");

// Standalone snapshots use the actual Razor partial and the CSS shipped to users.
var output = Path.Combine(root.FullName, "artifacts", "ranking-presentation-checks");
Directory.CreateDirectory(output);
string Document(string body) => "<!doctype html><html lang=\"en\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">"
    + $"<link rel=\"stylesheet\" href=\"{new Uri(Path.Combine(root.FullName, "wwwroot/css/main.css")).AbsoluteUri}\">"
    + $"<link rel=\"stylesheet\" href=\"{new Uri(Path.Combine(root.FullName, "wwwroot/css/ranking-extremes.css")).AbsoluteUri}\">"
    + "<style>body{background:white;padding:16px}.fixture{width:100%;min-width:0;max-width:720px;margin:auto}</style><main class=\"fixture\">"
    + body.Replace("src=\"/images/", $"src=\"{new Uri(Path.Combine(root.FullName, "wwwroot/images")).AbsoluteUri}/") + "</main></html>";
await File.WriteAllTextAsync(Path.Combine(output, "area-codes.html"), Document(html));
await File.WriteAllTextAsync(Path.Combine(output, "cancer-rate.html"), Document(rateHtml));
var heightHtml = await Render("/Views/Rankings/_RankingExtremesBlock.cshtml", new PageDetailViewModel { Content = height });
Check(heightHtml.Contains(">70.7</span>") && !heightHtml.Contains("T-"), "Height extremes render decimals and sequential positions.");
await File.WriteAllTextAsync(Path.Combine(output, "height.html"), Document(heightHtml));
Console.WriteLine($"Passed {checks} ranking presentation checks. Snapshots: {output}");
