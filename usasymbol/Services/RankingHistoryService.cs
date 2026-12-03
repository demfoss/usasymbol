using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;
using USASymbol.Models.Content;

namespace USASymbol.Services;

/// <summary>Explicit, dated editorial snapshots, kept outside the live ranking catalog.</summary>
public sealed class RankingHistoryService
{
    private readonly string _root;
    private readonly PageContentService _reader;
    private static readonly Regex Segment = new("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant);

    public RankingHistoryService(IWebHostEnvironment env, IMemoryCache cache, ILogger<PageContentService> logger)
    {
        _root = Path.Combine(env.ContentRootPath, "Content", "ranking-history");
        _reader = new PageContentService(logger, env, _root, cache);
    }

    public IReadOnlyList<string> GetDates(string category, string slug)
    {
        if (!Segment.IsMatch(category) || !Segment.IsMatch(slug)) return Array.Empty<string>();
        var folder = Path.Combine(_root, category, slug);
        if (!Directory.Exists(folder)) return Array.Empty<string>();
        return Directory.EnumerateFiles(folder)
            .Where(p => Path.GetExtension(p) is ".yml" or ".yaml")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(d => IsDate(d))
            .Select(d => d!)
            .Distinct(StringComparer.Ordinal)
            .OrderByDescending(d => d, StringComparer.Ordinal).ToArray();
    }

    public async Task<PageContent?> GetContentAsync(string category, string slug, string date)
    {
        // Only load an enumerated snapshot: an unknown date never falls back to current data.
        if (!IsDate(date) || !GetDates(category, slug).Contains(date, StringComparer.Ordinal)) return null;
        return await _reader.GetContentAsync(Path.Combine(category, slug), date);
    }

    private static bool IsDate(string? date) => DateOnly.TryParseExact(date, "yyyy-MM-dd",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
