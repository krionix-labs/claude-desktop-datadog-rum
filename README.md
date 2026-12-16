**English** · [Русский](README.ru.md)

# What Claude Desktop can tell Datadog about you

**krionix · December 16, 2026 · Updated December 17 · Claude Desktop for Windows 19.9903.1.0**

[![Download for Windows x64 — Claude Telemetry Inspector v1.0.0 (ZIP)](assets/download-en.svg)](https://github.com/krionix-labs/claude-desktop-datadog-rum/releases/download/v1.0.0/ClaudeTelemetryInspector-v1.0.0-windows-x64.zip)

**Claude Telemetry Inspector v1.0.0** · ZIP · Unsigned EXE · [Release notes](https://github.com/krionix-labs/claude-desktop-datadog-rum/releases/tag/v1.0.0) · [SHA-256](https://github.com/krionix-labs/claude-desktop-datadog-rum/releases/download/v1.0.0/SHA256SUMS.txt)

[Check your installation](tools/README.md) · [Technical report](en/report.md) · [Methods](en/method.md) · [Event catalog](en/events_catalog.md) · [Evidence](en/evidence_index.md)

I wanted to know how to withdraw consent for third-party monitoring in Claude Desktop. First I had to figure out what to look for. I learned the name Datadog Real User Monitoring (RUM) from a technical audit of the app.

Take a simple task. You search your conversations. Claude’s code defines an event called `chat.conversation_search.results`. The app supplies the number of results and a flag indicating whether the search came up empty. The search string itself does not appear among the explicit fields in this call. [E-031 · Search events](en/evidence/E-031_event_calls.txt)

Why care about a result count? Elsewhere, Claude sets a user or installation identifier for the monitoring system. When organization data is available, the app also supplies an organization ID, organization type and rate-limit tier. That gives the system a way to associate activity with an account or installation. [E-035 · User context](en/evidence/E-035_setuser.txt)

**We found the mechanism in the code. We could not establish which events, if any, reached Datadog from the computer we examined.** We found no evidence in these materials that Datadog received conversations or file contents.

## What the code records

RUM helps developers understand how an application performs for its users. Code inside the app creates named events with fields that can describe how long an operation took or how it ended.

The configuration we examined disables automatic interaction tracking. Claude’s developers also wrote their own event calls. In our initial sample we counted **161 names at 185 call sites** using the short function name `az`. A follow-up check showed that one module used the same name for a different function. We now distinguish text matches from calls we could trace to the RUM wrapper. [E-030 · Wrapper](en/evidence/E-030_az_wrapper.txt) · [E-031 · Examples](en/evidence/E-031_event_calls.txt)

| Activity | Fields visible in the call |
|---|---|
| Find on page | What triggered the search, whether it was the first search and a range for the number of matches |
| Search conversations | Number of results and whether the result set was empty |
| Render an answer containing code | Text length, line count and character class. The values of `text_repr` are `latin1`, `bmp` or `astral` |
| Read consent preferences at startup | The outcome of the read, such as success or timeout. The explicit arguments omit the actual analytics choice |

See the excerpts for [search](en/evidence/E-031_event_calls.txt), [code rendering](en/evidence/E-041_text_repr.txt) and [reading consent](en/evidence/E-034_launch_read_event.txt).

Claude Desktop loads part of its interface from Anthropic’s servers. The 30 downloaded modules available to us contained 40 of the 161 names and eight additional names. The cache was incomplete. These counts cannot tell us how many events occurred or left the device. [Build comparison](en/build_comparison.md)

## Check your installation

**December 17 update.** Our [Windows inspector](tools/README.md) reads two local application archives. You can compare your results with ours without access to our private logs.

On the same package, a broader search found **423 candidate names at 497 call sites**. It covered additional modules and checked how each imported the wrapper. In one module, for example, `RZ` refers to the RUM wrapper while `az` calls `reportSpan`. The search method changed. The numbers tell us nothing about an increase in traffic. [Compare the two methods](en/method.md)

We also looked for other diagnostic channels within Claude Desktop. The archives contained references to Sentry, OpenTelemetry, GrowthBook, Statsig, Intercom, Electron crash reporting and Anthropic’s own intake paths. Searches in two local logs matched Datadog and GrowthBook markers. A library reference or address alone cannot establish data transfer. The Statsig hashing parameter, for example, can appear in a request to Anthropic itself. [What the inspector looks for](tools/README.md)

## Can activity be linked to a person?

Both the installed package and the downloaded web code contain a call to `setUser`. Depending on the mode, Claude selects `account.uuid` or `install_id`. We could not determine which branch ran in the session under review. The field called `plan` receives the organization’s rate-limit tier. That field alone cannot reliably identify the subscription someone purchased. [How account linking works](en/account_linking.md)

A stable identifier can link events to the same source without a name or email address. Client code cannot show whether Datadog could independently identify the person behind it.

Claude processes events before sending them. Its code removes some URL components and query parameters. In the handler we examined, we found no operation that removed the entire `usr` context. How it handles some conversation identifiers depends on additional settings. The final contents of any particular event remain unknown. [E-036 · Filtering](en/evidence/E-036_beforesend_ids.txt) · [Data categories](en/data_categories.md)

## Who decides whether monitoring is allowed?

Claude computes the initial value of `trackingConsent`. Inputs include saved analytics preferences, a Global Privacy Control (GPC) signal, server-supplied country information and internal checks.

- A saved analytics refusal or a detected GPC signal leads to denial in the code we examined.
- With no saved choice, the app can set `granted` in some regions without a separate user action at that launch.
- With neither a saved choice nor a server metadata object, the downloaded build defaults to denial. The bundled build behaves differently in this branch.

The app can subsequently call `setTrackingConsent`. Datadog documents that switching to `not-granted` stops RUM collection. We did not test withdrawal through the live desktop interface. [Decision matrix](en/consent_decision_matrix.md) · [Datadog documentation](https://docs.datadoghq.com/real_user_monitoring/application_monitoring/browser/advanced_configuration/)

The configuration sets `sessionSampleRate: 100`. All otherwise eligible sessions pass this sampling step. Replay sampling is zero. We found no application call that starts replay in the modules we examined. [Configuration](en/configuration.txt) · [E-038 · Replay](en/evidence/E-038_session_replay.txt)

## What does “essential telemetry” mean?

Claude’s list of network destinations labels `datadog-rum` as “Essential telemetry.” The administrative schema defines separate controls for essential and nonessential telemetry. [E-037 · Classification](en/evidence/E-037_essential_telemetry.txt)

Both controls in the schema we examined have a specific deployment scope, `3p`. We have no basis for assuming those controls are available to personal subscribers. The label alone also cannot establish that the app ignores an analytics refusal. [E-042 · Managed settings](en/evidence/E-042_managed_config.txt) · [Scope](en/essential_telemetry.md)

My question for Anthropic is simple. Which events and identifiers does the company consider essential to providing the service, and why?

## Can you find the setting in five minutes?

Open Claude Desktop. Try answering these questions without searching the web or asking for help. You can leave your settings as they are.

1. Where does the app tell you it uses Datadog RUM?
2. Can you tell whether collection is currently allowed?
3. Where does it list the information third-party monitoring providers may receive?
4. How do you withdraw permission, and what tells you the choice covers RUM?
5. How can you verify the change took effect?

Note your app version, interface language, time spent and where you got stuck. Five minutes is a time limit for this exercise. We have yet to measure how long other users need.

<details>
<summary>What we found · open after trying it yourself</summary>

The web components include a general analytics cookie choice and the text **Your privacy choices**. We found no dedicated public RUM status indicator in the files we examined. Availability by version and region requires an interface test. Difficulty finding a setting cannot establish intent.

</details>

## What Anthropic tells users

Anthropic’s individual privacy policy effective December 10, 2026 describes technical information, identifiers, usage and errors. Its troubleshooting section allows for collection of content provided when an error occurs. Which of those details, if any, can reach Datadog remains an open question. [Privacy Policy](https://www.anthropic.com/legal/privacy)

In the versions of the privacy policy, cookie policy and cookie table we reviewed, we found no description of Datadog RUM in Claude Desktop. The cookie table explicitly covers Anthropic websites. It does not tell desktop users which choice controls this integration. [Cookie Policy](https://www.anthropic.com/legal/cookies) · [Cookie table](https://privacy.claude.com/en/articles/10023541-what-cookies-does-anthropic-use)

## Questions for Anthropic

1. Which identifier does RUM receive on a personal desktop subscription? How long does it persist?
2. Which events and fields reach Datadog directly, and which does Anthropic forward through its own servers? Who has access and how long are the records kept?
3. When can the app grant permission before an explicit choice? What happens to calls queued while the decision is pending?
4. How can subscribers withdraw consent and verify the result? Which paid features, if any, stop working?
5. Where can prospective customers learn which usage data will be linked to their accounts before they subscribe?

## A note from the author

I pay for Claude. Before paying, I’d like to know which details about my activity the service needs and which ones I can decline to share.

Perhaps Anthropic could publish a portrait of its ideal customer in advance. Height, eye color, shape of nose … what other boxes should I be ready to tick? I’m kidding about the questionnaire. I’m quite serious about asking why diagnostics need an organization ID and a rate-limit tier.

**Are we being asked to give up too much for the “privilege” of paying to use this product?**

---

**krionix** initiated this research. Technical analysis was performed with DeepSeek Harness. The text was prepared using OpenAI software. We examined a Windows profile. Findings apply to the Claude Desktop builds studied. [Methods and limitations](en/method.md) · [Event data (CSV)](en/events_catalog.csv)

## Licensing

© 2026 krionix. The original research is available under [CC BY 4.0](LICENSE-CC-BY-4.0). Claude Telemetry Inspector is available under [MIT](tools/LICENSE). See [scope and suggested credit](LICENSE.md) and [third-party exclusions](THIRD-PARTY-NOTICES.md).
