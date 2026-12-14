# USA Symbol — redesign spec for symbol DETAIL and symbol LIST pages

**For:** an AI coding agent (Claude Code) working in the usasymbol.com repository.
**Stack:** ASP.NET Core MVC, Razor views/partials, YAML-driven content, Entity Framework, Azure App Service.
**Mockups (source of truth for layout):** canvas https://claude.ai/artifact/RqrRP8FAgPowNJkef1pb4j
- `Symbol detail — universal template` (switch Bird / Motto / Soil at the top of the artboard)
- `Symbol list — universal template` (State Mottos example)

Two templates cover ~1,000 detail pages and ~40 list pages. Every change below is made **once in the shared view/partials**, never per page.

---

## 0. Hard rules (do not break)

1. **YAML:** keep the `sections` key exactly as it is — do not rename or restructure it. Copy YAML structure from existing examples; do not invent new schemas beyond the fields listed in §5. Use only Font Awesome icons, never emoji.
2. **No content rewrite.** Do not change article text, facts or dates. This task is layout, components, data wiring and bug fixes. Where text must be shortened, move it (collapse, link) — don't delete facts.
3. **Everything server-rendered.** Tables, facts, FAQ answers and "shared with" lists must be in the HTML response. JS may only enhance (filters, sort, map clicks, audio).
4. **All counts and summaries are computed from YAML**, never typed into text (see bugs B9, B10).
5. Work **one page type at a time**, check it on the test URLs in §8, then roll out.

---

## 1. Bugs to fix first (seen on the live site)

| # | Bug | Where seen | Fix |
|---|-----|-----------|-----|
| B1 | Sidebar blocks render **twice** ("State Symbols", "Across the states", "Also the bird of") | `/states/illinois/bird/northern-cardinal` | Find the duplicate partial call in the detail layout; render each rail block once. |
| B2 | Sticky header duplicated mid-page + "Skip to content" button visible | `/symbols/mottos`, `/symbols/coats-of-arms`, `/symbols/trees` | Header must be rendered once; skip-link visually hidden until focused (`.sr-only-focusable`). |
| B3 | List table **clipped**: content column ~370px, "Year adopted" column cut off, rows wrap to 4–5 lines | `/symbols/mottos`, `/symbols/trees` | List table goes full container width (1136px), outside the 3-column grid. Wrap in `overflow-x:auto` for mobile. |
| B4 | **Missing images**: empty grey boxes for flags (Nevada…Iowa on mottos), for every tree thumbnail, for "More Hawaii symbols" | mottos, trees, Hawaii motto | Add a fallback chain: symbol image → state flag → no image (hide the slot). Never render an empty grey box. Log missing assets to a report (see §7). |
| B5 | **"Also the bird of" lists different species** (Idaho/Nevada = Mountain Bluebird, Connecticut = American Robin on the Eastern Bluebird page) | `/states/new-york/bird/eastern-bluebird` | "Shared with" = states whose symbol has the **same canonical id/scientific name** only. Different species may appear in a separate, labeled "Related" line. |
| B6 | **TOC items irrelevant to the type**: "Habitat" on a motto and a soil page, "Hawaii State"/"Mississippi State" items | Hawaii motto, Mississippi soil | TOC is generated from the sections that actually render on the page (see §3.3). |
| B7 | **Audio broken**: player shows 0:00 / 0:00; Illinois shows only an MP3 link | NY bluebird, Illinois cardinal | Verify file URL and MIME; if the file is missing, hide the audio block entirely. |
| B8 | **Quiz blocks**: show "0 / 5", need JS, and are off-topic (state rock question on a license-plate page) | Illinois, Indiana | Replace the inline quiz with a one-line CTA to the **same category** quiz (e.g. "State Birds Quiz →"). No inline quiz. |
| B9 | **Contradicting data**: list says earliest motto "1662 Connecticut"; Hawaii page sidebar says "Oldest: Massachusetts (1775)" | `/symbols/mottos` vs Hawaii motto | Compute "earliest/oldest/newest" with one shared helper from YAML. Same function on list and detail pages. |
| B10 | Hand-written summary disagrees with the table: "Latin 23 vs English 22, remaining five use Hawaiian, French, Spanish, Italian, Chinook" — but the table shows California = Greek | `/symbols/mottos` | Generate the sentence from computed counts by `language`. |
| B11 | Key-takeaway values wrapped in quotes: `"1662"`, `"2006"` | mottos, coats of arms | Render values raw. Delete the "Key takeaways" card heading that repeats the H1. |
| B12 | **Wrong hero image**: soil page shows a forest lake; coats-of-arms list shows state **seals** for states without a coat of arms | Mississippi soil, coats of arms | Add `image_kind` check (§5). If the image is not of the symbol itself, don't use it as hero. Coats-of-arms table: show "No official coat of arms" instead of a seal image. |
| B13 | Empty ad containers leave 300–400px white gaps ("• • •" loaders) | every page | Ad slots get fixed height and collapse when unfilled (§6). |
| B14 | "You might also like" shows casinos, Bigfoot, capitals on a bird page | Illinois, NY, Indiana | Replace with same-category or same-state links (§3.2 rail + prev/next). |
| B15 | Stray "Symbolic Meaning" label with no heading | Illinois | Remove the orphan label. |
| B16 | Screenshot of the Illinois page captured fully black | Illinois | Check for a full-screen overlay/modal or a lazy-load container that never resolves during capture (consent banner, video ad overlay). Page must render without user interaction. |

