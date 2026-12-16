# Reproducing the findings

[Русский](../research/method.md)

[Run the inspector](../tools/README.md) · [Report](report.md) · [Component hashes](versions_and_hashes.txt)

## Scope and provenance

The audit examined a Windows 11 Pro profile with Claude Desktop 19.9903.1.0 on December 15–16, 2026. Cached modules dated December 10–15. Cache dates cannot establish which bundle ran in an earlier session. The standalone Claude Code client is outside the scope.

krionix initiated the investigation. Technical analysis was performed with DeepSeek Harness. The text was prepared using OpenAI software. Editorial checks included comparing selected claims with saved tool output, recounting catalog rows and matching excerpts to the article. The project does not include raw user profiles, full logs or proprietary application archives.

## Automated replication · December 17

Use the [Windows instructions](../tools/README.md) to generate JSON and compare each row. The scanner read 6,411 JavaScript modules in ion-dist.asar and 1,320 in app.asar. Both SHA-256 digests matched the original sample.

| Method | Unique names | Call sites | Selection |
|---|---:|---:|---|
| Literal | 161 | 185 | Double-quoted az calls in index- and shared- modules |
| Linked | 423 | 497 | Local modules and direct named imports of the identified wrapper, including aliases |

The literal check reproduced every name and count in the original sample. In shared-3-ChgThgg4.js the import from shared-160-B9MDH0Nz.js renames az to RZ. Local az delegates to reportSpan. Consequently, auth.cross_account_draft_writes_refused remains in the literal catalog for reproducibility but lacks a direct RUM attribution. Its later destination remains unknown.

The import-aware check retains 160 names from the original sample. A separate check against the precise import module produced the same totals. The [union](../tools/reference.csv) contains 424 rows. Of 162 additional names found through other handlers, 42 also occur in the linked set. Matching names do not prove identical call paths.

## Manual review

1. Record the package version and compare digests. Downloaded module hashes cover decoded response bodies. Record a different build as a separate observation.
2. Inspect local JavaScript and previously downloaded web code separately. Distinguish application calls from SDK definitions. Minified symbols can change between builds.
3. Locate the service and site settings. Trace the value supplied to trackingConsent through [initial checks](evidence/E-032_consent_functions.txt) and [overrides](evidence/E-033_consent_guard.txt).
4. Follow a named call through the [wrapper](evidence/E-030_az_wrapper.txt). Review [identity](evidence/E-035_setuser.txt), [filters](evidence/E-036_beforesend_ids.txt) and [queuing](evidence/E-040_preconsent_queue.txt). We did not observe the fate of every deferred call after consent changes.
5. Compare the [route alternatives](evidence/E-039_rum_route.txt). Server-side processing cannot be established from client code alone.

The original sample covered 27 bundled modules and 30 downloaded modules. The automated scanner covers packaged JavaScript only. The cached sample is incomplete. Repeating the local count does not reproduce the historical network session.

## Confidence

**Confirmed** identifies a direct observation such as a field or branch in code. **Highly likely** and **likely** describe inferences with different levels of support. **Possible** identifies a capability or hypothesis. **Unknown** marks an unresolved question.

The log, configuration and local state make initialization highly likely. A cookie may exist before permission is granted. The audit cannot establish which request left the device, its contents or what the recipient retained. [Earlier observations](stage2.md) · [Corrections](corrections_stage_2.md)
