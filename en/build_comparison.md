# Bundled and downloaded code

[Русский](../research/build_comparison.md)

[Report](report.md) · [Versions and SHA-256](versions_and_hashes.txt)

The Windows MSIX contains an Electron shell and ion-dist.asar. The application also loads web modules from assets-proxy.anthropic.com. The latest group available in the local cache was dated December 14, 2026 at 21:37 UTC. A local deployment branch can use the bundled web code. We cannot assign every cached module to the same historical launch.

| Feature | Bundled | Downloaded |
|---|---|---|
| Settings | claude-ai, US5, full eligible sampling | Same core settings |
| Initial consent | D0o and Ev | qS and C5 plus s0 |
| Missing metadata without saved choice | Permissive fallback | Restrictive fallback |
| User context | mx.setUser with local host returning true in the examined object | xX.setUser with unresolved K.D() |
| Pre-send hook | OFb | Cb with similar filtering logic |
| Manual views and application actions | startView and wrapper calls | Corresponding code with different minified names |
| Event names | 161 initial literal matches, 423 import-aware candidates in expanded scan | 40 initial names and eight other names in a partial sample |
| Essential switch | Destination key and host check | Host check present |
| Delivery | US5 and relative intake alternatives | Configurable path, runtime choice unknown |
| Replay | Zero sample rate | Zero sample rate, encoder restrictions |

The SDK exposes a forced manual recording path in some modes. Encoder mode warns that replay is unavailable. We found no explicit application start call in the reviewed set. Actual encoder mode was not observed. [Replay evidence](evidence/E-038_session_replay.txt)

A web update can change collection without a new desktop package. We found no separate runtime API overriding all four of session sampling, replay sampling, interaction tracking and resource tracking. Flags affecting the route or event processing are a different mechanism.