---

## 2. Global layout decisions (both templates)

- **Remove the left sidebar** (round photo + repeated title + vertical TOC). Replace with horizontal anchor tabs under the hero (`_AnchorTabs`).
- **Remove "Explore more"** (State Rankings / Collections / Compare / Last Names) from these pages.
- **Two columns max:** main 760px + rail 300px. Body text measure 65–80 characters (today it is ~40).
- Hero = light background (`#F4F7FA`), no navy block. Fonts: Newsreader 600 headings, Public Sans body. Colors: navy `#0E2240`, gold `#E2B45A`, text-accent `#8A5A0F`.
- Every page shows: breadcrumb → eyebrow → H1 → one-sentence answer → facts → "Reviewed by · Updated · Cite this page".
- One H1. No H2 repeats the H1 ("Hawaii State Motto" H2 under "Hawaii State Motto" H1 → delete).

---

## 3. DETAIL template (`/states/{state}/{category}/{slug}`)

### 3.1 Section order (main column)

1. **Hero** (`_SymbolHero`)
   - Eyebrow: `{State} · State {category} · since {year}`
   - H1: `{State} State {Category}: {Name}` (motto: `{State} State Motto`)
   - Scientific name (italic) if present
   - Lead: one sentence, the answer (from YAML `summary`)
   - Facts table: **max 5 rows**, keys defined per type (§5 `facts`)
   - Right side — hero visual by `hero_visual`:
     - `photo` → real photo of the symbol, 4:3, ≥1200px, caption + credit
     - `quote` → motto/slogan wording card (original + English), no photo
     - `diagram` → type partial (e.g. `_SoilProfile.cshtml`)
   - Byline row: reviewer, updated date, Cite
2. **Anchor tabs** — generated from rendered sections only (B6)
3. **In brief** — existing `in brief` paragraph, unchanged
4. **Type module** (`_SymbolTypeModule`) — "{Name} at a glance": 3–5 key/value rows from `type_facts`, plus the type extra:
   - bird → audio (if file exists)
   - motto/slogan → word-by-word gloss table
   - soil → `_SoilProfile` + `_CountyMap`
   - fossil/rock/gem → Leaflet map if `has_verified_locality`
   - flag/seal → Download SVG/PNG + printable coloring page
5. **History** — existing section(s)
6. **Ad slot** (in-content, 250px fixed)
7. **Meaning / Why chosen** — existing section(s)
8. **Shared with other states** (`_SharedWith`) — ONE block replacing three ("Also the bird of" + rail "Also the bird of" + "Other mottos in the West"). Same canonical symbol only (B5). Link: "All 50 state {category} →".
9. **Quick answers** — existing FAQ, accordion, `FAQPage` JSON-LD
10. **Sources** — compact list + "Report an error"
11. **Prev / next** symbol of the same state

**Delete from the detail template:** left sidebar, "Symbolic meaning" big quote box, mid-content "More {State} symbols" strip, inline quiz (→ one-line CTA in rail), "You might also like", duplicate reviewer box at the bottom (keep the hero byline + Sources).

### 3.2 Rail (300px)

1. "More {State} symbols" — 5 items with image (fallback chain B4) + "All {State} symbols →"
2. "Across the states" mini tile map (`_StateTileMap` small): current state gold, states with the **same** symbol navy, others grey. One-line note under it, computed.
3. Category quiz CTA (one line)
4. Sticky ad 300×600

### 3.3 Section registry

