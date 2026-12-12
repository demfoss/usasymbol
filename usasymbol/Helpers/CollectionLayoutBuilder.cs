using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using USASymbol.Models.Content;
using USASymbol.Services.Content;

namespace Usasymbol.Helpers
{
    /// <summary>One state on the collection tile map (2026-12 collection redesign).</summary>
    public sealed class CollectionMapEntry
    {
        public string Code { get; init; } = "";
        public string Name { get; init; } = "";
        public string Slug { get; init; } = "";
        /// <summary>Short label shown on the right of the panel (language, year, value).</summary>
        public string Tag { get; init; } = "";
        /// <summary>One line under the state name.</summary>
        public string Detail { get; init; } = "";
        /// <summary>Element id to jump to (law card); empty for table rows.</summary>
        public string Anchor { get; init; } = "";
    }

    /// <summary>One line of the "at a glance" table above a card list (laws, capitals).</summary>
    public sealed class CollectionSummaryRow
    {
        public string Name { get; init; } = "";
        public string Anchor { get; init; } = "";
        public string FactValue { get; init; } = "";
        public string Summary { get; init; } = "";
    }

    public sealed class CollectionLayout
    {
        public List<CollectionMapEntry> MapEntries { get; init; } = new();
        public string SummarySectionId { get; init; } = "";
        public string SummaryFactLabel { get; init; } = "";
        public List<CollectionSummaryRow> SummaryRows { get; init; } = new();
        public int CardCount { get; init; }
        public bool HasMap => MapEntries.Count >= 2;
    }

    /// <summary>
    /// Builds the tile map and the summary table for the collection template from data the
    /// page already has (table rows or law-card sections). Nothing is invented: a state is on
    /// the map only when a row or card names it.
    /// </summary>
    public static class CollectionLayoutBuilder
    {
        public static readonly string[][] TileGrid =
        {
            new[] { "AK", "", "", "", "", "", "", "", "", "", "ME" },
            new[] { "", "", "", "", "", "", "", "", "", "VT", "NH" },
            new[] { "WA", "ID", "MT", "ND", "MN", "WI", "IL", "MI", "NY", "RI", "MA" },
            new[] { "OR", "NV", "WY", "SD", "IA", "IN", "OH", "PA", "NJ", "CT", "" },
            new[] { "CA", "UT", "CO", "NE", "MO", "KY", "WV", "VA", "MD", "DE", "" },
            new[] { "", "AZ", "NM", "KS", "AR", "TN", "NC", "SC", "", "", "" },
            new[] { "", "", "OK", "LA", "MS", "AL", "GA", "", "", "", "" },
            new[] { "HI", "", "TX", "", "", "", "", "", "FL", "", "" }
        };

        private static readonly Dictionary<string, string> CodeByName = UsStatesReference.Names
            .ToDictionary(kv => kv.Value, kv => kv.Key, StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> SystemKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "state", "rank", "order", "custom_url", "symbol_url", "postal_code", "abbreviation", "image", "flag"
        };

        private static readonly Regex LeadingFact = new(@"^\*\*(?<label>[^*:\n]{1,30}):?\*\*:?\s*(?<value>[^.\n]{1,24})\.\s*", RegexOptions.CultureInvariant);
        private static readonly Regex LabelPrefix = new(@"^\s*\*\*[^*\n]{1,30}\*\*:?\s*", RegexOptions.CultureInvariant);
        private static readonly Regex SentenceEnd = new(@"(?<=[a-z0-9\)""”'][.!?])\s+(?=[A-Z""“])", RegexOptions.CultureInvariant);

        public static string? StateCodeFor(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            var t = text.Trim();
            if (CodeByName.TryGetValue(t, out var code)) return code;
            var comma = t.LastIndexOf(',');
            if (comma > 0 && CodeByName.TryGetValue(t[(comma + 1)..].Trim(), out code)) return code;
            return null;
        }

