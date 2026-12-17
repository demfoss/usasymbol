using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using USASymbol.Models.Content;
using USASymbol.Models.ViewModels;
using USASymbol.Models.ViewModels.Wc;
using USASymbol.Models.ViewModels.WcRanking;

namespace Usasymbol.Helpers;

/// <summary>
/// Builds the White Cube ranking page model (Views/Rankings/Ranking.cshtml) from the ranking YAML and the
/// ViewData the controller already sets. Only presentation: no content is invented; every number comes from
/// the table, every sentence from the YAML or the existing takeaway builders.
/// </summary>
public static class WcRankingBuilder
{
    private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");
    private const string BaseUrl = "https://usasymbol.com";

    public static WcRankingPage Build(PageDetailViewModel model, ViewDataDictionary viewData)
    {
        var content = model.Content;
        var table = content.Table;
        var category = model.CategoryTitle;
        var page = new WcRankingPage
        {
            Model = model,
            H1 = string.IsNullOrWhiteSpace(content.Page?.H1) ? content.Slug : content.Page!.H1.Trim(),
            Lead = string.IsNullOrWhiteSpace(content.Seo?.Description) ? null : content.Seo!.Description.Trim(),
            CategoryTitle = category,
            CategoryHref = $"/rankings/{content.Category}",
        };

        var historyDate = viewData["RankingHistoryDate"] as string;
        page.HistoryQuery = string.IsNullOrEmpty(historyDate) ? "" : "?date=" + historyDate;
        var path = string.IsNullOrWhiteSpace(content.Url) ? $"/rankings/{content.Category}/{content.Slug}" : content.Url;
        page.CanonicalUrl = path.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? path : BaseUrl + path;
        page.CsvHref = $"/download/rankings/{content.Category}/{content.Slug}.csv{page.HistoryQuery}";

        // Breadcrumbs: Home / Rankings / Category / [sub-hub] / H1 (same links as before).
        page.Crumbs.Add(new WcCrumb("Home", "/"));
        page.Crumbs.Add(new WcCrumb("Rankings", "/rankings"));
        page.Crumbs.Add(new WcCrumb(category, page.CategoryHref));
        if (viewData["RankingSubHub"] is RankingChip subHub) page.Crumbs.Add(new WcCrumb(subHub.Label, subHub.Url));
        page.Crumbs.Add(new WcCrumb(page.H1));

        // Category is already in the breadcrumbs: the meta line keeps only Updated · Reviewed by · Cite.
        page.Meta = new WcMetaLine
        {
            Updated = content.DateModified,
        };

        // ---- Statuses (law / yes-no / category maps) ----
        Usasymbol.ViewModels.MapLegendGroup[]? legend = null;
        List<Usasymbol.ViewModels.StateMapEntry>? entries = null;
        string? legendTitle = null;
        if (content.Map != null && table?.Rows.Count > 0)
        {
            var map = content.Map;
            var result = string.IsNullOrWhiteSpace(map.MetricKey)
                ? ChoroplethBuilder.BuildFlat(table.Rows, map: map)
                : ChoroplethBuilder.Build(map, table.Rows,
                    table.Columns.FirstOrDefault(c => c.Key == map.MetricKey), table.Columns);
            legend = result.LegendGroups.ToArray();
            entries = result.Entries;
            legendTitle = result.LegendTitle;
            var numericMap = entries.Any(e => e.NumericValue.HasValue);
            if (!numericMap && !string.IsNullOrWhiteSpace(map.MetricKey))
            {
                var cats = legend.Where(g => !g.IsNoData).Select(g => (g.Label, g.StateCodes.Count)).ToList();
                page.Statuses = WcStatusPalette.Build(cats, map.ColorMap.Count > 0 ? map.ColorMap : null);
                if (page.Statuses != null)
                {
                    page.StatusKey = map.MetricKey;
                    // Chip counts = table rows, so "All states · 50" and each chip match what the table shows.
                    page.Statuses = page.Statuses.Select(s => s with
                    {
                        Count = table.Rows.Count(r => string.Equals(r.GetString(map.MetricKey).Trim(), s.Label, StringComparison.OrdinalIgnoreCase))
                    }).ToList();
                    page.StatusTotal = table.Rows.Count(r => page.StatusFor(r.GetString(map.MetricKey)) != null);
                }
            }
        }

        // ---- Kind ----
        page.Ranking = RankingPresentation.Create(table);
        page.Kind = page.Ranking != null ? WcRankKind.Numeric : page.Statuses != null ? WcRankKind.Status : WcRankKind.Text;
        if (page.Ranking != null)
        {
            var key = page.Ranking.Insights.MetricKey;
            page.OrderedList = key is "order" or "rank" or "position" || page.Ranking.Insights.MetricColumn.Label.Trim() == "#";
        }

        if (string.Equals(content.Category, "law", StringComparison.OrdinalIgnoreCase)
            || (page.Kind == WcRankKind.Status && Regex.IsMatch(content.Page?.H1 ?? "", @"\blaws?\b|legal", RegexOptions.IgnoreCase)))
            page.Disclaimer = "General information, not legal advice. Laws change, so check the current statute.";

        // ---- Stats + takeaways ----
        if (page.Kind == WcRankKind.Numeric)
        {
            page.Takeaways = page.OrderedList ? null : RankingTakeawaysBuilder.Build(model);
            BuildStats(page, content, table!);
        }
        BuildBullets(page, content);

        // ---- Map ----
        page.Palette = WcMapPalette.For(content.Map, content.Category);
        if (content.Map != null)
            page.Map = BuildMap(page, content, legend, entries, legendTitle, viewData);

        // ---- Related links (sidebar + end rail + YAML related, de-duplicated, all kept) ----
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { path };
        void AddTile(string title, string url, string? sub = null)
        {
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(title)) return;
            var key = url.Split('?', '#')[0].TrimEnd('/');
            if (!seen.Add(key)) return;
            page.Related.Add(new WcLinkTile(title.Trim(), url, sub));
        }
        if (viewData["RelatedRankings"] is LatestContentRailViewModel side)
        {
            if (!string.IsNullOrWhiteSpace(side.Title)) page.RelatedHeading = side.Title;
            foreach (var i in side.Items) AddTile(i.Title, i.Url);
        }
        if (viewData["InlineMore"] is InlineMoreViewModel inline && inline.Items.Count == 2)
            page.InlineMore = inline;
        if (viewData["LatestContentRail"] is LatestContentRailViewModel rail)
            foreach (var i in rail.Items) AddTile(i.Title, i.Url);
        foreach (var r in content.Related ?? new List<PageRelated>())
            AddTile(r.Title, r.Url);
        page.Related.Add(new WcLinkTile($"All {category.ToLowerInvariant()} rankings", page.CategoryHref, null, null, true));
        if (viewData["RankingChips"] is IEnumerable<RankingChip> chips) page.Topics = chips.ToList();

