# Claude Desktop and Datadog RUM · technical report

[Русский](../research/report.md)

**krionix · December 15–17, 2026 · Static review of Windows package 19.9903.1.0**

[Article](../README.md) · [Methods](method.md) · [Evidence](evidence_index.md) · [Corrections](corrections_stage_2.md)

## What is established

The installed Electron package includes a local web application. The profile also contained JavaScript downloaded from Anthropic. A Datadog frame in an error stack shows code execution. Neither a stack frame nor a cached file identifies the destination of a particular network request. The downloaded code can change independently of the installed package. [Build comparison](build_comparison.md)

Both copies contain a production configuration for service `claude-ai` on US5. The inspected Datadog Browser SDK identifies itself as a modified 7.6.0 build. Its settings enable resources, long tasks and manual views. Automatic interaction tracking is off. Sampling admits all otherwise eligible sessions. The separate SDK telemetry rate and replay sampling rate are zero. [Configuration](configuration.txt)

## Following an event through the code

1. An application call supplies a name and explicit attributes. A search result event includes a result count and an empty-result flag. The name alone says little about what the fields contain. [Examples](evidence/E-031_event_calls.txt)
2. A wrapper checks whether telemetry is disabled and applies event-specific rules. It may add timing data and call the SDK. Application code can also record a separate first-party action. [Wrapper](evidence/E-030_az_wrapper.txt)
3. The app can attach user, organization and view context. The selected ID depends on the active host. A path through the web client may add screen state, route templates, language and rendering diagnostics. [Identity](account_linking.md)
4. Consent gates initialization. A queue can hold calls while the adapter is unavailable. Reading a preference, granting permission and delivering an event are separate operations. [Consent](consent_decision_matrix.md)
5. A pre-send handler drops or edits selected fields and events. Which properties survive depends on event type, value and runtime settings. [Data categories](data_categories.md)
6. The code can choose a Datadog intake host or a relative Anthropic endpoint. Retry conditions can trigger fallback. The selected route, actual body, receipt and any further processing remain unknown. [Delivery](evidence/E-039_rum_route.txt)

## Counts and corrections

The initial catalog contains 341 records across three groups. The December 17 replication recovered the original 161 literal names and 185 call sites. It also exposed a naming collision. The broader import-aware check identified 423 candidate names at 497 sites. Neither number counts events actually sent. [Event catalog](events_catalog.md) · [Reference counts](../tools/reference.csv)

The managed setting for essential telemetry applies to a particular deployment scope. A label in the endpoint registry cannot show which controls a subscriber saw. [Managed controls](essential_telemetry.md)

## Remaining questions

The static evidence supports the ability to correlate activity with identifiers. We cannot quantify actual collection or infer intent from that capability. The largest open questions concern the active consent state, persistence of identifiers, fields received by each party and discoverability of controls. A separate controlled test with synthetic data would be needed to observe those behaviors. No live account or network test was performed during this review.
