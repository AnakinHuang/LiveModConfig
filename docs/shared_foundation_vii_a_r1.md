# VII-A-r1 — shared series foundation (candidate)

2026-12-08. Scoped source candidate on V-E freeze; no release or target runtime acceptance.

- Client-local default-on welcome, real version, enabled launcher/Status Buff, actual keyboard/controller binding, right-drag and native settings. Launcher opens (it is hidden when editor is open); right-click status and hotkey toggle.
- Only named SBM/MSL/EVS server config identities may expose guest editing via their explicit read-only GetServerConfigGuestEditV1(configName) capability. Missing/false/throwing providers fail closed. The protection member remains host-only in discovery, ordinary edits and native-default restore. Third-party permission policy and Safe Mode remain unchanged. Native SaveChanges/server callback/reload rules are final.
- Re-discover on permission-mask change through existing UI update; same context invalidates stale discovery statistics. Clear focus/reset confirmation and refresh search/favorites through the existing path. No extra arbitrary discovery or foreign callback.
- Pending target Build + Reload, EN/ZH native and overlay behavior, protected/open/reclosed guest, stale row/reset, favorite/search and legacy/third-party/Safe Mode tests, Strict localization. No evidence claimed for this candidate yet.