        // ---- FAQ + cite ----
        if (model.HasFaq)
            page.Faq = new WcFaq
            {
                Title = "Quick answers",
                HeadingId = "faq",
                Items = content.Faq.Where(f => !string.IsNullOrWhiteSpace(f.Question))
                    .Select(f => new WcFaqItem(f.Question, f.Answer)).ToList()
            };
        var source = model.VisibleSources.FirstOrDefault();
        page.Cite = new WcCite
        {
            Title = page.H1,
            Url = page.CanonicalUrl + page.HistoryQuery,
            Updated = content.DateModified,
            OriginalData = source?.Name,
            OriginalDataUrl = string.IsNullOrWhiteSpace(source?.Url) ? null : source!.Url,
            MethodHref = model.HasSources || !string.IsNullOrWhiteSpace(content.Page?.Methodology) ? "#sources" : "/editorial-policy",
        };
        return page;
    }

    // ------------------------------------------------------------------------------------------------
    private static void BuildStats(WcRankingPage page, PageContent content, PageTable table)
    {
        var ranking = page.Ranking!;
        var insights = ranking.Insights;
        var column = insights.MetricColumn;
        var ordered = ranking.Ordered;
        if (ordered.Count == 0) return;

        if (page.OrderedList)
        {
            var first = ordered[0];
            var last = ordered[^1];
            page.Stats.Add(new WcRankStat("First", first.State, "#" + first.DisplayValue, true));
            page.Stats.Add(new WcRankStat("Last", last.State, "#" + last.DisplayValue));
            return;
        }

        var year = IsYearMetric(content, column, ordered.Select(p => p.Value));
        string Show(double v) => year ? v.ToString("0", En) : Display(v, column, ordered);
        var values = ordered.Select(p => p.Value).OrderBy(v => v).ToList();
        var q1 = Quantile(values, .25);
        var q3 = Quantile(values, .75);
        if (values.All(v => v == Math.Truncate(v))) { q1 = Math.Floor(q1); q3 = Math.Ceiling(q3); }

        RankingNumericPoint High = insights.Highest, Low = insights.Lowest;
        var highTie = ordered.Count(p => p.Value == High.Value);
        var lowTie = ordered.Count(p => p.Value == Low.Value);
        string Who(RankingNumericPoint p, int ties) => ties > 1 ? $"{p.State} + {ties - 1} more" : p.State;

        var highTile = new WcRankStat(year ? "Latest" : "Highest", Show(High.Value), Who(High, highTie), !ranking.Ascending);
        var lowTile = new WcRankStat(year ? "Earliest" : "Lowest", Show(Low.Value), Who(Low, lowTie), ranking.Ascending);
        var wholeData = values.All(v => v == Math.Truncate(v));
        var typical = new WcRankStat("Typical state", Show(wholeData ? Math.Round(insights.Median, MidpointRounding.AwayFromZero) : insights.Median),
            q1 == q3 ? null : $"Half of states: {Show(q1)}–{Show(q3)}");

        if (ranking.Ascending) { page.Stats.Add(lowTile); page.Stats.Add(typical); page.Stats.Add(highTile); }
        else { page.Stats.Add(highTile); page.Stats.Add(typical); page.Stats.Add(lowTile); }

        var national = NationalReferenceResolver.Resolve(table, insights);
        if (national != null)
            page.Stats.Add(new WcRankStat(national.IsOfficial ? "U.S. overall" : "U.S. estimate", national.Display, null));
    }

    private static void BuildBullets(WcRankingPage page, PageContent content)
    {
        foreach (var q in content.Page?.QuickAnswer ?? new List<string>())
            if (!string.IsNullOrWhiteSpace(q)) page.Bullets.Add(new WcRankBullet(q.Trim()));

        var t = page.Takeaways;
        if (t == null) return;
        // The builder's summary names the leader again; keep only the "typical state / half of states" part
        // when the editor already wrote the leader into the quick answer.
        var summary = t.Summary;
        if (page.Bullets.Count > 0)
        {
            var idx = summary.IndexOf("A typical state", StringComparison.Ordinal);
            if (idx > 0) summary = summary[idx..];
        }
        if (!string.IsNullOrWhiteSpace(summary)) page.Bullets.Add(new WcRankBullet(summary));
        foreach (var f in t.Facts)
            page.Bullets.Add(new WcRankBullet(f.Text, f.States.Count > 0 ? f.States.Select(s => (s.Name, s.Slug)).ToList() : null));
    }

    private static WcRankMap BuildMap(WcRankingPage page, PageContent content,
        Usasymbol.ViewModels.MapLegendGroup[]? legend, List<Usasymbol.ViewModels.StateMapEntry>? entries,
        string? legendTitle, ViewDataDictionary viewData)
    {
        var map = content.Map!;
        var title = string.IsNullOrWhiteSpace(map.Title) ? page.H1 : map.Title.Trim();
        if (!title.Contains("map", StringComparison.OrdinalIgnoreCase)) title += " map";
        var m = new WcRankMap
        {
            Title = title,
            TableHref = "#" + page.TableAnchor,
            Embed = true,
            PngHref = viewData["MapSharePngPath"] as string ?? viewData["MapPngPath"] as string,
            PngFileName = content.Slug + "-map.png",
            SourceLine = page.Model.VisibleSources.FirstOrDefault()?.Name,
        };

        if (entries == null || legend == null || entries.Count == 0)
        {
            m.ImageUrl = string.IsNullOrWhiteSpace(map.Image) ? null : map.Image;
            m.ImageAlt = string.IsNullOrWhiteSpace(map.ImageAlt) ? title : map.ImageAlt;
            m.Caption = map.Caption;
            m.Embed = page.Model.HasRows;
            return m;
        }

        var hasDc = entries.Any(e => string.Equals(e.PostalCode, "DC", StringComparison.OrdinalIgnoreCase)
            && !Usasymbol.Helpers.MapLegendBuilder.IsMissing(e.DisplayValue) && e.DisplayValue != "No data");
        var notes = new List<string>();
        if (!string.IsNullOrWhiteSpace(map.Caption)) notes.Add(map.Caption.Trim());
        if (!hasDc) notes.Add("Washington, D.C. is not ranked.");
        m.Caption = string.Join(" ", notes);

        var real = legend.Where(g => !g.IsNoData).ToList();
        var noData = legend.FirstOrDefault(g => g.IsNoData);
        var displayByCode = entries.GroupBy(e => e.PostalCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key.ToUpperInvariant(), g => g.First().DisplayValue, StringComparer.OrdinalIgnoreCase);

        // "Percent Change, %" reads as a typo: show the unit in brackets.
        if (legendTitle != null) legendTitle = System.Text.RegularExpressions.Regex.Replace(legendTitle.Trim(), @",\s*([%$])$", " ($1)");
        // Legend title is often a bare unit ("people", "%"): keep only titles that read as a phrase.
        legendTitle = string.IsNullOrWhiteSpace(legendTitle) || !legendTitle.Trim().Contains(' ')
            ? null
            : char.ToUpperInvariant(legendTitle.Trim()[0]) + legendTitle.Trim()[1..];

        if (page.Statuses != null && real.Count > 0 && entries.All(e => !e.NumericValue.HasValue))
        {
            m.StatusMode = true;
            foreach (var g in real)
            {
                var s = page.StatusFor(g.Label);
                if (s == null) continue;
                var index = m.Groups.Count;
                m.Groups.Add(new WcRankMapGroup(s.Label, null, s.Count > 0 ? s.Count : g.StateCodes.Count, s.Variant, s.Icon, s.Value));
                foreach (var code in g.StateCodes)
                    if (!m.Values.ContainsKey(code))
                        m.Values[code.ToUpperInvariant()] = new WcRankMapValue(index, s.Label);
            }
            // Legend order follows the status order (none last).
            var order = page.Statuses.Select(s => s.Value).ToList();
            var sorted = m.Groups.Select((g, i) => (g, i)).OrderBy(x => order.IndexOf(x.g.Value ?? "")).ToList();
            var remap = sorted.Select((x, newIndex) => (x.i, newIndex)).ToDictionary(x => x.i, x => x.newIndex);
            m.Groups = sorted.Select(x => x.g).ToList();
            foreach (var code in m.Values.Keys.ToList())
                m.Values[code] = m.Values[code] with { Group = remap[m.Values[code].Group] };
            m.Subtitle = "Pick a status to highlight it.";
        }
        else if (real.Count > 5 || real.Count == 0)
        {
            // Names (candy, TV show...): one fill for every state with data; the table carries the names.
            m.Flat = true;
            foreach (var e in entries)
            {
                var missing = !e.NumericValue.HasValue && (Usasymbol.Helpers.MapLegendBuilder.IsMissing(e.DisplayValue) || e.DisplayValue is "No data" or "No value");
                m.Values[e.PostalCode.ToUpperInvariant()] = new WcRankMapValue(missing ? -1 : 1, e.DisplayValue);
            }
            m.Subtitle = string.IsNullOrWhiteSpace(legendTitle) ? null : legendTitle;
        }
        else if (WcMapPalette.DarkFirstStep(page.Palette)
                 && entries.Any(e => e.NumericValue < 0) && entries.Any(e => e.NumericValue > 0))
        {
            // Diverging YAML scheme (red-green) on data that crosses zero: colour by sign, so every red state
            // really went down and every green one went up (the legend bins above ignore zero).
            var neg = entries.Where(e => e.NumericValue < 0).OrderBy(e => e.NumericValue).ToList();
            var pos = entries.Where(e => e.NumericValue > 0).OrderBy(e => e.NumericValue).ToList();
            var zero = entries.Where(e => e.NumericValue == 0).ToList();
            var sets = new List<(string Label, List<Usasymbol.ViewModels.StateMapEntry> Members, string Variant)>();
            if (neg.Count >= 6) { sets.Add(("Strongest decline", neg.Take(neg.Count / 2).ToList(), "0")); sets.Add(("Decline", neg.Skip(neg.Count / 2).ToList(), "1")); }
            else sets.Add(("Below zero", neg, "0"));
            if (zero.Count > 0) sets.Add(("Zero", zero, "2"));
            if (pos.Count >= 6) { sets.Add(("Increase", pos.Take(pos.Count / 2).ToList(), "3")); sets.Add(("Strongest increase", pos.Skip(pos.Count / 2).ToList(), "4")); }
            else sets.Add(("Above zero", pos, "4"));
            foreach (var (label, members, variant) in sets)
            {
                var index = m.Groups.Count;
                var lo = displayByCode.GetValueOrDefault(members[0].PostalCode, "");
                var hi = displayByCode.GetValueOrDefault(members[^1].PostalCode, "");
                m.Groups.Add(new WcRankMapGroup(label, lo == hi ? lo : $"{lo} to {hi}", members.Count, variant, null, null));
                foreach (var e in members)
                    m.Values[e.PostalCode.ToUpperInvariant()] = new WcRankMapValue(index, displayByCode.GetValueOrDefault(e.PostalCode, ""));
            }
            m.Subtitle = (string.IsNullOrWhiteSpace(legendTitle) ? "" : legendTitle.TrimEnd('.') + ". ") + "Red is below zero, green above. Pick a group to highlight it.";
        }
        else
        {
            var rankOnly = string.Equals(map.MetricKey, "rank", StringComparison.OrdinalIgnoreCase) || map.ValueType == "rank_only";
            for (var i = 0; i < real.Count; i++)
            {
                var g = real[i];
                var bin = real.Count == 1 ? 2 : (int)Math.Round(i * 4d / (real.Count - 1));
                if (rankOnly) bin = 4 - bin;
                var label = string.IsNullOrWhiteSpace(g.Label) ? g.Range : g.Label;
                var range = string.IsNullOrWhiteSpace(g.Label) || g.Range == g.Label ? null : g.Range;
                m.Groups.Add(new WcRankMapGroup(label, range, g.StateCodes.Count, bin.ToString(CultureInfo.InvariantCulture), null, null));
                foreach (var code in g.StateCodes)
                    m.Values[code.ToUpperInvariant()] = new WcRankMapValue(i, displayByCode.GetValueOrDefault(code, ""));
            }
            m.Subtitle = (string.IsNullOrWhiteSpace(legendTitle) ? "" : legendTitle.TrimEnd('.') + ". ") + "Pick a group to highlight it.";
        }

        if (noData != null && !m.Flat)
        {
            var idx = m.Groups.Count;
            var dataStates = noData.StateCodes.Where(c => !string.Equals(c, "DC", StringComparison.OrdinalIgnoreCase)).ToList();
            if (dataStates.Count > 0)
            {
                m.Groups.Add(new WcRankMapGroup("No data", null, dataStates.Count, "nodata", null, "no-data"));
                foreach (var code in noData.StateCodes)
                    m.Values[code.ToUpperInvariant()] = new WcRankMapValue(idx, "n/a");
            }
        }

        // One-sentence text alternative: where it is high and where it is low.
        if (page.Ranking != null && !page.OrderedList)
        {
            var o = page.Ranking.Ordered;
            m.AriaLabel = $"Map of {page.H1.ToLowerInvariant()}. {(page.Ranking.Ascending ? "Lowest" : "Highest")} in {o[0].State}, {(page.Ranking.Ascending ? "highest" : "lowest")} in {o[^1].State}. The table lists every state.";
        }
        else
        {
            m.AriaLabel = $"Map of {page.H1.ToLowerInvariant()}; the table lists every state.";
        }
        return m;
    }

    // ------------------------------------------------------------------------------------------------
    public static bool IsYearMetric(PageContent content, TableColumn column, IEnumerable<double> values) =>
        (content.Map?.ValueType == "year" || Regex.IsMatch(column.Key + " " + column.Label, @"\byear\b|founded|established|built|admitted", RegexOptions.IgnoreCase))
        && values.All(v => v is >= 1000 and <= 2200 && v == Math.Truncate(v));

    /// <summary>Formats a metric value the way the table shows it ($ and % kept when the raw data has them).</summary>
    public static string Display(double value, TableColumn column, IEnumerable<RankingNumericPoint> sample)
    {
        var raws = sample.Take(10).Select(p => p.Row.GetString(column.Key)).ToList();
        var format = column.Format ?? "N2";
        if (format == "N0" && value != Math.Truncate(value)) format = "N1";
        string text;
        try { text = value.ToString(format, En); } catch (FormatException) { text = value.ToString("N2", En); }
        if (format == "N2" && column.Format == null)
        {
            // No explicit format: avoid "12.00" for whole numbers.
            text = value == Math.Truncate(value) ? value.ToString("N0", En) : value.ToString("#,0.##", En);
        }
        if (raws.Any(r => r.Contains('$')) && !text.Contains('$')) text = "$" + text;
        if (raws.Any(r => r.Contains('%')) && !text.Contains('%')) text += "%";
        return text;
    }

    private static double Quantile(IReadOnlyList<double> values, double fraction)
    {
        var index = (values.Count - 1) * fraction;
        var lower = (int)Math.Floor(index);
        var upper = (int)Math.Ceiling(index);
        return values[lower] + (values[upper] - values[lower]) * (index - lower);
    }

    /// <summary>Rank labels by row: always the sequential position 1…N (owner rule: never "T-4" tie notation).
    /// Equal values keep the data order of RankingPresentation.Ordered.</summary>
    public static Dictionary<TableRow, string> RankLabels(RankingPresentation ranking)
    {
        var labels = new Dictionary<TableRow, string>();
        var ordered = ranking.Ordered;
        for (var i = 0; i < ordered.Count; i++)
            labels[ordered[i].Row] = (i + 1).ToString(CultureInfo.InvariantCulture);
        return labels;
    }
}
