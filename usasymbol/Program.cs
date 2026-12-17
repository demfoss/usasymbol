using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using USASymbol.Options;
using usasymbol.Services;
using usasymbol.Services.Interface;
using USASymbol.Data;
using USASymbol.Services;
using USASymbol.Services.Content;
using USASymbol.Services.Images;
using USASymbol.Services.Interface;
using USASymbol.Services.ContentPipeline;
using USASymbol.Services.Yaml;
using USASymbol.Extensions;
using YamlParse = USASymbol.Services.YamlParse;


var builder = WebApplication.CreateBuilder(args);

// Let isolated development runs keep antiforgery keys inside their workspace.
if (builder.Environment.IsDevelopment() && builder.Configuration["DataProtection:KeyPath"] is string keyPath
    && !string.IsNullOrWhiteSpace(keyPath))
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keyPath));


builder.Services.AddControllersWithViews();
builder.Services
    .AddOptions<BunnyOptions>()
    .Bind(builder.Configuration.GetSection(BunnyOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.CdnBaseUrl), "Bunny:CdnBaseUrl is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.LocalImagesBasePath), "Bunny:LocalImagesBasePath is required.")
    .ValidateOnStart();
builder.Services.AddContentPipeline(builder.Configuration, builder.Environment);

builder.Services.AddMemoryCache();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("ranking-engagement", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});
builder.Services.AddSingleton<IImagePathNormalizer, ImagePathNormalizer>();
builder.Services.AddSingleton<IImageUrlService, ImageUrlService>();
builder.Services.AddSingleton<IMapPngService, MapPngService>();
builder.Services.AddSingleton<LegacyRedirectService>();
builder.Services.AddHttpClient<BunnyImageSyncService>();
builder.Services.AddTransient<BunnyImageSyncRunner>();


builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
    else
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions => sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null));
    }
});


builder.Services.AddScoped<IStateService, StateService>();
builder.Services.AddSingleton<IZipCodeService, ZipCodeService>();
builder.Services.AddSingleton<IAreaCodeService, AreaCodeService>();
builder.Services.AddScoped<IStateHubContentService, StateHubContentService>();
builder.Services.AddScoped<ISymbolCanonicalService, SymbolCanonicalService>();

builder.Services.AddScoped<IMottoService, MottoService>();
builder.Services.AddScoped<INicknameService, NicknameService>();
builder.Services.AddScoped<IFlowerService, FlowerService>();
builder.Services.AddScoped<IFlagService, FlagService>();
builder.Services.AddScoped<ITreeService, TreeService>();
builder.Services.AddScoped<IMammalService, MammalService>();
builder.Services.AddScoped<IColorService, ColorService>();
builder.Services.AddScoped<IDinosaurService, DinosaurService>();
builder.Services.AddScoped<IBeverageService, BeverageService>();
builder.Services.AddScoped<ILicensePlateService, LicensePlateService>();
builder.Services.AddScoped<ISealService, SealService>();
builder.Services.AddScoped<ISoilService, SoilService>();
builder.Services.AddScoped<IFossilService, FossilService>();
builder.Services.AddScoped<ISportService, SportService>();
builder.Services.AddScoped<IDanceService, DanceService>();
builder.Services.AddScoped<ISongService, SongService>();
builder.Services.AddScoped<IInsectService, InsectService>();
builder.Services.AddScoped<IMineralService, MineralService>();
builder.Services.AddScoped<IAmphibianService, AmphibianService>();
builder.Services.AddScoped<IFishService, FishService>();
builder.Services.AddScoped<IReptileService, ReptileService>();
builder.Services.AddScoped<IFoodService, FoodService>();
builder.Services.AddHostedService<IndexNowBackgroundService>();


builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IBorderService, BorderService>();
builder.Services.AddScoped<IStateAbbreviationContentService, StateAbbreviationContentService>();
builder.Services.AddScoped<ISurnamesService, SurnamesService>();
builder.Services.AddScoped<IRankingsContentService, RankingsContentService>();
builder.Services.AddScoped<RankingHistoryService>();
builder.Services.AddSingleton<RankingDirectoryService>();
builder.Services.AddSingleton<StateRankIndexService>();
builder.Services.AddScoped<IListingsContentService, ListingsContentService>();
builder.Services.AddScoped<ICollectionsContentService, CollectionsContentService>();
builder.Services.AddSingleton<CollectionsDirectoryService>();
builder.Services.AddScoped<INationalSymbolsContentService, NationalSymbolsContentService>();
builder.Services.AddScoped<ILatestContentRailService, LatestContentRailService>();
builder.Services.AddScoped<USASymbol.Services.Interface.IParkService, USASymbol.Services.Content.ParkService>();




