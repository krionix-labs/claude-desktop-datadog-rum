# How the client computes consent

[Русский](../research/consent_decision_matrix.md)

[Report](report.md) · [Initial decision](evidence/E-032_consent_functions.txt) · [Guards](evidence/E-033_consent_guard.txt) · [Queue](evidence/E-040_preconsent_queue.txt)

Read the table as branches in inspected code. Assumptions for a positive result include a supported host, no overriding guard and no shell override. Actual values for the historical profile were not read.

| Input or transition | Downloaded web code | Bundled code |
|---|---|---|
| No cookie, known country outside the explicit-choice list | Can grant | Can grant |
| No cookie, listed country | Deny | Deny |
| No cookie and no server metadata object | Deny | Can grant |
| Metadata exists, country null without max-age | Unresolved country predicate | Unresolved country predicate |
| max-age cache entry and country null | C5 blocks | Ev blocks |
| Saved analytics true | Can grant | Can grant |
| Saved analytics false | Deny | Deny |
| Browser GPC or server gpcDetected | Deny, including with saved approval | Deny |
| Cookie parsing fails | Deny | Deny |
| Held or unreadable state | s0 can block | Different guard implementation |
| Positive preference but s0 true | Deny | No identical s0 established |
| Analytics permission withdrawn | Path to setTrackingConsent with not-granted | Equivalent update path present |
| Restart | Re-evaluate available inputs | Re-evaluate available inputs |
| Logout or account change | Code includes consent and user context changes | Exact order in a live session unknown |

The app reads the analytics preference from anthropic-consent-preferences. The marketing choice is separate. Server-supplied country lists may vary between builds. We did not fully resolve _E(), h$(), eA() or bY(). The h_ predicate checks a path prefix. shellRum can override the computed setting.

The [startup diagnostic](evidence/E-034_launch_read_event.txt) reports the outcome of reading a choice. It can describe an attempt, success, failure, timeout or exhausted retries. Its explicit fields do not reveal what the user chose. The immediate flag changes scheduling. We found no evidence that it bypasses consent.

The application adapter can queue up to 500 calls, preferentially removing a non-consent entry on overflow. A separate SDK gate waits for permission. We cannot establish delivery before a choice or survival of each queued call after a refusal or restart. Diagnostics requiring a grant may underrepresent people who decline.

[Datadog documentation](https://docs.datadoghq.com/real_user_monitoring/application_monitoring/browser/advanced_configuration/) describes the SDK response to a change in permission. That behavior still needs to be tested through the actual desktop interface.
