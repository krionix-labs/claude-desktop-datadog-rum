# First-pass evidence · E-001–E-029

[Methods](method.md) · [Component hashes](versions_and_hashes.txt) · [Follow-up evidence](evidence_index.md) · [Русский](../research/stage2.md)

These are observations from the December 15–16 audit, with later corrections applied. The source identifiers refer to the original research notes. A code observation establishes that a path exists. Where execution or delivery matters, the corresponding uncertainty is stated.

| ID | Subject | Finding and limit |
|---|---|---|
| E-001 | Windows package | The installed MSIX identifies Claude Desktop 19.9903.1.0. The product executable reports 19.9903.1. Later installs may differ. |
| E-002 | Signature and file identity | The audit recorded a valid Anthropic, PBC signature for claude.exe and calculated file hashes. Signature status applies to that executable. |
| E-003 | Windows version | The OS caption and build identify Windows 11 Pro 26H2, build 26300.10251. The legacy registry name said Windows 10. |
| E-004 | Downloaded modules | Cached HTTP responses and a web log reference JavaScript from assets-proxy.anthropic.com. A stack frame includes vendor-datadog. The stack cannot identify a transmitted event. |
| E-005 | Downloaded configuration | shared-l-p-m-w-14-B2pSWTbE.js targets US5 with service claude-ai, sampling 100 and replay 0. Active runtime overrides remain unknown. |
| E-006 | Bundled configuration | The ion-dist.asar copy contains matching core settings and a handler named OFb. It can serve a different deployment mode. |
| E-007 | SDK version | Vendor comments and version strings identify modified Datadog browser-core and browser-rum-core 7.6.0. Upstream documentation alone cannot prove this build’s behavior. |
| E-008 | Startup checks | Host and route checks, telemetryOff and shell-related conditions can prevent or modify startup. The full route list remains unresolved. |
| E-009 | Downloaded consent | qS checks GPC, server metadata and analytics preferences, subject to a guard. Without preferences or a metadata object this branch denies permission. |
| E-010 | Bundled consent | D0o has a permissive fallback when the server object and saved choice are both missing. Other guards may still intervene. |
| E-011 | Cookie metadata | A metadata-only query found _dd_s and _dd_s_v2 for claude.ai and anthropic-consent-preferences for .claude.ai. No values were extracted. The records alone cannot establish consent. |
| E-012 | Consent change | The application includes setTrackingConsent and a path to not-granted on refusal. The user’s actual choice was not observed. |
| E-013 | User association | setUser provides an account or installation identifier with optional organization context. The active branch remains unknown. |
| E-014 | Other identity APIs | No direct setAccount or setUserProperty calls were located in the examined application code. Other modules may exist. |
| E-015 | Classification | The destination list labels datadog-rum essential. E-042 limits the interpretation of managed settings. |
| E-016 | Intake options | The client includes a relative /api/v2/rum path and a Datadog intake host. The selected route remains unknown. |
| E-017 | Shell override | A shellRum option can override the computed choice to not-granted and wrap the event filter. Runtime activation remains unknown. |
| E-018 | Event filtering | The code can discard matching resources and selected errors. The material contains no final payload. |
| E-019 | URL handling | Path templates and a query allowlist limit URL content. The exact values surviving a particular run are unknown. |
| E-020 | Identifier handling | The filter recognizes certain patterns and keys. E-036 documents conditional treatment of conversation identifiers. |
| E-021 | Error handling | The code can replace policy-denial text and redact some sensitive strings. Comprehensive free-text removal was not established. |
| E-022 | Additional context | Application code adds route, interface state and performance context. The exact field set varies by event. |
| E-023 | Actions and views | Calls include addAction and startView. The initial text count of 161 names includes a binding collision explained in the methods. |
| E-024 | Storage limits | A raw string match for us5 in IndexedDB does not establish a Datadog database. Cookie records provide stronger evidence of local state. |
| E-025 | Initialization | Highly likely given the configuration, log stack and stored metadata. A specific active, sampled session was not established. |
| E-026 | Transmission | Unknown. The audit did not capture an outbound RUM request, its payload or receipt by Datadog. |
| E-027 | Independent web updates | Different module names were present under the same desktop package version. An installed version alone cannot pin web code. |
| E-028 | Managed settings | The schema includes separate telemetry keys. Availability in a personal desktop account is unverified. |
| E-029 | Replay | No application call starting replay was found in the examined set. SDK capabilities and actual use are separate questions. |
