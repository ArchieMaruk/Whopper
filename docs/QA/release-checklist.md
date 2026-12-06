# Release checklist: final build

Build: Whopper 1.0.0 (versionCode 11), ARM64, IL2CPP, release-signed

| # | Item | Value seen | Done |
|---|---|---|---|
| 1 | versionCode bumped past every installed build (last shared: 9; 1.0.0 dev build on 4 Dec used 10) | versionCode 11 / versionName 1.0.0 (Player > Other Settings, 6 Dec) | [x] |
| 2 | Release keystore: Custom Keystore ticked, same file as CA1, backed up outside the repo, no passwords committed | Custom Keystore ticked; `mygame-release.keystore` (alias `mygame`) on the Desktop, outside the repo; passwords typed at build time, never saved | [x] |
| 3 | No Development Build (Autoconnect Profiler, Deep Profiling and Script Debugging off); `DebugShotButton` and the Probe button disabled (1 Dec); `FrameTimeSampler` disabled | Active profile: Android Release; Development Build off; App Bundle off; Diagnostics Data disabled. `FrameTimeSampler` removed from App (Boot) for release; `ThermalLabel` has `DebugOnly`, so the debug overlay hides in release builds (6 Dec) | [x] |
| 4 | No Quit or Exit button; no `Application.Quit()` reachable. Back on the Menu calls `moveTaskToBack` (`BackButton.cs`) | checked in code, 1 Dec | [x] |
| 5 | About / Build Info screen reachable from the main menu (`AboutScreen.cs` and the `BuildInfo` asset, stamped by `BuildInfoStamper.cs` before every build) | | [x] |
| 6 | Permissions minimal (dumpsys `requested`) | INTERNET, ACCESS_LOCAL_NETWORK (granted with INTERNET on Android 17), VIBRATE. INTERNET is still merged in although no game code uses the network and Diagnostics are off; the game plays the same in airplane mode (test plan row 2). Logged as a known issue | [x] |
| 7 | Target API = highest installed; Minimum API as in Week 4. Play floor today: API 36 for new apps and updates since 31 Aug 2026 (Play Console help, target API level requirements, checked 1 Dec) | Target API **36** (Android 16) / Min API 26 (Android 8.0). Meets the floor. API 37 was tried first, but the 4 Dec build failed: Unity 6.6's downloaded SDK folder is named `android-37.0` and Gradle looks for `android-37` (Editor.log: "Failed to find target with hash string 'android-37'"), so the target was set to the installed API 36 | [x] |
| 8 | Adaptive launcher icon: both layers assigned; home screen shows the burger, not clipped | assigned 1 Dec | [ ] |

## dumpsys (final APK)
| Check | Phone 1 (S26+) | Phone 2 |
|---|---|---|
| versionCode / versionName / targetSdk | 11 / 1.0.0 / 36 (minSdk 26) | not tested |
| requested permissions | INTERNET, ACCESS_LOCAL_NETWORK, VIBRATE | not tested |
| DEBUGGABLE absent | Yes (no output) | not tested |
| Cold start TotalTime (ms) | 94 (LaunchState COLD) | not tested |