        public static string Slugify(string? value) =>
            string.IsNullOrWhiteSpace(value) ? "" : Regex.Replace(value.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');

        public static CollectionLayout Build(PageContent? content)
        {
            var map = new Dictionary<string, CollectionMapEntry>(StringComparer.OrdinalIgnoreCase);
            var table = content?.Table;

            if (table?.Rows?.Count > 0)
            {
                var hidden = new HashSet<string>(table.HiddenColumns ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
                var infoColumns = table.Columns
                    .Where(c => !SystemKeys.Contains(c.Key) && !c.Key.EndsWith("_slug", StringComparison.OrdinalIgnoreCase)
                                && !string.Equals(c.Type, "image", StringComparison.OrdinalIgnoreCase) && !hidden.Contains(c.Key))
                    .Take(2).ToList();
                var counts = table.Rows.GroupBy(r => StateCodeFor(r.GetString("state")) ?? "")
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

                foreach (var row in table.Rows)
                {
                    var code = StateCodeFor(row.GetString("state"));
                    if (code == null || map.ContainsKey(code)) continue;
                    var tag = infoColumns.Count > 0 ? Clean(row.GetString(infoColumns[0].Key)) : "";
                    var detail = "";
                    if (counts.GetValueOrDefault(code) > 1)
                        detail = $"{counts[code]} entries in this list";
                    else if (infoColumns.Count > 1)
                    {
                        var v = Clean(row.GetString(infoColumns[1].Key));
                        detail = v.Length is > 0 and < 30 ? $"{infoColumns[1].Label}: {v}" : v;
                    }
                    map[code] = Entry(code, tag, detail, "");
                }
            }

            var summaryRows = new List<CollectionSummaryRow>();
            var summaryId = "";
            var factLabel = "";
            var cardCount = 0;

            foreach (var section in content?.Sections ?? new List<PageSection>())
            {
                var cards = Cards(section).ToList();
                if (cards.Count == 0) continue;
                cardCount += cards.Count;

                // Summary only for the first real list (5+ cards) on pages without a data table.
                var buildSummary = table?.Rows?.Count is not > 0 && summaryRows.Count == 0 && cards.Count >= 5;
                var facts = cards.Select(c => LeadingFact.Match(c.Body.TrimStart())).ToList();
                var sharedLabel = facts.All(m => m.Success)
                    ? facts.Select(m => m.Groups["label"].Value.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1
                        ? facts[0].Groups["label"].Value.Trim() : ""
                    : "";
                if (sharedLabel.Equals("Law", StringComparison.OrdinalIgnoreCase)) sharedLabel = "";

                for (var i = 0; i < cards.Count; i++)
                {
                    var card = cards[i];
                    var anchor = $"{section.Id}-{Slugify(card.Title)}";
                    var body = card.Body.TrimStart();
                    var fact = sharedLabel.Length > 0 ? facts[i].Groups["value"].Value.Trim() : "";
                    if (fact.Length > 0) body = body[facts[i].Length..];
                    var summary = FirstSentence(body);

                    if (buildSummary)
                    {
                        summaryRows.Add(new CollectionSummaryRow { Name = card.Title, Anchor = anchor, FactValue = fact, Summary = summary });
                    }

                    var code = StateCodeFor(card.State) ?? StateCodeFor(card.Title);
                    if (code != null && !map.ContainsKey(code))
                        map[code] = Entry(code, fact, summary, anchor);
                }

                if (buildSummary)
                {
                    summaryId = section.Id;
                    factLabel = sharedLabel;
                }
            }

            return new CollectionLayout
            {
                MapEntries = map.Values.ToList(),
                SummaryRows = summaryRows,
                SummarySectionId = summaryId,
                SummaryFactLabel = factLabel,
                CardCount = cardCount
            };
        }

        private static CollectionMapEntry Entry(string code, string tag, string detail, string anchor)
        {
            var name = UsStatesReference.Names[code];
            return new CollectionMapEntry
            {
                Code = code, Name = name, Slug = UsStatesReference.SlugFor(name),
                Tag = tag, Detail = Truncate(detail, 150), Anchor = anchor
            };
        }

        private sealed record Card(string Title, string Body, string State);

        private static IEnumerable<Card> Cards(PageSection section)
        {
            var isList = string.Equals(section.Style, "law-cards", StringComparison.OrdinalIgnoreCase)
                         || section.Highlights?.Any() == true
                         || section.Subsections?.Any(s => !string.IsNullOrWhiteSpace(s.Status)) == true;
            if (!isList) yield break;
            foreach (var h in section.Highlights ?? new List<PageHighlight>())
                yield return new Card(h.Name, h.Description ?? "", h.State ?? "");
            foreach (var s in section.Subsections ?? new List<PageSubsection>())
                yield return new Card(s.Subtitle, s.Text ?? "", "");
        }

        /// <summary>First sentence of a card body, markdown labels and links removed.</summary>
        public static string FirstSentence(string? markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown)) return "";
            var firstBlock = Regex.Split(markdown.Replace("\r\n", "\n").Trim(), @"\n\s*\n")[0];
            var text = Clean(LabelPrefix.Replace(firstBlock, ""));
            var sentence = SentenceEnd.Split(text)[0];
            return Truncate(sentence, 160);
        }

        private static string Clean(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            var t = Regex.Replace(value, @"\[([^\]]+)\]\([^)]+\)", "$1");
            t = t.Replace("**", "").Replace("__", "");
            return Regex.Replace(t, @"\s+", " ").Trim();
        }

        private static string Truncate(string text, int max)
        {
            if (text.Length <= max) return text;
            var cut = text.LastIndexOf(' ', max - 1);
            return (cut > 40 ? text[..cut] : text[..(max - 1)]).TrimEnd(',', ';', ' ') + "…";
        }
    }
}