Create `SymbolSectionRegistry` (C#) that maps a symbol `type` to the ordered list of section partials. TOC tabs are built from the sections that rendered. Example:

```csharp
["bird"]   = [Hero, InBrief, TypeModule(Audio), History, Ad, Meaning, SharedWith, Faq, Sources, PrevNext],
["motto"]  = [Hero(Quote), InBrief, TypeModule(Gloss), History, Ad, Meaning, SharedWith(Language), Faq, Sources, PrevNext],
["soil"]   = [Hero(Diagram), InBrief, TypeModule(SoilProfile, CountyMap), History, Ad, Meaning, SharedWith(Region), Faq, Sources, PrevNext],
```

---

## 4. LIST template (`/symbols/{category}`)

### 4.1 Section order

1. **Hero** (full width, two parts)
   - Left: breadcrumb, H1 `State {Category}: All 50 States` (or "Fifteen states…" when not all have one), lead sentence, **3–4 computed stat tiles** (e.g. mottos: Latin / English / Other languages / Shortest), source · N entries · updated.
   - Right: `_StateTileMap` colored by the category **facet** (§5 `list_facet`): mottos → language, trees → genus (pine / oak / maple / other), coats of arms → has official coat (yes/no). Click a state → preview under the map + highlight its row.
2. **Toolbar**: search, facet chips (same facet as the map), count, CSV, Cite.
3. **Table — full container width** (fixes B3). Columns per type (§5 `list_columns`). Each row links to the detail page. Image column only if ≥90% of rows have a real image; otherwise flag only.
4. Two columns below the table: main + rail.
   - In-content ad (250px fixed)
   - **2–3 short editorial sections, ≤120 words each.** The current long essays (e.g. trees: "Pine Trees Lead the Pack", "Maples and Oaks", "Record-Breaking", "Trees That Tell a State's Story", "Trees Under Threat", "State Trees by Family" — ~3,000 words) move to their own collection pages and are linked from here.
   - Quick answers (computed where possible)
   - Methodology & sources (compact)
   - Rail: related lists + category quiz CTA + sticky ad.

**Delete from the list template:** "Key takeaways" card that repeats the H1 (B11), "Explore more" sidebar, left sidebar, the plain single-color map, "Cards" view as default (keep as optional toggle, table is default).

---

## 5. YAML / model additions (add fields; do not restructure `sections`)

```yaml
type: bird                 # bird | motto | soil | flag | seal | tree | ... (already exists?)
canonical_id: sialia-sialis   # used for "shared with" matching (B5)
hero_visual: photo         # photo | quote | diagram
image_kind: symbol         # symbol | landscape | stock — only "symbol" may be a hero (B12)
facts:                     # max 5, shown in hero
  - { label: Adopted, value: "May 18, 1970" }
  - { label: Law, value: "N.Y. State Law Sec. 78" }
type_facts:                # 3–5 rows for "{Name} at a glance"
  - { label: Scientific name, value: Sialia sialis }
audio_file: eastern-bluebird.mp3   # optional; block hidden if missing (B7)
```

Category-level (list) config:

```yaml
list_facet: language       # field used for map colors + filter chips
list_columns: [state, name, translation, language]
```

If these fields already exist under other names, **reuse them** and note the mapping in the PR description.

---

## 6. Ads on these templates

- Rail: related links on top, sticky 300×600 below (desktop ≥1280px only).
- One in-content slot: detail → after History; list → after the table.
- Bottom anchor ad stays.
- **Never** inside the table, between rows, or between a heading and its first paragraph.
- Every slot: fixed `min-height`, collapses (`display:none`) when unfilled — no empty gaps (B13).
- No autoplay video with sound above the middle of the page.
- Block categories Gambling and Dating in the ad network (casino ad seen on the Alabama flag page).

---

## 7. SEO and assets

- `<title>`: detail `{State} State {Category}: {Name} | USA Symbol`; list `State {Category}: All 50 States (List, Map) | USA Symbol`.
- JSON-LD: `BreadcrumbList` everywhere; `FAQPage` where FAQ exists; `ImageObject` (with license) for hero photos; `ItemList` on list pages (50 items with URLs).
- Images: file name `{state}-state-{category}-{slug}.jpg`, descriptive alt, ≥1200px, `width`/`height` attributes set (CLS).
- Add a build-time **asset report** (`/admin/missing-assets` or a console task): every symbol without an image, every state without a flag thumbnail, every `audio_file` that 404s, every hero with `image_kind != symbol`.

---

## 8. Test URLs and acceptance checklist

Test on each URL at 1440px and 390px:

- `/states/new-york/bird/eastern-bluebird`
- `/states/illinois/bird/northern-cardinal`
- `/states/hawaii/motto/ua-mau-ke-ea-o-ka-aina-i-ka-pono`
- `/states/mississippi/soil/natchez-silt-loam`
- `/states/indiana/license-plate/crossroads-of-america`
- `/symbols/mottos`
- `/symbols/trees`
- `/symbols/coats-of-arms`

A page passes when:

- [ ] No block renders twice; header renders once; skip-link hidden until focused
- [ ] No empty grey image boxes; no white gaps from empty ads
- [ ] Main text column ≥ 640px on desktop; list table full width, no clipped columns
- [ ] TOC tabs match rendered sections; no "Habitat" on non-living symbols
- [ ] "Shared with" contains only the same canonical symbol
- [ ] Counts, earliest/newest and summary sentences are identical on list and detail pages
- [ ] Audio plays or the block is absent
- [ ] No inline quiz; no "You might also like" with unrelated topics
- [ ] H1 appears once; no H2 repeats it
- [ ] All table rows and FAQ answers present in "View source"
- [ ] CLS < 0.1 in Lighthouse; LCP < 2.5s
- [ ] Screenshot of the page matches the mockup structure on the canvas

## 9. Work order

1. Fix B1–B16 (shared partials).
2. Build components: `_SymbolHero`, `_AnchorTabs`, `_SymbolTypeModule`, `_SharedWith`, `_StateTileMap` (small + large), `_AdSlot`, `_FaqAccordion`, `_SourcesBox`, `_PrevNext`, `SymbolSectionRegistry`.
3. Detail template → verify on the 5 detail URLs.
4. List template → verify on the 3 list URLs.
5. Run the asset report and attach it to the PR.
6. Roll out to all categories; spot-check 10 random pages per type.
