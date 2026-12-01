# Week 12, Lab A (2h): Release rehearsal: the final signed build

**Module:** Mobile Game Development (A12581) · **Engine:** Unity 6.6 · **Platform:** Android (sideload) · **Date:** Mon 30 Nov 2026
**Feeds:** CA3 Performance & Quality Dossier + Final Build (due Sun 6 Dec 2026, 23:59): final build (section A), device readiness (section B), `/Builds/Final/` · **LOs:** LO2, LO4

> **Goal:** Walk the eight-point final checklist, add the About / Build Info screen CA3 requires, build the final release-signed APK, sideload it on two phones, verify what actually shipped with `dumpsys`, and capture the 90-second play-through.

## What you will complete today
1. The eight-point checklist ticked against Player Settings and the Build Profile, with any Quit control and debug trigger removed.
2. `BuildInfo` ScriptableObject and `AboutScreen` wired to a main-menu button.
3. A release-signed APK (IL2CPP, ARM64, Development Build off, versionCode bumped) in `/Builds/Final/`.
4. The APK installed on your phone and a neighbour's, verified with `dumpsys`, cold-start time recorded.
5. A play-through capture of one complete session, 90 seconds or less, in `/Builds/Final/`.

## Pre-flight
- Release keystore available (path, alias, passwords known to you, not in the repo). It must be the same keystore since CA1.
- `/docs/QA/` from Week 11 Lab B; `performance.md` open for today's numbers.
- TextMeshPro in the project (**Window > TextMeshPro > Import TMP Essential Resources** if prompted).
- A neighbour with a phone, ideally a different Android version from yours.
- `adb devices -l` lists your phone.

## Part A: Walk the eight-point checklist (~15 min)
Open **Edit > Project Settings > Player > Android** and **File > Build Profiles > Android**. Tick each item in `/docs/QA/release-checklist.md` with the value you saw:

1. **versionCode bumped** past every build you or a peer ever installed (Player > Other Settings > Bundle Version Code). Set versionName too (`Application.version` reads it).
2. **Release keystore** selected under Publishing Settings; **Custom Keystore** ticked, same file as CA1, backed up outside the repo, passwords not committed.
3. **No Development Build**: in the Build Profile untick Development Build, Autoconnect Profiler, Deep Profiling and Script Debugging. Remove or disable `DebugShotButton` (Week 10) and `FrameTimeSampler` (Week 11); both check `Debug.isDebugBuild` or are disabled, but remove the objects anyway.
4. **No Quit or Exit button** anywhere. Back navigates up through your menus; from the main menu the OS handles leaving. No `Application.Quit()` call reachable from UI.
5. **About / Build Info screen** reachable from the main menu (Part B).
6. **Permissions minimal**: you will read the merged list in Part D; remove any package that adds a permission you cannot explain.
7. **Target API current**: Player > Other Settings > Target API Level set to the highest installed; Minimum API Level as agreed in Week 4. Open the current Play target API policy page (references) and note today's floor in the checklist.
8. **Adaptive launcher icon set**: Player > Android > Icon > Adaptive has both the foreground and the background layer from Week 10 Lab B; after install, the home screen shows your icon, not the Unity logo, and nothing is clipped.

*Expected result: eight ticks with values; anything not ticked is fixed before Part C.*

## Part B: Add the About / Build Info screen (~25 min)
1. Create `Assets/Scripts/About/BuildInfo.cs`:

```csharp
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Build Info")]
public class BuildInfo : ScriptableObject
{
    public string buildDate = "2026-11-30";   // update before build
    public string gitHash = "";     // git rev-parse --short HEAD
}
```

2. Create `Assets/Scripts/About/AboutScreen.cs`:

```csharp
using TMPro;
using UnityEngine;

public class AboutScreen : MonoBehaviour
{
    [SerializeField] private BuildInfo info;
    [SerializeField] private TMP_Text label;

    private void OnEnable() => label.text =
        $"{Application.productName} v{Application.version}\n" +
        $"Build {info.buildDate} {info.gitHash}\n" +
        $"{SystemInfo.deviceModel}, {SystemInfo.operatingSystem}\n" +
        $"Unity {Application.unityVersion}";
}
```

3. **Assets > Create > Game > Build Info**, name it `BuildInfo`. Set `buildDate` to today and `gitHash` to the output of `git rev-parse --short HEAD`. If you want the versionCode shown, add an `int versionCode` field and set it by hand; Android does not expose it through `Application`.
4. Build the panel: an About panel on the main-menu canvas with a `TMP_Text` label and a Back button, opened from a button under Settings or Credits. Attach `AboutScreen`, assign the asset and the label.
5. Optional, no preprocessor needed: an editor script in `Assets/Editor/` implementing `IPreprocessBuildWithReport` can set `buildDate` from `System.DateTime.UtcNow` and save the asset before every build.
6. Play in the editor: the panel shows title, version, device, build date. `SystemInfo.operatingSystem` includes the Android version and API level on the phone.

*Expected result: the CA3-required screen (title, version, device, build date) opens from the main menu and closes with Back.*

## Part C: Build the final release-signed APK (~20 min)
1. Bump versionCode once more if Part A or B changed anything since the last install.
2. **File > Build Profiles > Android**: Development Build off, Build App Bundle off, Scripting Backend IL2CPP, Target Architectures ARM64.
3. **Build** to `Builds/Final/YourGame-1.0.0-arm64.apk`. Read the whole build log; a warning about the target SDK, 64-bit or the keystore is a checklist failure, not noise.
4. Note the APK size in `performance.md`.

