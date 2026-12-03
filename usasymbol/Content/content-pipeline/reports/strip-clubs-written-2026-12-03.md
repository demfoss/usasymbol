# Strip clubs ranking — 2026-12-03

Completed `Content/rankings/economy/strip-clubs-by-state.yml` from a captured directory listing, with 50 state rows and verified contextual reporting. This completes the strip-clubs source-removal item recorded in PLAN.md on 2026-11-10.

- Exact counts and provenance are retained in `Content/content-pipeline/data/strip-clubs-2026-12-03.json`, including the captured HTML SHA-256 and population references.
- State rows total 1,602 entries; the published national total of 1,609 includes seven D.C. entries. D.C. is excluded from state ranks. Vermont has zero directory entries, based on the exhaustive country listing, rather than an asserted official licensing census.
- All state values, competition ranks, per-million calculations, the secondary top-ten table, prose limits, image associations, and related links passed the focused audit. Public HTML returned HTTP 200 and contains no adult-directory name or link.
- At the owner's explicit request, public source links were omitted. Verification references remain in the internal data file. No active club is named or linked in the page. This is the owner's exception to the prompt's public source requirements.
- Hero and both full-width section photographs loaded in Chrome at 1440px and 390px. No horizontal overflow; both section photographs occupy the article width. Screenshots and browser results are in the ignored `tmp/rankings-dec03` directory.
- Bunny sync: 11,306 scanned, two map images uploaded, 11,304 unchanged, zero failed. Existing photographs were already synchronized.
- Shared checks passed: 1,500 ranking presentation checks and 3,125 takeaway assertions across 943 loaded rankings. The first presentation build encountered a lock from our preview server; after stopping that server, the check passed.
- The unrelated `prostitution-laws-by-state.yml` draft remains excluded from this completed update.
