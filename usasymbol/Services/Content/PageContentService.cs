using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using USASymbol.Models.Content;
using USASymbol.Models.ViewModels;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace USASymbol.Services
{




    public interface IPageContentService
    {
        Task<PageContent?> GetContentAsync(string category, string slug);
        Task<List<PageCategory>> GetAllCategoriesAsync();
    }






    public interface IRankingsContentService : IPageContentService { }


    public interface IListingsContentService : IPageContentService { }


    public interface ICollectionsContentService : IPageContentService { }





    public class PageContentService : IPageContentService
    {
        private readonly ILogger<PageContentService> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _contentBasePath;
        private readonly IMemoryCache _cache;

        private static readonly Regex MultiDash     = new(@"-+",   RegexOptions.Compiled);
        private static readonly Regex AnyWhitespace = new(@"\s+",  RegexOptions.Compiled);

        public PageContentService(ILogger<PageContentService> logger, IWebHostEnvironment env, string contentBasePath, IMemoryCache cache)
        {
            _logger          = logger;
            _env             = env;
            _contentBasePath = contentBasePath;
            _cache           = cache;
        }



        public async Task<PageContent?> GetContentAsync(string category, string slug)
        {
            var cacheKey = $"page-content:{_contentBasePath}:{category}:{slug}";
            if (_cache.TryGetValue(cacheKey, out PageContent? cached))
                return cached;

            try
            {
                var filePath = Path.Combine(_contentBasePath, category, $"{slug}.yml");
                if (!File.Exists(filePath))
                {
                    filePath = Path.Combine(_contentBasePath, category, $"{slug}.yaml");
                }

                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("Content file not found: {Path}", filePath);
                    return null;
                }

                var yaml = await File.ReadAllTextAsync(filePath);

                var deserializer = new DeserializerBuilder()
                    .WithNamingConvention(UnderscoredNamingConvention.Instance)
                    .IgnoreUnmatchedProperties()
                    .Build();

                var raw     = deserializer.Deserialize<Dictionary<string, object>>(yaml);
                var content = MapToPageContent(raw);
                content.LastModified = new FileInfo(filePath).LastWriteTime;

                // Cached so repeat visits to the same page skip disk I/O entirely;
                // the file watch invalidates the entry the moment the YAML is edited.
                var relativePath = Path.GetRelativePath(_env.ContentRootPath, filePath).Replace('\\', '/');
                var changeToken = _env.ContentRootFileProvider.Watch(relativePath);
                _cache.Set(cacheKey, content, new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10))
                    .AddExpirationToken(changeToken));

                return content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading content for {Category}/{Slug}", category, slug);
                return null;
            }
        }

        public async Task<List<PageCategory>> GetAllCategoriesAsync()
        {
            var categories = new List<PageCategory>();

            try
            {
                if (!Directory.Exists(_contentBasePath))
                {
                    _logger.LogWarning("Content directory not found: {Path}", _contentBasePath);
                    return categories;
                }

                foreach (var categoryDir in Directory.GetDirectories(_contentBasePath))
                {
                    var categoryName = Path.GetFileName(categoryDir);
                    var category     = new PageCategory
                    {
                        Id          = categoryName,
                        Title       = FormatCategoryTitle(categoryName),
                        Icon        = GetCategoryIcon(categoryName),
                        Description = GetCategoryDescription(categoryName),
                        Image       = GetCategoryImage(categoryName),
                    };

                    foreach (var file in Directory.GetFiles(categoryDir, "*.yml").Concat(Directory.GetFiles(categoryDir, "*.yaml")))
                    {
                        var content = await GetContentAsync(categoryName, Path.GetFileNameWithoutExtension(file));
                        if (content != null && !string.IsNullOrWhiteSpace(content.Url))
                        {
                            category.Items.Add(new PageCategoryItem
                            {
                                Title         = content.Page.H1,
                                Url           = content.Url,
                                Description   = content.Seo.Description,
                                Image         = content.HeroImage,
                                ImageAlt      = content.HeroImageAlt,
                                Subcategory   = content.Subcategory,
                                DatePublished = content.DatePublished,
                                DateModified  = content.DateModified,
                            });
                        }
                    }

                    if (category.Items.Any())
                        categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories from {Path}", _contentBasePath);
            }

            return categories;
        }



        private PageContent MapToPageContent(Dictionary<string, object> raw)
        {
            var content = new PageContent
            {
                Type          = Str(raw, "type"),
                Slug          = Str(raw, "slug"),
                Category      = Str(raw, "category"),
                Url           = Str(raw, "url"),
                HeroImage     = Str(raw, "hero_image"),
                HeroImageAlt  = Str(raw, "hero_image_alt"),
                HeroImageCaption = Str(raw, "hero_image_caption"),
                Author        = Str(raw, "author"),
                DatePublished = Date(raw, "date_published"),
                DateModified  = Date(raw, "date_modified"),
                DetailType    = Str(raw, "detail_type"),
                Subcategory   = Str(raw, "subcategory"),
                HeroVariant   = Str(raw, "hero_variant"),
            };


            if (raw.TryGetValue("seo", out var seoObj) && seoObj is Dictionary<object, object> seoD)
                content.Seo = new PageSeo { Title = Str(seoD, "title"), Description = Str(seoD, "description") };


            if (raw.TryGetValue("page", out var pageObj) && pageObj is Dictionary<object, object> pageD)
            {
                content.Page = new PageBody
                {
                    H1          = Str(pageD, "h1"),
                    Methodology = Str(pageD, "methodology"),
                    IntroTitle  = pageD.ContainsKey("intro_title") ? Str(pageD, "intro_title") : null,
                    QuickAnswerTitle = pageD.ContainsKey("quick_answer_title") ? Str(pageD, "quick_answer_title") : null,
                };

                if (pageD.TryGetValue("quick_answer",     out var qa)      && qa      is List<object> qaL)
                    content.Page.QuickAnswer = qaL.Select(x => x?.ToString() ?? "").ToList();

                if (pageD.TryGetValue("intro_paragraphs", out var intro)   && intro   is List<object> introL)
                    content.Page.IntroParagraphs = introL.Select(x => x?.ToString() ?? "").ToList();

                if (pageD.TryGetValue("insights",         out var ins)     && ins     is List<object> insL)
                    content.Page.Insights = insL.Select(x => x?.ToString() ?? "").ToList();

                if (pageD.TryGetValue("sources",          out var srcObj)  && srcObj  is List<object> srcL)
                    foreach (var s in srcL.OfType<Dictionary<object, object>>())
                        content.Page.Sources.Add(new PageSource
                        {
                            Name        = Str(s, "name"),
                            Url         = Str(s, "url"),
                            Description = Str(s, "description"),
                        });

                if (pageD.TryGetValue("sections", out var pageSects) && pageSects is List<object> pageSectsList)
                    ParseSectionsInto(content, pageSectsList);
            }


            if (raw.TryGetValue("map", out var mapObj) && mapObj is Dictionary<object, object> mapD)
                content.Map = new PageMap
                {
                    Title       = Str(mapD, "title"),
                    Image       = Str(mapD, "image"),
                    ImageAlt    = Str(mapD, "image_alt"),
                    Caption     = Str(mapD, "caption"),
                    MetricKey   = mapD.ContainsKey("metric_key")   ? Str(mapD, "metric_key")   : null,
                    MetricLabel = mapD.ContainsKey("metric_label") ? Str(mapD, "metric_label") : null,
                    NameKey     = mapD.ContainsKey("name_key")     ? Str(mapD, "name_key")     : null,
                    ImageKey    = mapD.ContainsKey("image_key")    ? Str(mapD, "image_key")    : null,
                    DetailKeys  = mapD.TryGetValue("detail_keys", out var detailKeys) && detailKeys is List<object> detailKeyList
                        ? detailKeyList.Select(x => x?.ToString() ?? "").Where(x => !string.IsNullOrWhiteSpace(x)).ToList()
                        : new List<string>(),
                    FillColor   = mapD.ContainsKey("fill_color")   ? Str(mapD, "fill_color")   : null,
                    ColorScheme = mapD.ContainsKey("color_scheme") ? Str(mapD, "color_scheme") : "blue",
                    ColorScale  = mapD.ContainsKey("color_scale")  ? Str(mapD, "color_scale")  : "linear",
                    ValueType   = mapD.ContainsKey("value_type") ? Str(mapD, "value_type") : null,
                    UnitLabel   = mapD.ContainsKey("unit_label") ? Str(mapD, "unit_label") : null,
                    Decimals    = Int(mapD, "decimals"),
                    LegendMode  = mapD.ContainsKey("legend_mode") ? Str(mapD, "legend_mode") : null,
                    ReferenceValue = Double(mapD, "reference_value"),
                    ReferenceLabel = mapD.ContainsKey("reference_label") ? Str(mapD, "reference_label") : null,
                    ReferenceTolerance = Double(mapD, "reference_tolerance"),
                    CategoryOrder = mapD.TryGetValue("category_order", out var orderObj) && orderObj is List<object> orderList
                        ? orderList.Select(value => value?.ToString() ?? "").Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                        : new List<string>(),
                    Breaks      = mapD.TryGetValue("breaks", out var breaksObj) && breaksObj is List<object> breaksList
                        ? breaksList.Select(value => double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out var boundary) ? boundary : double.NaN)
                            .Where(double.IsFinite).Distinct().OrderBy(value => value).ToList()
                        : new List<double>(),
                    ShowLabels   = mapD.ContainsKey("show_labels")   && Str(mapD, "show_labels").Equals("true", StringComparison.OrdinalIgnoreCase),
                    TextOverlay  = mapD.ContainsKey("text_overlay")  && Str(mapD, "text_overlay").Equals("true", StringComparison.OrdinalIgnoreCase),
                    SummaryKey  = mapD.ContainsKey("summary_key")  ? Str(mapD, "summary_key")  : null,
                    Filters     = mapD.TryGetValue("filters", out var filtersObj) && filtersObj is List<object> filtersList
                        ? filtersList
                            .OfType<Dictionary<object, object>>()
                            .Select(filterD => new PageMapFilter
                            {
                                Key         = Str(filterD, "key"),
                                Label       = filterD.ContainsKey("label") ? Str(filterD, "label") : Str(filterD, "key"),
                                Style       = filterD.ContainsKey("style") ? Str(filterD, "style") : "chips",
                                AccentColor = filterD.ContainsKey("accent_color") ? Str(filterD, "accent_color") : null,
                                UseColors   = filterD.ContainsKey("use_colors") && Str(filterD, "use_colors") == "true",
                            })
                            .Where(filter => !string.IsNullOrWhiteSpace(filter.Key))
                            .ToList()
                        : new List<PageMapFilter>(),
                    ColorMap    = mapD.TryGetValue("color_map", out var cmObj) && cmObj is Dictionary<object, object> cmD
                        ? cmD.Where(kv => kv.Key != null && kv.Value != null)
                             .ToDictionary(kv => kv.Key.ToString()!, kv => kv.Value.ToString()!, StringComparer.OrdinalIgnoreCase)
                        : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
                };

            if (raw.TryGetValue("point_map", out var pointMapObj) && pointMapObj is Dictionary<object, object> pointMapD)
            {
                content.PointMap = new PagePointMap
                {
                    Title = Str(pointMapD, "title"),
                    ImageAlt = Str(pointMapD, "image_alt"),
                    Caption = pointMapD.ContainsKey("caption") ? Str(pointMapD, "caption") : null,
                    MaxZoom = Math.Clamp(Int(pointMapD, "max_zoom") ?? 10, 5, 12),
                };

                if (pointMapD.TryGetValue("markers", out var markersObj) && markersObj is List<object> markers)
                {
                    foreach (var marker in markers.OfType<Dictionary<object, object>>())
                    {
                        var latitude = Double(marker, "latitude");
                        var longitude = Double(marker, "longitude");
                        if (latitude == null || longitude == null)
                            continue;

                        content.PointMap.Markers.Add(new PagePointMarker
                        {
                            Rank = Int(marker, "rank") ?? content.PointMap.Markers.Count + 1,
                            Slug = Str(marker, "slug"),
                            Anchor = marker.ContainsKey("anchor") ? Str(marker, "anchor") : null,
                            Name = Str(marker, "name"),
                            Latitude = latitude.Value,
                            Longitude = longitude.Value,
                            TotalCrimeRate = Double(marker, "total_crime_rate"),
                            ViolentCrimeRate = Double(marker, "violent_crime_rate"),
                            PropertyCrimeRate = Double(marker, "property_crime_rate"),
                            CoveragePopulation = Int(marker, "coverage_population"),
                            PopupText = marker.ContainsKey("popup_text") ? Str(marker, "popup_text") : null,
                        });
                    }
                }
            }

            if (raw.TryGetValue("heatmap", out var hmObj) && hmObj is Dictionary<object, object> hmD)
                content.Heatmap = new PageHeatmap
                {
                    Title    = Str(hmD, "title"),
                    Caption  = hmD.ContainsKey("caption")  ? Str(hmD, "caption")  : null,
                    DataUrl  = Str(hmD, "data_url"),
                    Gradient = hmD.ContainsKey("gradient") ? Str(hmD, "gradient") : "hot",
                    Radius   = hmD.ContainsKey("radius")   ? int.Parse(Str(hmD, "radius")) : 18,
                    Blur     = hmD.ContainsKey("blur")     ? int.Parse(Str(hmD, "blur"))   : 22,
                    PointsPerCluster = hmD.ContainsKey("points_per_cluster") ? int.Parse(Str(hmD, "points_per_cluster")) : 1,
                };

            if (raw.TryGetValue("extremes_mode", out var emObj))
                content.ExtremesMode = emObj?.ToString();

            if (raw.TryGetValue("extremes_title", out var etObj))
                content.ExtremesTitle = etObj?.ToString();

            if (raw.TryGetValue("compare", out var compareObj) && compareObj is Dictionary<object, object> compareD)
                content.Compare = new RankingCompareData
                {
                    MetricSlug    = Str(compareD, "metric_slug"),
                    Title         = compareD.ContainsKey("title") ? Str(compareD, "title") : null,
                    Description   = compareD.ContainsKey("description") ? Str(compareD, "description") : null,
                    ButtonText    = compareD.ContainsKey("button_text") ? Str(compareD, "button_text") : null,
                    Icon          = compareD.ContainsKey("icon") ? Str(compareD, "icon") : null,
                    DefaultStateA = compareD.ContainsKey("default_state_a") ? Str(compareD, "default_state_a") : null,
                    DefaultStateB = compareD.ContainsKey("default_state_b") ? Str(compareD, "default_state_b") : null,
                };

            if (raw.TryGetValue("quiz_promo", out var qpObj) && qpObj is Dictionary<object, object> qpD)
                content.QuizPromo = new QuizPromoData
                {
                    Slug        = Str(qpD, "slug"),
                    Title       = qpD.ContainsKey("title")       ? Str(qpD, "title")       : null,
                    Description = qpD.ContainsKey("description") ? Str(qpD, "description") : null,
                    Icon        = qpD.ContainsKey("icon")        ? Str(qpD, "icon")        : null,
                    ButtonText  = qpD.ContainsKey("button_text") ? Str(qpD, "button_text") : null,
                };

            if (raw.TryGetValue("computed_data", out var cdObj) && cdObj is Dictionary<object, object> cdD)
                content.ComputedData = new ComputedRankingConfig
                {
                    Field     = Str(cdD, "field"),
                    Sort      = cdD.ContainsKey("sort")       ? Str(cdD, "sort")       : "desc",
                    Format    = cdD.ContainsKey("format")     ? Str(cdD, "format")     : "N2",
                    Label     = cdD.ContainsKey("label")      ? Str(cdD, "label")      : "",
                    MetricKey = cdD.ContainsKey("metric_key") ? Str(cdD, "metric_key") : "value",
                };


            if (raw.TryGetValue("sections", out var sectsObj) && sectsObj is List<object> sectsL)
                ParseSectionsInto(content, sectsL);


            if (raw.TryGetValue("table", out var tblObj) && tblObj is Dictionary<object, object> tblD)
            {
                var table = ParseTable(tblD);
                AutoFillSlugs(table, content.DetailType, content.Slug);
                content.Tables.Add(table);
            }


            if (raw.TryGetValue("tables", out var tbls) && tbls is List<object> tblsL)
                foreach (var t in tblsL.OfType<Dictionary<object, object>>())
                {
                    var table = ParseTable(t);

                    if (t.TryGetValue("title", out var titleObj))
                        table.Title = titleObj?.ToString();

                    AutoFillSlugs(table, content.DetailType, content.Slug);
                    content.Tables.Add(table);
                }


            if (raw.TryGetValue("faq", out var faqObj) && faqObj is List<object> faqL)
                foreach (var f in faqL.OfType<Dictionary<object, object>>())
                    content.Faq.Add(new PageFaq { Question = Str(f, "question"), Answer = Str(f, "answer") });


            if (raw.TryGetValue("related", out var relObj) && relObj is List<object> relL)
                foreach (var r in relL.OfType<Dictionary<object, object>>())
                    content.Related.Add(new PageRelated { Title = Str(r, "title"), Url = Str(r, "url") });


            if (raw.TryGetValue("visual_assets", out var vaObj) && vaObj is List<object> vaL)
                foreach (var va in vaL.OfType<Dictionary<object, object>>())
                    content.VisualAssets.Add(new VisualAsset
                    {
                        Id      = Str(va, "id"),
                        Src     = Str(va, "src"),
                        Alt     = Str(va, "alt"),
                        Caption = Str(va, "caption"),
                        Layout  = Str(va, "layout"),
                        Section = Str(va, "section"),
                    });


            if (raw.TryGetValue("big_stat", out var bsObj) && bsObj is Dictionary<object, object> bsD)
                content.BigStat = new BigStatData { Number = Str(bsD, "number"), Description = Str(bsD, "description") };

            if (raw.TryGetValue("timeline", out var tlObj) && tlObj is List<object> tlL)
                foreach (var t in tlL.OfType<Dictionary<object, object>>())
                    content.Timeline.Add(new TimelineEvent { Year = Str(t, "year"), Description = Str(t, "description") });

            if (raw.TryGetValue("expert_quote", out var eqObj) && eqObj is Dictionary<object, object> eqD)
                content.ExpertQuote = new ExpertQuoteData { Text = Str(eqD, "text"), Source = Str(eqD, "source") };

            return content;
        }



        private PageTable ParseTable(Dictionary<object, object> d)
        {
            var table = new PageTable();

            if (d.TryGetValue("title", out var titleObj))
                table.Title = titleObj?.ToString();

            if (d.TryGetValue("searchable",   out var s)) table.Searchable    = s?.ToString()?.ToLower() == "true";
            if (d.TryGetValue("sortable",     out var o)) table.Sortable      = o?.ToString()?.ToLower() == "true";
            if (d.TryGetValue("default_column", out var dc)) table.DefaultColumn = dc?.ToString();
            if (d.TryGetValue("sort_default", out var sd)) table.SortDefault = sd?.ToString();
            if (d.TryGetValue("metric", out var metricObj) && metricObj is Dictionary<object, object> metric)
            {
                table.Metric = new RankingMetric
                {
                    UnitSingular = metric.TryGetValue("unit_singular", out var singular) ? singular?.ToString() : null,
                    UnitPlural = metric.TryGetValue("unit_plural", out var plural) ? plural?.ToString() : null,
                    Additive = metric.TryGetValue("additive", out var additive) && bool.TryParse(additive?.ToString(), out var isAdditive) && isAdditive,
                    PopulationKey = metric.TryGetValue("population_key", out var population) ? population?.ToString() : null,
                    PreviousValueKey = metric.TryGetValue("previous_value_key", out var previous) ? previous?.ToString() : null,
                    PreviousYear = metric.TryGetValue("previous_year", out var year) && int.TryParse(year?.ToString(), out var previousYear) ? previousYear : null
                };
            }
            if (d.TryGetValue("display_mode", out var dm)) table.DisplayMode = dm?.ToString();
            if (d.TryGetValue("national", out var nationalObj) && nationalObj is Dictionary<object, object> nat)
            {
                table.National = new NationalReference
                {
                    Value = Double(nat, "value"),
                    Label = nat.TryGetValue("label", out var natLabel) ? natLabel?.ToString() : null,
                    OtherLabel = nat.TryGetValue("other_label", out var natOther) ? natOther?.ToString() : null,
                    Source = nat.TryGetValue("source", out var natSource) ? natSource?.ToString() : null,
                    Year = nat.TryGetValue("year", out var natYear) && int.TryParse(natYear?.ToString(), out var natYearValue) ? natYearValue : null,
                    WeightKey = nat.TryGetValue("weight_key", out var natWeight) ? natWeight?.ToString() : null,
                    WeightKind = nat.TryGetValue("weight_kind", out var natKind) ? natKind?.ToString() : null
                };
            }
            if (d.TryGetValue("caption", out var tableCaption)) table.Caption = tableCaption?.ToString();
            if (d.TryGetValue("note", out var tableNote)) table.Note = tableNote?.ToString();
            if (d.TryGetValue("higher_is_better", out var hib) && bool.TryParse(hib?.ToString(), out var hibValue))
                table.HigherIsBetter = hibValue;


            if (table.DefaultColumn == null && d.TryGetValue("metric_default", out var md))
                table.DefaultColumn = md?.ToString();

            if (d.TryGetValue("metrics_available", out var ma) && ma is List<object> maL)
                table.ToggleableColumns = maL.Select(x => x?.ToString() ?? "").Where(x => x != "").ToList();

            if (d.TryGetValue("toggleable_columns", out var tc) && tc is List<object> tcL)
                table.ToggleableColumns = tcL.Select(x => x?.ToString() ?? "").Where(x => x != "").ToList();

            if (d.TryGetValue("hidden_columns", out var hc) && hc is List<object> hcL)
                table.HiddenColumns = hcL.Select(x => x?.ToString() ?? "").Where(x => x != "").ToList();


            if (d.TryGetValue("columns", out var colsObj) && colsObj is Dictionary<object, object> colsD)
                foreach (var kvp in colsD)
                {
                    var key = kvp.Key?.ToString() ?? "";
                    if (key == "") continue;

                    // Defensive: an unquoted comma inside a flow mapping ("New Cases per 100,000")
                    // splits into a phantom key "000" with a null label. Never render it as a column.
                    if (kvp.Value == null && key.All(char.IsDigit)) continue;

                    var label = kvp.Value?.ToString() ?? key;
                    var col = new TableColumn
                    {
                        Key        = key,
                        Label      = label,
                        Type       = InferColumnType(key, label),
                        Sortable   = true,
                        Toggleable = table.ToggleableColumns.Contains(key),
                    };

                    if (col.Type == "number" && key.Contains("year", StringComparison.OrdinalIgnoreCase))
                        col.Format = "0";

                    table.Columns.Add(col);
                }

            if (d.TryGetValue("column_formats", out var formatsObj) && formatsObj is Dictionary<object, object> formatsD)
            {
                foreach (var col in table.Columns)
                {
                    if (formatsD.TryGetValue(col.Key, out var fmtObj) && fmtObj != null)
                    {
                        var fmt = fmtObj.ToString() ?? "";
                        // A format with no digit placeholder (e.g. "percent") would print as literal text in every cell.
                        if (!System.Text.RegularExpressions.Regex.IsMatch(fmt, @"^[CcNnPpFfEeGgDdXxRr]\d{0,2}$|[0#]"))
                            throw new InvalidDataException($"Unknown column format '{fmt}' for column '{col.Key}'. Use a .NET format like C0, N0, \"0.0'%'\".");
                        col.Format = fmt;
                    }
                }
            }


            if (d.TryGetValue("rows", out var rowsObj) && rowsObj is List<object> rowsL)
                foreach (var rowObj in rowsL.OfType<Dictionary<object, object>>())
                {
                    var row = new TableRow();
                    foreach (var kvp in rowObj)
                    {
                        var key = kvp.Key?.ToString() ?? "";
                        if (key != "") row.Data[key] = kvp.Value;
                    }


                    if (!row.Data.ContainsKey("state_slug") && row.Data.ContainsKey("state"))
                        row.Data["state_slug"] = GenerateSlug(row.GetString("state"));

                    table.Rows.Add(row);
                }

            UpgradeNumericColumns(table);
            AddShareOfNationalColumn(table);

            return table;
        }

        /// <summary>
        /// For additive metrics with an official U.S. total (table.national.value), adds a
        /// "Share of U.S." column right after the metric column. Never guesses a total.
        /// </summary>
        private static void AddShareOfNationalColumn(PageTable table)
        {
            var totals = Usasymbol.Helpers.TableTotals.Resolve(table);
            if (totals == null) return;
            const string key = "share_of_us";
            if (table.Columns.Any(c => c.Key == key)) return;
            var index = table.Columns.FindIndex(c => c.Key == totals.MetricKey);
            table.Columns.Insert(index + 1, new TableColumn
            {
                Key = key, Label = "U.S. share", Type = "number", Format = "0.0\"%\"", Sortable = true
            });
            foreach (var row in table.Rows)
            {
                var value = Usasymbol.Helpers.TableTotals.Number(row, totals.MetricKey);
                // Stored as an invariant string: the table formatter strips commas, so a culture-formatted
                // "22,9" would otherwise be read back as 229.
                if (value is double v) row.Data[key] = Math.Round(v / totals.Total * 100, 1).ToString("0.0", CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// A column whose every non-empty value is numeric is a number column,
        /// regardless of how its key is spelled. Ensures thousands separators
        /// and numeric (not string) sorting without per-page key patterns.
        /// </summary>
        private static void UpgradeNumericColumns(PageTable table)
        {
            foreach (var col in table.Columns)
            {
                if (col.Type is not ("text" or "number")) continue;
                var alreadyNumeric = col.Type == "number";
                // Area codes are identifiers, even when every row contains a single code.
                if (col.Key.Equals("area_codes", StringComparison.OrdinalIgnoreCase)) continue;

                var values = table.Rows
                    .Select(r => r.Data.TryGetValue(col.Key, out var v) ? v : null)
                    .Where(v => v != null && !string.IsNullOrWhiteSpace(v.ToString()))
                    .ToList();
                if (values.Count == 0) continue;

                var maxDecimals = 0;
                var allNumeric = true;
                var allYearLike = true;
                foreach (var v in values)
                {
                    var s = (Convert.ToString(v, CultureInfo.InvariantCulture) ?? "").Replace(",", "").TrimStart('$').TrimEnd('%').Trim();
                    if (!double.TryParse(s, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    {
                        if (alreadyNumeric) continue; // Missing-value markers do not change a numeric column's precision.
                        allNumeric = false;
                        break;
                    }
                    var dot = s.IndexOf('.');
                    if (dot >= 0) maxDecimals = Math.Max(maxDecimals, Math.Min(3, s.Length - dot - 1));
                    if (dot >= 0 || parsed < 1000 || parsed > 2100) allYearLike = false;
                }

                if (!allNumeric) continue;

                col.Type = "number";
                // Integer columns entirely within 1000–2100 are years — no separators.
                col.Format ??= !alreadyNumeric && allYearLike ? "0" : maxDecimals == 0 ? "N0" : "N" + maxDecimals;
            }
        }

        private static void ParseSectionsInto(PageContent content, List<object> sectsL)
        {
            foreach (var s in sectsL.OfType<Dictionary<object, object>>())
            {
                var sect = new PageSection
                {
                    Id       = Str(s, "id"),
                    Icon     = Str(s, "icon"),
                    Title    = Str(s, "title"),
                };

                if (s.TryGetValue("style", out var style))
                    sect.Style = style?.ToString();

                if (s.TryGetValue("document_text", out var documentText))
                    sect.DocumentText = documentText?.ToString();

                if (s.TryGetValue("document_source_url", out var documentSourceUrl))
                    sect.DocumentSourceUrl = documentSourceUrl?.ToString();

                if (s.TryGetValue("document_source_name", out var documentSourceName))
                    sect.DocumentSourceName = documentSourceName?.ToString();

                if (s.TryGetValue("document_note", out var documentNote))
                    sect.DocumentNote = documentNote?.ToString();

                if (s.TryGetValue("paragraphs", out var parObj) && parObj is List<object> parL)
                    sect.Paragraphs = parL.Select(x => x?.ToString() ?? "").ToList();

                if (s.TryGetValue("subsections", out var subObj) && subObj is List<object> subL)
                {
                    sect.Subsections = new List<PageSubsection>();
                    foreach (var sub in subL.OfType<Dictionary<object, object>>())
                    {
                        var pageSub = new PageSubsection
                        {
                            Id = Str(sub, "id"),
                            Subtitle = Str(sub, "subtitle"),
                            Status = Str(sub, "status"),
                            Text = Str(sub, "text"),
                            Image = Str(sub, "image"),
                            ImageCaption = Str(sub, "image_caption"),
                        };

                        if (sub.TryGetValue("anchor_phrases", out var anchorObj) && anchorObj is List<object> anchorL)
                            pageSub.AnchorPhrases = anchorL.Select(x => x?.ToString() ?? "").Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

                        if (sub.TryGetValue("list_items", out var listObj) && listObj is List<object> listL)
                            pageSub.ListItems = listL.Select(x => x?.ToString() ?? "").Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

                        if (sub.TryGetValue("link", out var linkObj) && linkObj is Dictionary<object, object> linkD)
                            pageSub.Link = new LinkData { Label = Str(linkD, "label"), Url = Str(linkD, "url") };

                        sect.Subsections.Add(pageSub);
                    }
                }

                if (s.TryGetValue("facts", out var factsObj) && factsObj is List<object> factsL)
                    sect.Facts = factsL.Select(x => x?.ToString() ?? "").ToList();

                if (s.TryGetValue("table", out var tableObj) && tableObj is Dictionary<object, object> tableD)
                    sect.Table = ParseSectionTable(tableD);

                if (s.TryGetValue("highlights", out var hlObj) && hlObj is List<object> hlL)
                {
                    sect.Highlights = new List<PageHighlight>();
                    foreach (var h in hlL.OfType<Dictionary<object, object>>())
                    {
                        var highlight = new PageHighlight
                        {
                            Name        = Str(h, "name"),
                            State       = h.ContainsKey("state") ? Str(h, "state") : "",
                            Status      = h.ContainsKey("status") ? Str(h, "status") : "",
                            Image       = h.ContainsKey("image") ? Str(h, "image") : "",
                            Description = h.ContainsKey("description") ? Str(h, "description") : "",
                        };

                        if (h.TryGetValue("anchor_phrases", out var anchorsObj) && anchorsObj is List<object> anchors)
                            highlight.AnchorPhrases = anchors.Select(x => x?.ToString() ?? "").Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

                        sect.Highlights.Add(highlight);
                    }
                }

                content.Sections.Add(sect);
            }
        }

        private static PageSectionTable ParseSectionTable(Dictionary<object, object> d)
        {
            var table = new PageSectionTable
            {
                Caption = d.TryGetValue("caption", out var caption) ? caption?.ToString() : null,
                Note = d.TryGetValue("note", out var note) ? note?.ToString() : null,
            };

            if (d.TryGetValue("first_column_is_header", out var firstColumn))
            {
                table.FirstColumnIsHeader = !string.Equals(
                    firstColumn?.ToString(),
                    "false",
                    StringComparison.OrdinalIgnoreCase);
            }

            if (d.TryGetValue("numbered", out var numbered))
            {
                table.ShowRowNumbers = string.Equals(
                    numbered?.ToString(),
                    "true",
                    StringComparison.OrdinalIgnoreCase);
            }

            // columns: dict → keys for data lookup, values as display headers
            List<string>? columnKeys = null;
            if (d.TryGetValue("columns", out var colsObj) && colsObj is Dictionary<object, object> colsD)
            {
                columnKeys = new List<string>();
                var labels = new List<string>();
                foreach (var kvp in colsD)
                {
                    var k = kvp.Key?.ToString() ?? "";
                    if (string.IsNullOrWhiteSpace(k)) continue;
                    columnKeys.Add(k);
                    labels.Add(kvp.Value?.ToString() ?? k);
                }
                table.Headers = labels;
            }
            else if (d.TryGetValue("headers", out var headersObj) && headersObj is List<object> headersL)
            {
                table.Headers = headersL.Select(x => x?.ToString() ?? "").ToList();
            }

            if (d.TryGetValue("rows", out var rowsObj) && rowsObj is List<object> rowsL)
            {
                foreach (var rowObj in rowsL)
                {
                    switch (rowObj)
                    {
                        case List<object> cells:
                            table.Rows.Add(new PageSectionTableRow
                            {
                                Cells = cells.Select(x => x?.ToString() ?? "").ToList()
                            });
                            break;

                        case Dictionary<object, object> rowDict:
                        {
                            List<string> keys;
                            if (columnKeys != null)
                            {
                                keys = columnKeys;
                            }
                            else if (table.Headers.Any())
                            {
                                keys = table.Headers;
                            }
                            else
                            {
                                keys = rowDict.Keys.Select(k => k?.ToString() ?? "").Where(k => !string.IsNullOrWhiteSpace(k)).ToList();
                                table.Headers = keys;
                            }

                            table.Rows.Add(new PageSectionTableRow
                            {
                                Cells = keys.Select(key => rowDict.TryGetValue(key, out var value) ? value?.ToString() ?? "" : "").ToList()
                            });

                            break;
                        }
                    }
                }
            }

            return table;
        }





        private void AutoFillSlugs(PageTable table, string? detailType, string? contentSlug)
        {
            var nameKey = (detailType ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(nameKey)) return;
            var imageFolder = (contentSlug ?? "").Trim().Trim('/').ToLowerInvariant();
            var alternateSlugKey = nameKey switch
            {
                "license-plate" => "slogan_slug",
                "state-seal" => "seal_slug",
                "coat-of-arms" => "coat_of_arms_slug",
                "soil" => "soil_slug",
                _ => string.Empty
            };

            foreach (var row in table.Rows)
            {
                var explicitSlugKey = $"{nameKey}_slug";
                var explicitSlug    = row.GetString(explicitSlugKey);
                if (string.IsNullOrWhiteSpace(explicitSlug) && !string.IsNullOrWhiteSpace(alternateSlugKey))
                    explicitSlug = row.GetString(alternateSlugKey);

                // Rows like "None" / "N/A" (a state with no official symbol) have no detail page.
                var displayName = row.GetString(nameKey);
                var isPlaceholderName = displayName.Trim() is "None" or "none" or "N/A" or "n/a" or "—" or "-";

                if (!row.Data.ContainsKey("symbol_slug") && !isPlaceholderName)
                {
                    if (!string.IsNullOrWhiteSpace(explicitSlug))
                        row.Data["symbol_slug"] = explicitSlug;
                    else if (row.Data.ContainsKey(nameKey))
                        row.Data["symbol_slug"] = GenerateSlug(row.GetString(nameKey));
                    else if (row.Data.ContainsKey($"{nameKey}_name"))
                        row.Data["symbol_slug"] = GenerateSlug(row.GetString($"{nameKey}_name"));
                    else if (row.Data.ContainsKey("symbol"))
                        row.Data["symbol_slug"] = GenerateSlug(row.GetString("symbol"));
                }

                if (!row.Data.ContainsKey("symbol_image"))
                {
                    var stateSlug = row.GetString("state_slug");
                    var symbolSlug = row.GetString("symbol_slug");

                    var licensePlateHero = nameKey == "license-plate"
                        ? GetLicensePlateHeroImage(stateSlug)
                        : string.Empty;

                    if (!string.IsNullOrWhiteSpace(licensePlateHero))
                    {
                        row.Data["symbol_image"] = licensePlateHero;
                    }
                    else if (!string.IsNullOrWhiteSpace(stateSlug) &&
                        !string.IsNullOrWhiteSpace(symbolSlug) &&
                        !string.IsNullOrWhiteSpace(imageFolder))
                    {
                        row.Data["symbol_image"] = $"/images/{imageFolder}/{stateSlug}/{symbolSlug}.webp";
                    }
                }

                if (!row.Data.ContainsKey("symbol_url"))
                {
                    var stateSlug = row.GetString("state_slug");
                    var symbolSlug = row.GetString("symbol_slug");
                    if (!string.IsNullOrWhiteSpace(stateSlug) &&
                        !string.IsNullOrWhiteSpace(symbolSlug) &&
                        !string.IsNullOrWhiteSpace(nameKey))
                    {
                        row.Data["symbol_url"] = $"/states/{stateSlug}/{nameKey}/{symbolSlug}";
                    }
                }
            }

            if (nameKey == "license-plate" &&
                table.Rows.Any(row => row.Has("symbol_image")) &&
                table.Columns.All(col => !string.Equals(col.Key, "symbol_image", StringComparison.OrdinalIgnoreCase)))
            {
                table.Columns.Insert(0, new TableColumn
                {
                    Key = "symbol_image",
                    Label = "Plate",
                    Type = "image",
                    Sortable = false
                });
            }
        }

        private string GetLicensePlateHeroImage(string stateSlug)
        {
            if (string.IsNullOrWhiteSpace(stateSlug))
                return string.Empty;

            var path = Path.Combine(_contentBasePath, "states", stateSlug, "license-plate.yaml");
            if (!File.Exists(path))
                return string.Empty;

            var yaml = File.ReadAllText(path);
            var match = Regex.Match(yaml, @"(?m)^hero_image:\s*(.+?)\s*$");
            return match.Success
                ? match.Groups[1].Value.Trim().Trim('"', '\'')
                : string.Empty;
        }



        private static string InferColumnType(string key, string? label = null)
        {
            var k = key.ToLower();

            if (k == "state")                      return "state-link";
            if (k is "rank" or "order" or "#")     return "rank";
            // Lists of telephone codes must wrap as text; "area" below describes measurements.
            if (k == "area_codes")                 return "text";

            if (k.Contains("population") || k.Contains("area")   || k.Contains("land")   ||
                k.Contains("water")      || k.Contains("total")   || k.Contains("count")  ||
                k.Contains("number")     || k.Contains("amount")  || k.Contains("size")   ||
                k.Contains("price")      || k.Contains("cost")    || k.Contains("rate")   ||
                k.Contains("density")    || k.Contains("score")   || k.Contains("index")  ||
                k.Contains("pct")        || k.Contains("percent") || k.Contains("avg")    ||
                k.Contains("average")    || k.Contains("wage")    || k.Contains("income") ||
                k.Contains("salary")     || k.Contains("tuition") ||
                k == "year" || k == "value" || k.Contains("year_"))
                return "number";

            // Fall back to the human-readable label when the field key itself is an
            // abbreviation (e.g. "rpp", "accepts") that gives no hint of its own.
            if (!string.IsNullOrWhiteSpace(label))
            {
                var l = label.ToLower();
                if (l.Contains('$') || l.Contains('%') || l.Contains("price")   || l.Contains("cost")   ||
                    l.Contains("rate")  || l.Contains("income") || l.Contains("wage")    || l.Contains("salary") ||
                    l.Contains("index") || l.Contains("score")  || l.Contains("percent") || l.Contains("population") ||
                    l.Contains("count") || l.Contains("total")  || l.Contains("amount"))
                    return "number";
            }

            if (k.Contains("date") || k is "established" or "founded" or "admitted")
                return "date";

            if (k.Contains("image") || k.Contains("flag") || k.Contains("seal") ||
                k.Contains("photo")  || k.Contains("icon") || k.Contains("logo"))
                return "image";

            if (k.Contains("url") || k.Contains("link") || k.Contains("website"))
                return "link";

            if (k.Contains("hex") || k == "color_codes" || k == "palette")
                return "color-swatches";

            return "text";
        }



        private static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            var slug = System.Net.WebUtility.HtmlDecode(text).ToLowerInvariant().Trim();

            var parenIndex = slug.IndexOf('(');
            if (parenIndex > 0) slug = slug[..parenIndex].Trim();

            slug = slug.Normalize(NormalizationForm.FormD);
            slug = new string(slug.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());

            slug = slug.Replace("&", " and ");
            slug = AnyWhitespace.Replace(slug, "-");
            slug = slug.Replace("'", "").Replace("\u2019", "").Replace("\u02BB", "")
                       .Replace("`",  "").Replace(",",     "").Replace(".",      "");

            slug = new string(slug.Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());
            slug = MultiDash.Replace(slug, "-").Trim('-');

            return slug;
        }



        private static string FormatCategoryTitle(string id) => id switch
        {
            "geography"     => "Geography",
            "agriculture"   => "Agriculture",
            "demographics"  => "Demographics",
            "government"    => "Government & Politics",
            "history"       => "History",
            "economy"       => "Economy",
            "symbols"       => "Symbols & Culture",
            "culture"       => "Culture",
            "laws"          => "Laws & Statutes",
            "education"     => "Education",
            "food"          => "Food & Agriculture",
            "health"        => "Health",
            "infrastructure"=> "Infrastructure",
            "law"           => "Law & Crime",
            "religion"      => "Religion",
            "sports"        => "Sports",
            "taxes"         => "Taxes",
            "capitals"      => "State Capitals",
            "flags"         => "State Flags",
            _ => CultureInfo.CurrentCulture.TextInfo
                     .ToTitleCase(id.Replace("-", " ").Replace("_", " "))
        };

        private static string GetCategoryIcon(string id) => id switch
        {
            "geography"     => "fa-solid fa-globe",
            "agriculture"   => "fa-solid fa-tractor",
            "demographics"  => "fa-solid fa-users",
            "government"    => "fa-solid fa-landmark",
            "history"       => "fa-solid fa-clock-rotate-left",
            "economy"       => "fa-solid fa-chart-line",
            "symbols"       => "fa-solid fa-star",
            "culture"       => "fa-solid fa-masks-theater",
            "laws"          => "fa-solid fa-scale-balanced",
            "education"     => "fa-solid fa-graduation-cap",
            "food"          => "fa-solid fa-wheat-awn",
            "health"        => "fa-solid fa-heart-pulse",
            "infrastructure"=> "fa-solid fa-road",
            "law"           => "fa-solid fa-gavel",
            "religion"      => "fa-solid fa-place-of-worship",
            "sports"        => "fa-solid fa-football",
            "taxes"         => "fa-solid fa-receipt",
            "capitals"      => "fa-solid fa-building-columns",
            "flags"         => "fa-solid fa-flag",
            "crime"         => "fa-solid fa-shield-halved",
            "travel"        => "fa-solid fa-plane",
            _               => "fa-solid fa-list",
        };

        private static string GetCategoryDescription(string id) => id switch
        {
            "geography"      => "Land area, climate, terrain, and natural features compared across all 50 states.",
            "agriculture"    => "Crop production, farmland value, livestock, and ranching rankings by state.",
            "demographics"   => "Population, age, race, language, and household trends by state.",
            "government"     => "Elections, political makeup, public policy, and civic structure by state.",
            "history"        => "Founding dates, statehood order, and historical milestones by state.",
            "economy"        => "Income, cost of living, jobs, and economic indicators compared by state.",
            "symbols"        => "Official state symbols, from flags and seals to birds and flowers.",
            "culture"        => "Traditions, cuisine, and cultural identity across U.S. states.",
            "laws"           => "Unusual and noteworthy state laws and statutes.",
            "education"      => "School performance, literacy, graduation rates, and education spending by state.",
            "food"           => "Agriculture, crop production, and food industry rankings by state.",
            "health"         => "Health outcomes, insurance coverage, and healthcare access by state.",
            "infrastructure" => "Roads, transit, broadband, and public infrastructure by state.",
            "law"            => "Crime rates, incarceration, and public safety statistics by state.",
            "religion"       => "Religious affiliation and practice across U.S. states.",
            "sports"         => "Sports participation, teams, and fan culture by state.",
            "taxes"          => "Income, sales, property, and gas tax rates compared by state.",
            "capitals"       => "Facts and history behind every U.S. state capital.",
            "flags"          => "Design, symbolism, and history behind every U.S. state flag.",
            "crime"          => "Crime rates, gun violence, prisons, and public safety statistics by state.",
            "travel"         => "Airlines, airports, and getting around the United States.",
            _ => "",
        };

        private static string? GetCategoryImage(string id) => id switch
        {
            "culture"        => "/images/rankings/culture/state-fairs-by-state/hero-fair-midway.jpg",
            "agriculture"    => "/images/rankings/food/farms-by-state/farms-by-state-hero.jpg",
            "demographics"   => "/images/rankings/demographics/states-by-population-map.webp",
            "economy"        => "/images/rankings/economy/states-by-cost-of-living/states-by-cost-of-living-hero.jpg",
            "education"      => "/images/rankings/education/states-by-k12-education/states-by-k12-education-hero.jpg",
            "food"           => "/images/rankings/food/beer-consumption-by-state/beer-consumption-by-state.webp",
            "geography"      => "/images/rankings/geography/appalachian-states/appalachian-mountains-west-virginia.jpg",
            "government"     => "/images/rankings/government/original-13-colonies/original-13-colonies-hero.jpg",
            "health"         => "/images/rankings/health/states-by-life-expectancy/states-by-life-expectancy-hero.jpg",
            "infrastructure" => "/images/rankings/infrastructure/largest-airport-by-state/largest-airport-by-state.png",
            "law"            => "/images/rankings/law/weird-laws-by-state/weird-laws-by-state.webp",
            "nature"         => "/images/parks/national/yellowstone-national-park/01-hero-image.jpg",
            "religion"       => "/images/rankings/religion/biggest-church-by-state/life-church-oklahoma.jpg",
            "sports"         => "/images/rankings/sports/most-popular-sport-by-state/most-popular-sport-by-state.webp",
            "taxes"          => "/images/rankings/taxes/states-by-income-tax/states-by-income-tax-hero.jpg",
            "capitals"       => "/images/collections/capitals/state-capitals-named-after-presidents.webp",
            "flags"          => "/images/collections/flags/flag-of-the-united-states.webp",
            "laws"           => "/images/collections/laws/texas-state-capitol.webp",
            "crime"          => "/images/rankings/health/states-by-crime-rate/states-by-crime-rate-hero.jpg",
            _ => null,
        };



        private static string Str(Dictionary<object, object> d, string key)
            => d.TryGetValue(key, out var v) ? v?.ToString() ?? "" : "";

        private static int? Int(Dictionary<object, object> d, string key)
            => d.TryGetValue(key, out var value) && int.TryParse(
                value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
                    ? parsed
                    : null;

        private static double? Double(Dictionary<object, object> d, string key)
        {
            if (!d.TryGetValue(key, out var value) || !double.TryParse(
                    Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Float | NumberStyles.AllowThousands,
                    CultureInfo.InvariantCulture, out var parsed))
                return null;

            return double.IsFinite(parsed) ? parsed : null;
        }

        private static string Str(Dictionary<string, object> d, string key)
            => d.TryGetValue(key, out var v) ? v?.ToString() ?? "" : "";

        private static DateTime? Date(Dictionary<string, object> d, string key)
        {
            if (d.TryGetValue(key, out var v) && v != null && DateTime.TryParse(v.ToString(), out var r)) return r;
            return null;
        }
    }





    public class RankingsContentService : PageContentService, IRankingsContentService
    {
        public RankingsContentService(ILogger<PageContentService> logger, IWebHostEnvironment env, IMemoryCache cache)
            : base(logger, env, Path.Combine(env.ContentRootPath, "Content", "rankings"), cache) { }
    }

    public class ListingsContentService : PageContentService, IListingsContentService
    {
        public ListingsContentService(ILogger<PageContentService> logger, IWebHostEnvironment env, IMemoryCache cache)
            : base(logger, env, Path.Combine(env.ContentRootPath, "Content"), cache) { }
    }

    public class CollectionsContentService : PageContentService, ICollectionsContentService
    {
        public CollectionsContentService(ILogger<PageContentService> logger, IWebHostEnvironment env, IMemoryCache cache)
            : base(logger, env, Path.Combine(env.ContentRootPath, "Content", "collections"), cache) { }
    }
}
