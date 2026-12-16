**English** · [Русский](README.ru.md)

# Claude Telemetry Inspector for Windows x64

[Research by krionix](../README.md) · [Methods](../en/method.md) · [Source and checks](Inspector.cs)

Check your installed copy of Claude Desktop for signs of telemetry. The tool runs locally without signing in or launching Claude. It requires .NET Framework 4.8 and standard Electron ASAR archives. We tested Windows 11 with Claude Desktop 19.9903.1.0.

## Run a scan

1. Extract the entire project to a writable folder. Open **tools** and double-click **Start-English.cmd**. It builds the app with the Windows compiler and launches it in English. The executable is unsigned. If local policy blocks it, ask your administrator. **Start.cmd** follows the Windows display language (Russian or English fallback). **Start-Russian.cmd** selects Russian. For a compiled executable, put `--en` or `--ru` before any other arguments.
2. Click **Scan**. The app looks for the current user's MSIX package and a local AnthropicClaude installation. If needed, use **Choose archive** to select an accessible `app.asar` or `ion-dist.asar` in the resources folder. The tool looks for both archives there. Leave WindowsApps permissions unchanged.
3. **All checks** lists the rules before the scan and shows the results afterwards. Filter by status and select a row to see which markers matched. **Locations** lists archives and modules. **Context** shows RUM settings and field names. **Events** lets you copy the original and expanded counts.
4. Use **Save report** to export HTML for reading or JSON for comparison. Review module names, events, signatures, version and hashes before sharing. Keep your logs and profile private.

Log checks are off by default. If enabled during automatic discovery, the scanner reads up to the last 4 MiB of each of `main.log` and `claude.ai-web.log` under `AppData/Local/Claude/logs`. Results identify the log and matched predefined marker. These may reflect earlier sessions. Manual archive selection disables log checks to keep installations separate.

## Interpret the results

| Status | Meaning |
|---|---|
| Detected | At least one marker matched. A setting can be present even when disabled. Check the comment for coverage gaps. |
| Not detected | The search finished without a match in the checked sources. |
| Partial | No match, and some relevant modules or an archive could not be checked. |
| Not checked | The check was disabled, the source was unavailable or the question requires evidence beyond static analysis. |

Counts include services, paths, settings, log checks and limitations. The HTML report includes the checklist. JSON stores Name, Status, Comment, Markers, Found and Missing under `Result.Checks`. Skipped checks have empty Found and Missing lists.

| Check | What a match can show | What remains unknown |
|---|---|---|
| Datadog and Anthropic | RUM settings, /api/v2/rum, /api/event_logging/, /api/frame/telemetry or /_s/telemetry | Receipt and onward forwarding |
| Sentry and Electron | Diagnostic SDK or crash handler | Contents of a crash report |
| OpenTelemetry | Library, log, metric or trace paths | Export state and destination |
| GrowthBook and Statsig | Experiment configuration or hashing settings | Participation in an experiment |
| Intercom | Support infrastructure | Widget use or message delivery |
| Segment, Amplitude, Mixpanel, PostHog, Google, FullStory, LogRocket, Clarity and Hotjar | Predefined SDK addresses or calls | Whether the reference is active, an example or an allowlist entry |
| General mechanisms | sendBeacon, analytics.track, reportSpan or ReportingObserver | Purpose, destination and payload |

These are search targets. A marker may occur in a test, library or inactive branch. An MCP catalog entry alone does not establish monitoring. The scanner cannot measure traffic or guarantee privacy.

## Reproduce the comparison

Run PowerShell 7 or Windows PowerShell 5.1 in **tools**. Use a fresh absolute output filename each time. The CLI disables log checks. To inspect another copy, append a quoted absolute resources directory after the JSON path. Exit codes are 0 for success, 1 for a read or write error and 2 for invalid arguments.

```powershell
.\build.cmd
# Optional synthetic archive test where scripts are permitted
.\test.ps1
$target = Join-Path $PWD 'audit.json'
$process = Start-Process .\ClaudeTelemetryInspector.exe -ArgumentList @('--en', '--json', ('"' + $target + '"')) -PassThru -Wait
if ($process.ExitCode -ne 0) { throw 'Scan failed' }
$result = (Get-Content $target -Raw -Encoding UTF8 | ConvertFrom-Json).Result
$result.Archives
$expected = Import-Csv ..\en\events_catalog.csv -Encoding UTF8 | Where-Object record_type -eq static_az
$expected | Where-Object { $result.Literal.($_.event_name) -ne [int]$_.call_count }
$result.Literal.PSObject.Properties.Name | Where-Object { $_ -notin $expected.event_name }
```

The last two commands print discrepancies. The test sends its temporary fixture to the Recycle Bin. Compare **both** digests with the [reference hashes](../en/versions_and_hashes.txt). Exact covers only ion-dist.asar.

The scanner reads packaged .js, .mjs and .cjs files up to 64 MiB per module and 800 MiB of JavaScript per archive. It reports skips. It excludes remote cache modules, conversations, cookie databases and network packets.

Literal searches for double-quoted az calls in index- and shared- modules. Linked locates the O11Y_INTERNALS and addAction pattern and follows direct named imports including aliases. Both use a restricted event alphabet of ASCII letters, digits, dots, hyphens and underscores. Shadowed names can cause false positives. Dynamic names, re-exports and other minification patterns can evade these heuristics.

On December 17, 2026, Literal returned 161 names at 185 call sites and Linked returned 423 at 497. The methods cover different code. The [reference table](reference.csv) combines 424 names. Zero means no match for that method. Of 162 names previously associated with other handlers, 42 also appeared in Linked. Identical names do not establish identical routes.

Run this after loading $result above. An exact match prints nothing.

```powershell
$reference = Import-Csv .\reference.csv
foreach ($item in $reference) {
    $key = $item.event
    if ([int]$result.Literal.$key -ne [int]$item.literal -or [int]$result.Linked.$key -ne [int]$item.linked) { $key }
}
@($result.Linked.PSObject.Properties.Name) + @($result.Literal.PSObject.Properties.Name) |
    Sort-Object -Unique | Where-Object { $_ -notin $reference.event }
```

## License

© 2026 krionix. The inspector, scripts, tests and user guides are available under the [MIT License](LICENSE). Include this license with redistributed builds. For reference data and third-party material, see the [project licensing guide](../LICENSE.md).