*Expected result: one APK in `/Builds/Final/`, build log clean.*

## Part D: Sideload on two phones and verify (~25 min)
Run from the repo root; the serial comes from `adb devices -l`. Replace `com.you.game` with your package name.

```bash
# Which phones are attached? (serial, model)
adb devices -l

# Install the final APK on a specific phone
adb -s R58M12ABCDE install -r Builds/Final/MyGame-1.0.0-arm64.apk

# What actually shipped: versionCode, targetSdk, versionName
adb shell dumpsys package com.you.game | grep version

# Requested permissions: should be a very short list
adb shell dumpsys package com.you.game | grep -A8 requested

# Debuggable flag must be absent in a release build (no output)
adb shell dumpsys package com.you.game | grep DEBUGGABLE

# Cold start time in ms (TotalTime); Unity 6 default activity
adb shell am start -W \
  com.you.game/com.unity3d.player.UnityPlayerGameActivity
```

1. Install on your phone, then on your neighbour's. If their phone has an older build signed with a different key you will see `INSTALL_FAILED_UPDATE_INCOMPATIBLE`: uninstall, then install.
2. On each phone: launch, open About, play one session, press Home, come back, press Back through the menus. Note the device model and Android version.
3. Run the three `dumpsys` checks. Record versionCode, targetSdk, the permission list and "DEBUGGABLE absent" in `release-checklist.md`.
4. Force-stop the app, then run the `am start -W` line for the cold-start `TotalTime`. If the activity name is rejected, find it with `adb shell dumpsys package com.you.game | grep -A2 "android.intent.action.MAIN"`. Write `TotalTime` into `performance.md` for each device.

*Expected result: `performance.md` lists two devices with versionCode, cold start and a session note each.*

## Part E: Capture the final play-through (~10 min)
1. On your phone, release build, notifications silenced.
2. `adb shell screenrecord --time-limit 90 /sdcard/final.mp4`, then play one complete session (start, core loop, an end state or a clear checkpoint). The recording stops at 90 seconds.
3. `adb pull /sdcard/final.mp4 Builds/Final/final-playthrough.mp4`. Watch it once: the About screen and the core loop should both appear.

*Expected result: `Builds/Final/final-playthrough.mp4`, 90 seconds or less.*

## Troubleshooting
- **`INSTALL_FAILED_VERSION_DOWNGRADE`** -> the phone has a higher versionCode; bump and rebuild.
- **`INSTALL_FAILED_UPDATE_INCOMPATIBLE`** -> different signing key on the installed build; uninstall first (`adb uninstall com.you.game`), which also deletes its save.
- **DEBUGGABLE appears in dumpsys** -> Development Build was still ticked in the active Build Profile; check the profile you built with, not the default.
- **About screen shows "0.1" when you expected "1.0.0"** -> versionName was not updated; `Application.version` is versionName, not versionCode.
- **`am start -W` says activity does not exist** -> your project uses `UnityPlayerActivity` or a custom activity; read the name from the manifest as in Part D step 4.
- **screenrecord fails on the phone** -> some devices block it at 90 seconds or above; use `--time-limit 60` and record two clips, or use the phone's built-in screen recorder.

## Checkpoints to commit
1. `/Builds/Final/YourGame-1.0.0-arm64.apk` and `/Builds/Final/final-playthrough.mp4` (these stay out of git, since `Builds/` is ignored; they go in the CA3 zip or are attached to the `v1.0-CA3` Release).
2. `Assets/Scripts/About/BuildInfo.cs`, `AboutScreen.cs`, the `BuildInfo` asset with today's date and hash.
3. `/docs/QA/release-checklist.md` with eight ticks and the dumpsys values.
4. `/docs/QA/performance.md` updated with two devices, cold-start times and APK size.
5. `README.md`: build steps, device targets, controls. No keystore file, no passwords.

## Exit ticket
Post your dumpsys output showing the final versionCode and a photo of your game running on a phone that is not yours in the Moodle forum.

## Reference links
- Unity 6.6 Manual, Android Player settings (versionCode, keystore, target API): https://docs.unity3d.com/6000.6/Documentation/Manual/class-PlayerSettingsAndroid.html
- Unity 6.6 Manual, Android Keystore Manager: https://docs.unity3d.com/6000.6/Documentation/Manual/android-keystore-manager.html
- Unity 6.6 Script Reference, `Application.version`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Application-version.html
- Unity 6.6 Script Reference, `SystemInfo.deviceModel`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SystemInfo-deviceModel.html
- Unity 6.6 Script Reference, `SystemInfo.operatingSystem`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SystemInfo-operatingSystem.html
- Unity 6.6 Manual, ScriptableObject: https://docs.unity3d.com/6000.6/Documentation/Manual/class-ScriptableObject.html
- Unity 6.6 Script Reference, `IPreprocessBuildWithReport`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Build.IPreprocessBuildWithReport.html
- Play Console help, target API level requirements (check the current floor): https://support.google.com/googleplay/android-developer/answer/11926878
- Android 64-bit requirement for Play: https://developer.android.com/google/play/requirements/64-bit
- Android TV navigation guidelines (the explicit "no exit button" rule): https://developer.android.com/training/tv/get-started/navigation
- Android Debug Bridge (`install`, `dumpsys`, `am start -W`, `screenrecord`): https://developer.android.com/tools/adb
