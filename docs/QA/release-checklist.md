# Release checklist: final build

Build: Whopper 1.0.0 (versionCode 10), ARM64, IL2CPP, release-signed

| # | Item | Value seen | Done |
|---|---|---|---|
| 1 | versionCode bumped past every installed build (last shared: 9) | versionCode 10 / versionName 1.0.0 (Player > Other Settings, 1 Dec) | [x] |
| 2 | Release keystore: Custom Keystore ticked, same file as CA1, backed up outside the repo, no passwords committed | Custom Keystore ticked; `mygame-release.keystore` (alias `mygame`) on the Desktop, outside the repo; passwords typed at build time, never saved | [x] |
| 3 | No Development Build (Autoconnect Profiler, Deep Profiling and Script Debugging off); `DebugShotButton` and the Probe button disabled (1 Dec); `FrameTimeSampler` disabled | Active profile: Android Release; Development Build off; App Bundle off; Diagnostics Data disabled. `FrameTimeSampler` (on Bootstrap, Game scene) unticked | [x] |
| 4 | No Quit or Exit button; no `Application.Quit()` reachable. Back on the Menu calls `moveTaskToBack` (`BackButton.cs`) | checked in code, 1 Dec | [x] |
| 5 | About / Build Info screen reachable from the main menu (`AboutScreen.cs` and the `BuildInfo` asset, stamped by `BuildInfoStamper.cs` before every build) | | [x] |
| 6 | Permissions minimal (dumpsys `requested`) | | [ ] |
| 7 | Target API = highest installed; Minimum API as in Week 4. Play floor today: API 36 for new apps and updates since 31 Aug 2026 (Play Console help, target API level requirements, checked 1 Dec) | Target API 37 (Android 17) / Min API 26 (Android 8.0). Above the floor | [x] |
| 8 | Adaptive launcher icon: both layers assigned; home screen shows the burger, not clipped | assigned 1 Dec | [ ] |

## dumpsys (final APK)
| Check | Phone 1 (S26+) | Phone 2 |
|---|---|---|
| versionCode / versionName / targetSdk | | |
| requested permissions | | |
| DEBUGGABLE absent | | |
| Cold start TotalTime (ms) | | |
