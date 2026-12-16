# Account and installation identifiers

[Русский](../research/account_linking.md)

[Report](report.md) · [E-035](evidence/E-035_setuser.txt) · [E-036](evidence/E-036_beforesend_ids.txt)

When account data is available, both code paths call setUser. In the bundled code the symbol is mx and in the examined downloaded module it is xX. The implementation supplies the following fields.

| Field | Source | Interpretation |
|---|---|---|
| id | install_id if hasOwnBackend() is true, otherwise account.uuid | May identify an installation or account. The active branch is unknown |
| organization_id | Active organization UUID, when present | May group activity by organization |
| plan | Organization rate_limit_tier, when present | A limit tier may differ from a marketed subscription |
| org_type | Derived organization type | Category, not an organization name |

The local app host returns true for hasOwnBackend. In downloaded code the result depends on K.D(), whose value we could not reconstruct. An account UUID can be a condition for entering the code even when the value selected for id is the installation identifier.

The SDK maintains user context separately under usr. We found no blanket deletion of usr in the examined pre-send processing. An event emitted after setUser could inherit this context. An explicit action attribute list alone therefore cannot show the entire event.

The app includes clearUser when account data is absent. Account and organization changes can refresh the context. We did not verify continuity across restarts, actual field values, or any retrospective deletion at the recipient. The ability to correlate events does not establish that Datadog can identify the account owner by name.
