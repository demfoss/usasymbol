namespace USASymbol.Helpers;

/// <summary>
/// White Cube catalog of the 42 state symbol list types (/symbols/{slug}): display name, group and
/// Font Awesome icon. Used by the symbols hub (Views/Symbol/Categories.cshtml) and the symbol list
/// template (Views/Listings/Detail.cshtml) so both show the same groups, names and icons.
/// </summary>
public static class WcSymbolTypes
{
    public sealed record Group(string Key, string Title, string Chip);

    public sealed record Type(string Slug, string Name, string Group, string Icon);

    public static readonly IReadOnlyList<Group> Groups = new[]
    {
        new Group("nature", "Nature & wildlife", "Nature"),
        new Group("earth", "Earth & geology", "Earth"),
        new Group("food", "Food & drink", "Food"),
        new Group("gov", "Government & history", "Government"),
    };

    // Order inside a group = mockup order (alphabetical by name).
    public static readonly IReadOnlyList<Type> All = new[]
    {
        new Type("amphibians", "State amphibians", "nature", "fa-solid fa-frog"),
        new Type("birds", "State birds", "nature", "fa-solid fa-dove"),
        new Type("butterflies", "State butterflies", "nature", "fa-solid fa-bug"),
        new Type("cats", "State cats", "nature", "fa-solid fa-cat"),
        new Type("dogs", "State dogs", "nature", "fa-solid fa-dog"),
        new Type("fish", "State fish", "nature", "fa-solid fa-fish"),
        new Type("flowers", "State flowers", "nature", "fa-solid fa-spa"),
        new Type("horses", "State horses", "nature", "fa-solid fa-horse"),
        new Type("insects", "State insects", "nature", "fa-solid fa-bug"),
        new Type("mammals", "State mammals", "nature", "fa-solid fa-paw"),
        new Type("marine-mammals", "State marine mammals", "nature", "fa-solid fa-water"),
        new Type("mushrooms", "State mushrooms", "nature", "fa-solid fa-seedling"),
        new Type("reptiles", "State reptiles", "nature", "fa-solid fa-staff-snake"),
        new Type("trees", "State trees", "nature", "fa-solid fa-tree"),

        new Type("dinosaurs", "State dinosaurs", "earth", "fa-solid fa-bone"),
        new Type("fossils", "State fossils", "earth", "fa-solid fa-bone"),
        new Type("gemstones", "State gemstones", "earth", "fa-solid fa-gem"),
        new Type("minerals", "State minerals", "earth", "fa-solid fa-cubes"),
        new Type("rocks", "State rocks & stones", "earth", "fa-solid fa-mountain"),
        new Type("soils", "State soils", "earth", "fa-solid fa-layer-group"),

        new Type("beverages", "State beverages", "food", "fa-solid fa-mug-saucer"),
        new Type("breads", "State breads", "food", "fa-solid fa-bread-slice"),
        new Type("cookies", "State cookies", "food", "fa-solid fa-cookie"),
        new Type("crops", "State crops & ingredients", "food", "fa-solid fa-wheat-awn"),
        new Type("desserts", "State desserts & sweets", "food", "fa-solid fa-ice-cream"),
        new Type("dishes", "State dishes & snacks", "food", "fa-solid fa-bowl-food"),
        new Type("fruits", "State fruits", "food", "fa-solid fa-apple-whole"),
        new Type("nuts", "State nuts", "food", "fa-solid fa-seedling"),
        new Type("pies", "State pies", "food", "fa-solid fa-chart-pie"),
        new Type("snacks", "State snacks", "food", "fa-solid fa-cookie-bite"),
        new Type("vegetables", "State vegetables", "food", "fa-solid fa-carrot"),

        new Type("coats-of-arms", "State coats of arms", "gov", "fa-solid fa-shield-halved"),
        new Type("colors", "State colors", "gov", "fa-solid fa-palette"),
        new Type("dances", "State dances", "gov", "fa-solid fa-shoe-prints"),
        new Type("firearms", "State firearms", "gov", "fa-solid fa-crosshairs"),
        new Type("flags", "State flags", "gov", "fa-solid fa-flag"),
        new Type("license-plate-slogans", "State license plate slogans", "gov", "fa-solid fa-car"),
        new Type("mottos", "State mottos", "gov", "fa-solid fa-quote-left"),
        new Type("nicknames", "State nicknames", "gov", "fa-solid fa-tag"),
        new Type("state-seals", "State seals", "gov", "fa-solid fa-stamp"),
        new Type("songs", "State songs", "gov", "fa-solid fa-music"),
        new Type("sports", "State sports", "gov", "fa-solid fa-baseball"),
    };

    private static readonly Dictionary<string, Type> BySlug =
        All.ToDictionary(t => t.Slug, StringComparer.OrdinalIgnoreCase);

    public static Type? Find(string? slug) =>
        !string.IsNullOrWhiteSpace(slug) && BySlug.TryGetValue(slug.Trim(), out var t) ? t : null;

    public static Group? GroupOf(string? slug)
    {
        var t = Find(slug);
        return t == null ? null : Groups.FirstOrDefault(g => g.Key == t.Group);
    }

    public static string Icon(string? slug) => Find(slug)?.Icon ?? "fa-solid fa-star";

    /// <summary>Postal code for a state slug ("new-york" → "NY", "district-of-columbia" → "DC").</summary>
    public static string? PostalCode(string? stateSlugOrName)
    {
        if (string.IsNullOrWhiteSpace(stateSlugOrName)) return null;
        var key = System.Text.RegularExpressions.Regex.Replace(stateSlugOrName.Trim().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        return SlugToCode.TryGetValue(key, out var code) ? code : null;
    }

    private static readonly Dictionary<string, string> SlugToCode = BuildSlugToCode();

    private static Dictionary<string, string> BuildSlugToCode()
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in WcGeo.Names)
        {
            map[System.Text.RegularExpressions.Regex.Replace(kv.Value.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-')] = kv.Key;
        }
        map["district-of-columbia"] = "DC";
        map["washington-dc"] = "DC";
        return map;
    }

    /// <summary>State page slug for a postal code ("DC" → "district-of-columbia").</summary>
    public static string StateSlug(string code) =>
        code == "DC" ? "district-of-columbia"
        : System.Text.RegularExpressions.Regex.Replace(WcGeo.Names[code].ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
}