builder.Services.AddScoped<IBirdService, BirdService>();
builder.Services.AddScoped<IFirearmService, FirearmService>();
builder.Services.AddScoped<IComparisonStatsService, ComparisonStatsService>();
builder.Services.AddScoped<IComparisonService, ComparisonService>();
builder.Services.AddScoped<IStateMatchService, StateMatchService>();
builder.Services.AddScoped<IStateLivingService, StateLivingService>();
builder.Services.AddScoped<ICountyService, CountyService>();
builder.Services.AddSingleton<INormalizer, StateMatchNormalizer>();
builder.Services.AddSingleton<IStateMatchOgImageService, StateMatchOgImageService>();
builder.Services.AddSingleton<QuizService>();
builder.Services.AddSingleton<StateSymbolQuizBuilder>();
builder.Services.AddSingleton<USASymbol.Services.IQuizShareImageService, USASymbol.Services.QuizShareImageService>();
builder.Services.AddScoped<IParkService, ParkService>();
builder.Services.AddScoped<ISoilService, SoilService>();
builder.Services.AddScoped<IFossilService, FossilService>();
builder.Services.AddScoped<ISportService, SportService>();
builder.Services.AddScoped<IStateAbbreviationContentService, StateAbbreviationContentService>();



builder.Services.AddScoped<ISymbolService, YamlParse>();
builder.Services.AddScoped<USASymbol.Services.SymbolContextService>();
builder.Services.AddSingleton<YamlContentLoader>();
builder.Services.AddScoped<SitemapBuilder>();
builder.Services.AddScoped<SitemapCacheService>();
builder.Services.AddResponseCaching();
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("SymbolDetail", policy => policy
        .Expire(TimeSpan.FromHours(6))
        .SetVaryByQuery("*")
        .Tag("symbol-detail"));
});
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var isImageSyncCommand = args.Any(x =>
    string.Equals(x, "--sync-bunny-images", StringComparison.OrdinalIgnoreCase));
var rebuildBunnyImageManifest = args.Any(x =>
    string.Equals(x, "--rebuild-bunny-image-manifest", StringComparison.OrdinalIgnoreCase));

