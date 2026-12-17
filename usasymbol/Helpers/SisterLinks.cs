using System.Text.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace USASymbol.Helpers;

/// <summary>One contextual link to the sister site: page here (From path) -> page there (To path).</summary>
public sealed record SisterLink(string From, string To, string Kicker, string Title);

/// <summary>
/// Contextual links to the owner's sister site nationalsymbol.org, read from Content/data/sister-links.json
/// (rendered by Views/Shared/Wc/_WcSisterLink.cshtml). One link at most per page, only on mapped pages.
/// The file is re-read when it changes on disk. nationalsymbol.org is on the dofollow list in Extensions/LinkUrlExtensions.cs; the partial writes no rel, so the links stay followed.
/// </summary>
public static class SisterLinks
{
    private sealed class FileModel
    {
        public string Site { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public List<SisterLink> Links { get; set; } = new();
    }

    private static readonly object Gate = new();
    private static FileModel _data = new();
    private static Dictionary<string, SisterLink> _byPath = new(StringComparer.OrdinalIgnoreCase);
    private static DateTime _stamp = DateTime.MinValue;

    /// <summary>Name of the sister site ("National Symbol").</summary>
    public static string SiteName => _data.Site;

    /// <summary>The link for this request path, or null when the page is not mapped.</summary>
    public static SisterLink? For(string contentRoot, string? path)
    {
        Ensure(contentRoot);
        var key = Normalize(path);
        return key != null && _byPath.TryGetValue(key, out var l) ? l : null;
    }

    /// <summary>Absolute URL of the link target on the sister site.</summary>
    public static string Href(SisterLink link) => _data.BaseUrl.TrimEnd('/') + link.To;

    private static string? Normalize(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        var p = path.Trim();
        if (p.Length > 1) p = p.TrimEnd('/');
        return p.ToLowerInvariant();
    }

    private static void Ensure(string contentRoot)
    {
        var file = Path.Combine(contentRoot, "Content", "data", "sister-links.json");
        var stamp = File.Exists(file) ? File.GetLastWriteTimeUtc(file) : DateTime.MinValue;
        if (stamp == _stamp) return;
        lock (Gate)
        {
            if (stamp == _stamp) return;
            var data = new FileModel();
            try
            {
                if (stamp != DateTime.MinValue)
                    data = JsonSerializer.Deserialize<FileModel>(File.ReadAllText(file), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new FileModel();
            }
            catch (JsonException) { data = new FileModel(); }
            var map = new Dictionary<string, SisterLink>(StringComparer.OrdinalIgnoreCase);
            foreach (var l in data.Links)
            {
                var key = Normalize(l.From);
                if (key != null && !string.IsNullOrWhiteSpace(l.To) && l.To.StartsWith('/')) map[key] = l;
            }
            _data = data;
            _byPath = map;
            _stamp = stamp;
        }
    }
}
