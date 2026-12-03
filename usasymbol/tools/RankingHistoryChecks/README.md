Run from the repository root:

```text
dotnet run --project tools/RankingHistoryChecks/RankingHistoryChecks.csproj
```

With a development server at `http://127.0.0.1:5157` (or `RANKING_CHECK_URL`):

```text
node tools/RankingHistoryChecks/browser-check.mjs
```

This exercises date selection and return to latest at desktop and phone widths,
CSV/PDF exports, map/table embeds, cache separation, and missing dates. It saves
screenshots under `artifacts/ranking-history-checks/` using installed Chrome.
For an isolated development run, set `ConnectionStrings__DefaultConnection` to
`Data Source=tmp/ranking-history-check.db` and `DataProtection__KeyPath` to an
absolute workspace-local temporary folder before launching the server. The key
path override is supported only in Development; it avoids using personal keys.

Checks that real historical and current content load independently, keep their
dates and identity, reject unknown dates and path traversal, and retain all races,
party totals and pre-election data.

Ranking history is stored as complete YAML snapshots in
`Content/ranking-history/<category>/<slug>/YYYY-MM-DD.yml` (or `.yaml`). Before
updating a ranking, copy its existing content here using the old `date_modified`
as the filename. A snapshot is the page as checked on that date, not a promise
that every figure measures that calendar year. Keep earlier snapshots unchanged.
The selector appears automatically when a page has saved snapshots; latest data
remain at the original URL. `?date=YYYY-MM-DD` selects an exact saved version,
including narrative, sources, table and map. CSV, PDF and embed links retain it.
Unknown dates return 404. Archives are excluded from the live ranking catalog.

All YAML files under `Content` are included in the existing publish configuration.