// Format numbers and dates as en-US on every server (a ru-RU dev machine printed "65 758" and "327,5").
{
    System.Globalization.CultureInfo siteCulture;
    try { siteCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US"); }
    catch (System.Globalization.CultureNotFoundException) { siteCulture = System.Globalization.CultureInfo.InvariantCulture; }
    System.Globalization.CultureInfo.DefaultThreadCurrentCulture = siteCulture;
    System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = siteCulture;
    System.Globalization.CultureInfo.CurrentCulture = siteCulture;
    System.Globalization.CultureInfo.CurrentUICulture = siteCulture;
}

var app = builder.Build();

// Build the state -> rankings index in the background so the first ranking page is not slowed down.
app.Lifetime.ApplicationStarted.Register(() => _ = Task.Run(() => app.Services.GetRequiredService<StateRankIndexService>().WarmUpAsync()));

if (isImageSyncCommand)
{
    using var scope = app.Services.CreateScope();
    var runner = scope.ServiceProvider.GetRequiredService<BunnyImageSyncRunner>();
    var exitCode = await runner.RunAsync(rebuildBunnyImageManifest, CancellationToken.None);
    Environment.ExitCode = exitCode;
    return;
}

app.UseForwardedHeaders();

app.Use(async (context, next) =>
{
    MarkdownExtensions.ResetAutoLinkContext(context.Request.Path.Value);
    await next();
});





app.MapGet("/sitemap.xml", async (SitemapCacheService cache) =>
{
    var xml = await cache.GetSitemapIndexAsync();
    return Results.Content(xml, "application/xml");
});

app.MapGet("/llms.txt", (IWebHostEnvironment env) =>
    Results.Text(USASymbol.Helpers.LlmsTxtBuilder.Build(env.ContentRootPath), "text/plain; charset=utf-8"));

app.MapGet("/sitemap-main.xml", async (SitemapCacheService cache) =>
{
    var xml = await cache.GetMainSitemapAsync();
    return Results.Content(xml, "application/xml");
});

app.MapGet("/sitemap-compare.xml", async (SitemapCacheService cache) =>
{
    var xml = await cache.GetCompareSitemapAsync();
    return Results.Content(xml, "application/xml");
});

app.MapGet("/sitemap-images.xml", async (SitemapCacheService cache) =>
{
    var xml = await cache.GetImageSitemapAsync();
    return Results.Content(xml, "application/xml");
});





// ads.txt is hosted and kept current by Journey (Mediavine). One direct 301 from any host
// (bare/www, http/https) — must run before host normalization so there is no second hop.
app.Use(async (context, next) =>
{
    if (string.Equals(context.Request.Path.Value, "/ads.txt", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect(
            "https://adstxt.journeymv.com/sites/caff0b5b-639b-4c21-b511-f3a7f23a9f21/ads.txt",
            permanent: true);
        return;
    }

    await next();
});

app.Use(async (context, next) =>
{
    var request = context.Request;
    var path = request.Path.ToString();
    var isFileRequest = Path.HasExtension(path);
    var forceHttps = !app.Environment.IsDevelopment();

    if (request.Host.Host.EndsWith(".azurewebsites.net", StringComparison.OrdinalIgnoreCase))
    {
        var newUrl = $"https://usasymbol.com{request.Path}{request.QueryString}";
        context.Response.Redirect(newUrl, permanent: true);
        return;
    }

    var normalizedHost = request.Host.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase)
        ? request.Host.Host[4..]
        : request.Host.Host;
    var normalizedPath = path;

    if (normalizedPath.Length > 1 && normalizedPath.EndsWith("/"))
    {
        normalizedPath = normalizedPath.TrimEnd('/');
    }

    if (!isFileRequest && normalizedPath != normalizedPath.ToLowerInvariant())
    {
        normalizedPath = normalizedPath.ToLowerInvariant();
    }

    var needsRedirect =
        (forceHttps && !request.IsHttps) ||
        !string.Equals(request.Host.Host, normalizedHost, StringComparison.Ordinal) ||
        !string.Equals(path, normalizedPath, StringComparison.Ordinal);

    if (!needsRedirect)
    {
        await next();
        return;
    }

    var redirectHost = request.Host.Port.HasValue
        ? new HostString(normalizedHost, request.Host.Port.Value)
        : new HostString(normalizedHost);
    var redirectUrl = UriHelper.BuildAbsolute(
        forceHttps ? "https" : request.Scheme,
        redirectHost,
        PathString.Empty,
        new PathString(normalizedPath),
        request.QueryString);

    context.Response.Redirect(redirectUrl, permanent: true);
});

app.Use(async (context, next) =>
{
    var redirects = context.RequestServices.GetRequiredService<LegacyRedirectService>();
    if (redirects.TryResolve(context.Request.Path, out var target))
    {
        context.Response.Redirect(target + context.Request.QueryString, permanent: true);
        return;
    }

    await next();
});


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("Startup");

    if (!app.Environment.IsDevelopment())
    {
        // Azure SQL is a real persistent server, so schema changes must go through EF Core
        // migrations (dotnet ef migrations add ...) rather than EnsureCreated, which would
        // otherwise never alter an already-existing database and risks being reset by hand.
        await context.Database.MigrateAsync();
    }
    else
    {
        await context.Database.EnsureCreatedAsync();

        // EnsureCreated never alters an existing local SQLite file, so add tables introduced later.
        await context.Database.ExecuteSqlRawAsync(
            "CREATE TABLE IF NOT EXISTS QuizEvents (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, QuizSlug TEXT NOT NULL, Mode TEXT NOT NULL, " +
            "EventType TEXT NOT NULL, QuestionKey TEXT NULL, IsCorrect INTEGER NULL, Choice TEXT NULL, CreatedAt TEXT NOT NULL)");
        try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE QuizEvents ADD COLUMN Choice TEXT NULL"); } catch { /* column already there */ }

        await context.Database.ExecuteSqlRawAsync(
            "CREATE TABLE IF NOT EXISTS RankingEngagements (" +
            "Id INTEGER PRIMARY KEY AUTOINCREMENT, Category TEXT NOT NULL, RankingSlug TEXT NOT NULL, " +
            "VisitorHash TEXT NOT NULL, ViewCount INTEGER NOT NULL, FirstViewedAt TEXT NOT NULL, " +
            "LastViewedAt TEXT NOT NULL, Reaction TEXT NULL, FirstReactedAt TEXT NULL, LastReactedAt TEXT NULL, " +
            "ReactionChangeCount INTEGER NOT NULL, CreatedAt TEXT NOT NULL, UpdatedAt TEXT NOT NULL)");
        await context.Database.ExecuteSqlRawAsync(
            "CREATE UNIQUE INDEX IF NOT EXISTS IX_RankingEngagements_Category_RankingSlug_VisitorHash " +
            "ON RankingEngagements (Category, RankingSlug, VisitorHash)");
        await context.Database.ExecuteSqlRawAsync(
            "CREATE INDEX IF NOT EXISTS IX_RankingEngagements_Category_RankingSlug_Reaction " +
            "ON RankingEngagements (Category, RankingSlug, Reaction)");
        await context.Database.ExecuteSqlRawAsync(
            "CREATE INDEX IF NOT EXISTS IX_RankingEngagements_LastViewedAt ON RankingEngagements (LastViewedAt)");
    }

    // DbSeeder is the source of truth for reference data. Run it after every
    // migration so persistent production databases receive the same content
    // updates as a newly-created local database.
    logger.LogInformation("Synchronizing database reference data.");
    await DbSeeder.SeedAsync(context);
    logger.LogInformation(
        "Database reference data synchronized. States: {StateCount}, Symbols: {SymbolCount}, Categories: {CategoryCount}",
        await context.States.CountAsync(),
        await context.Symbols.CountAsync(),
        await context.SymbolCategories.CountAsync());

    // Warms the rankings directory metadata cache before traffic arrives, so the
    // first visitor to /rankings never pays the cost of scanning hundreds of
    // YAML files (that scan previously ran on the first request instead).
    var rankingDirectory = scope.ServiceProvider.GetRequiredService<RankingDirectoryService>();
    var rankingCategories = await rankingDirectory.GetCategoriesAsync();
    logger.LogInformation("Ranking directory cache warmed. Categories: {CategoryCount}, Rankings: {RankingCount}",
        rankingCategories.Count, rankingCategories.Sum(c => c.Entries.Count));

    var collectionsDirectory = scope.ServiceProvider.GetRequiredService<CollectionsDirectoryService>();
    var collectionsCategories = await collectionsDirectory.GetCategoriesAsync();
    logger.LogInformation("Collections directory cache warmed. Categories: {CategoryCount}, Collections: {CollectionCount}",
        collectionsCategories.Count, collectionsCategories.Sum(c => c.Entries.Count));

    // Resolve "/states/{state}/{type}" auto-link targets to canonical symbol URLs once.
    var stateService = scope.ServiceProvider.GetRequiredService<IStateService>();
    var symbolCanonical = scope.ServiceProvider.GetRequiredService<ISymbolCanonicalService>();
    var canonicalSymbolUrls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    foreach (var state in await stateService.GetAllStatesAsync())
    {
        foreach (var type in MarkdownExtensions.AutoLinkSymbolTypes)
        {
            var symbol = await symbolCanonical.ResolveCanonicalSymbolAsync(state, type);
            if (symbol != null)
                canonicalSymbolUrls[$"/states/{state.Slug}/{type}"] = symbol.ToSymbolUrl(state.Slug);
        }
    }
    MarkdownExtensions.SetCanonicalSymbolUrls(canonicalSymbolUrls);
    logger.LogInformation("Auto-link symbol URLs resolved: {Count}", canonicalSymbolUrls.Count);
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseResponseCompression();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute("/Error/{0}");

if (!app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments("/print"))
        {
            context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        }

        await next();
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            var path = ctx.Context.Request.Path;
            var cacheControl = path.StartsWithSegments("/ads.txt") || path.StartsWithSegments("/llms.txt")
                ? "public,max-age=3600"
                : "public,max-age=31536000,immutable";

            ctx.Context.Response.Headers.Append("Cache-Control", cacheControl);
        }
    });
}
else
{
    app.UseStaticFiles();
}

