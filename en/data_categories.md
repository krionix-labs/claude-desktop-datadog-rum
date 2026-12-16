# Data categories after processing

[Русский](../research/data_categories.md)

[Report](report.md) · [Identity](account_linking.md) · [Filtering excerpt](evidence/E-036_beforesend_ids.txt)

| Category | Observed handling | Remaining uncertainty |
|---|---|---|
| Account or installation ID | setUser supplies id, no general usr deletion found | Which ID and which events inherited it |
| Organization, limit tier and type | Optional user context | Availability in a particular account |
| Conversation and session identifiers | Pattern checks and session_ids_reportable can affect retention | Valid UUIDs may survive. A cached default cannot establish the runtime flag |
| Project identifiers | URL templates and general rules apply | No universal project_id rule established |
| file_uuid and message_id | Explicit keys occur in code | Other filters may still act even without a dedicated branch |
| File names or contents | Upload outcomes and counts appear in some calls | No systematic file-content transfer established |
| Resource and view URLs | Templates, query allowlist, removal of credentials and fragments | Final route and parameters depend on the input |
| Errors and stacks | Some errors are discarded, some policy-denial text replaced and sensitive patterns masked | No general guarantee for arbitrary diagnostic text |
| Search and input | Result counts, buckets, timing and outcome flags | The examples do not establish query or keystroke capture |
| Code rendering | Length, lines and character class | text_repr is a class label. See [E-041](evidence/E-041_text_repr.txt) |
| View and action context | Application-defined names, timing, readiness and state | Additional dynamic attributes may be present |
| Replay | Zero sample rate in configuration | No application call starting replay was found |

These observations follow code paths up to the available client-side processing. The audit did not recover a final request body or a recipient record. A field that survives a particular check may be dropped later. An event without explicit identifiers can still acquire SDK context.
