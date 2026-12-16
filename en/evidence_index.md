# Evidence guide

[E-001–E-029](stage2.md) · [Technical report](report.md) · [Русский](../research/evidence_index.md)

These excerpts were shortened and formatted for review. Ellipses can indicate omitted code or JavaScript spread syntax. SHA-256 values refer to source components. Some cards combine sources and provide hashes only for the named components.

| ID | Topic | What the code supports |
|---|---|---|
| [E-030](evidence/E-030_az_wrapper.txt) | Action wrapper | The wrapper can call addAction and, when duration is present, addTiming. Si and oV can suppress actions. Immediate delivery still has guards. Check each local binding before attributing a call. |
| [E-031](evidence/E-031_event_calls.txt) | Literal calls | 185 literal call sites in the original sample yield 161 names. The 18 dynamic expressions do not resolve to a fixed list. The separate import check identifies a collision in shared-3. |
| [E-032](evidence/E-032_consent_functions.txt) | Consent functions | Without a saved preference or metadata object the downloaded and bundled fallbacks differ. GPC blocks permission. The country lists and this profile’s values were not verified. |
| [E-033](evidence/E-033_consent_guard.txt) | Startup guard | The downloaded guard includes unreadable and held states, internal predicates and a path check. The shellRum branch can override an earlier decision. Some predicates remain unresolved. |
| [E-034](evidence/E-034_launch_read_event.txt) | Consent read | The event records an outcome and surface, optionally a previous failure. These explicit fields omit the analytics choice. Invocation cannot establish delivery. |
| [E-035](evidence/E-035_setuser.txt) | Identity | hasOwnBackend selects install_id when true and account.uuid otherwise. The local host returns true. The downloaded implementation depends on an unresolved K.D() value. clearUser is present. |
| [E-036](evidence/E-036_beforesend_ids.txt) | Identifier rules | Valid conversation UUIDs may survive a pattern check. A second filter depends on session_ids_reportable. A cached default was true, with runtime value unknown. No blanket removal of usr was found. |
| [E-037](evidence/E-037_essential_telemetry.txt) | Destination class | datadog-rum and crash reports use the essential key. The separate Anthropic telemetry entry uses the nonessential key. This mapping alone cannot determine consent or deployment. |
| [E-038](evidence/E-038_session_replay.txt) | Session Replay | Sampling is zero. SDK code supports explicit manual operation under conditions. Encoder mode disables replay. No application start call was observed in the examined modules. |
| [E-039](evidence/E-039_rum_route.txt) | Delivery route | A flag and request conditions select a relative path or the US5 intake host. Retry logic supports fallback. The route and server-side handling in a real session remain unknown. |
| [E-040](evidence/E-040_preconsent_queue.txt) | Queue and permission | The adapter queue holds up to 500 calls. The SDK has an onGrantedOnce gate. Neither excerpt establishes that an event was sent before a choice or what survives navigation. |
| [E-041](evidence/E-041_text_repr.txt) | Character class | The helper derives line count and character class. The text_repr value classifies characters. Other fields require their own review. |
| [E-042](evidence/E-042_managed_config.txt) | Managed schema | The schema lists two settings for 3p with default false and failClosedValue true. It does not show a personal subscription control or its runtime state. |