app.UseResponseCaching();
app.UseRouting();
app.UseRateLimiter();
app.UseOutputCache();

bool pipelineEnabled;
using (var scope = app.Services.CreateScope())
{
    var contentPipelineAccess = scope.ServiceProvider.GetRequiredService<ContentPipelineAccessService>();
    pipelineEnabled = contentPipelineAccess.IsEnabled();
}

app.Use(async (context, next) =>
{
    if (!pipelineEnabled && context.Request.Path.StartsWithSegments("/pipeline"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});

app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "quizzes",
    pattern: "quizzes/{slug}",
    defaults: new { controller = "Quiz", action = "Details" });

app.MapControllerRoute(
    name: "quizzesRoot",
    pattern: "quizzes",
    defaults: new { controller = "Quiz", action = "Index" });


app.MapControllerRoute(
    name: "collectionsDetail",
    pattern: "collections/{group}/{slug}",
    defaults: new { controller = "Collections", action = "Detail" });

app.MapControllerRoute(
    name: "collectionsGroup",
    pattern: "collections/{group}",
    defaults: new { controller = "Collections", action = "Group" });

app.MapControllerRoute(
    name: "collectionsHub",
    pattern: "collections",
    defaults: new { controller = "Collections", action = "Index" });


app.MapControllerRoute(
    name: "rankingsDetail",
    pattern: "rankings/{category}/{slug}",
    defaults: new { controller = "Rankings", action = "Detail" });

app.MapControllerRoute(
    name: "rankingsCategory",
    pattern: "rankings/{category}",
    defaults: new { controller = "Rankings", action = "Category" });

app.MapControllerRoute(
    name: "rankingsHub",
    pattern: "rankings",
    defaults: new { controller = "Rankings", action = "Index" });


app.MapControllerRoute(
    name: "stateMap",
    pattern: "states/{slug}/map",
    defaults: new { controller = "State", action = "Map" });

app.MapControllerRoute(
    name: "state",
    pattern: "states/{slug}",
    defaults: new { controller = "State", action = "Index" });

app.MapControllerRoute(
    name: "symbol",
    pattern: "states/{stateSlug}/{symbolType}",
    defaults: new { controller = "Symbol", action = "Detail" });

app.MapControllerRoute(
    name: "symbolListing",
    pattern: "symbols/{type}",
    defaults: new { controller = "Symbol", action = "Listing" });


app.MapControllerRoute(
    name: "compareHub",
    pattern: "compare-states",
    defaults: new { controller = "Compare", action = "Hub" });

app.MapControllerRoute(
    name: "compareMetric",
    pattern: "compare/{pair:regex(^.+-vs-.+$)}/{metric}",
    defaults: new { controller = "Compare", action = "Metric" });

// category alternation must mirror ComparisonMetricsConfig.GroupOrder — update both if a category is ever added/removed
app.MapControllerRoute(
    name: "categoryPair",
    pattern: "compare/{category:regex(^(demographics|economy|jobs|quality-of-life|climate|housing|retirement|taxes|politics|laws|geography|health|safety|education|disasters|culture|infrastructure)$)}/{pair:regex(^.+-vs-.+$)}",
    defaults: new { controller = "Compare", action = "CategoryPair" });

app.MapControllerRoute(
    name: "compareOverview",
    pattern: "compare/{pair:regex(^.+-vs-.+$)}",
    defaults: new { controller = "Compare", action = "Overview" });

app.MapControllerRoute(
    name: "categoryHub",
    pattern: "compare/{category:regex(^(demographics|economy|jobs|quality-of-life|climate|housing|retirement|taxes|politics|laws|geography|health|safety|education|disasters|culture|infrastructure)$)}",
    defaults: new { controller = "Compare", action = "CategoryHub" });

app.MapControllerRoute(
    name: "guides",
    pattern: "guides",
    defaults: new { controller = "StateGuides", action = "Index" });

app.MapControllerRoute(
    name: "stateBorders",
    pattern: "states/{stateSlug}/borders",
    defaults: new { controller = "StateGuides", action = "Borders" });

app.Run();

