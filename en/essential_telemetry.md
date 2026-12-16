# Essential telemetry and control scope

[Русский](../research/essential_telemetry.md)

[Report](report.md) · [Destination registry](evidence/E-037_essential_telemetry.txt) · [Administrative schema](evidence/E-042_managed_config.txt)

| Mechanism | Observed behavior | Boundary |
|---|---|---|
| datadog-rum | Uses disableEssentialTelemetry, as do crash reports | A classification in the endpoint registry |
| anthropic-telemetry | Uses disableNonessentialTelemetry | A separate destination group |
| telemetryOff | Checks the essential flag and an environment condition | Can prevent monitoring when applicable |
| trackingConsent | Computed from preferences, GPC, server information and guards | A separate gate for RUM |
| shellRum | Can force not-granted during initialization | Active use in the observed session is unknown |

The packaged management schema lists both keys under scope 3p. Defaults are false, failClosedValue is true and the schema includes remote policy metadata. Those definitions describe how configuration can work. They do not reveal a subscriber’s runtime settings.

| Deployment | What can be concluded |
|---|---|
| Third-party backend | Both controls are declared in the inspected schema. Blocking nonessential telemetry alone does not set the essential switch |
| Personal subscriptions, including Pro and Max | The schema does not establish access to either managed switch |
| Team or Enterprise | Plan names alone do not identify a deployment mode or administrative policy |
| Downloaded web app | The essential flag is referenced. Its runtime source and effective value remain unknown |

The distinction matters when interpreting a refusal. A user analytics choice can still affect [RUM consent](consent_decision_matrix.md) regardless of the essential label. We did not verify the live settings screen.
