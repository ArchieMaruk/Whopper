# Whopper

Option: 2 – Endless Runner Engine: Unity 6.6 (6000.6.0f1) · Platform: Android (sideload)

A portrait endless runner. Swipe to steer a burger through a kitchen: dodge bottles, jump knives, slide under dish racks, collect spinning coins and complete missions. At 1000 m you jump through a window into a dining room with its own hazards (chairs, tables to slide under, pizzas to jump).

**CA3 final build:** Whopper 1.0.0 (versionCode 11), `Builds/Final/Whopper-1.0.0-arm64.apk`, release-signed, IL2CPP, ARM64.

## Where to find things (CA3)

| What | Where |
|---|---|
| Final APK and 90 s play-through | `Builds/Final/` (not in git; in the submission ZIP) |
| QA pack: test plan, performance, bugs, survey, release checklist | `docs/QA/` |
| Reflective journal | `docs/Journal/CA3-Reflective-Journal.md` |
| Evidence: resume tests, Perfetto trace, overlay screenshots, survey export | `docs/CA3/qa/`, `docs/CA3/perf/`, `docs/CA3/survey/` |
| Store assets and screenshots | `docs/store/` |
| Privacy statement | `docs/privacy-statement.md` |
| Day-by-day log | `docs/dev-journal.md` |

## Controls

|Swipe|Action|
|---|---|
|Left / right|Change lane (works in the air too)|
|Up|Jump|
|Down|Slide (in the air: slam down, then slide on landing)|
|Shield button|Once per run: blocks 1–3 hits for 5 s (by upgrade level)|
|Magnet button|Once per run: pulls in coins for 6–8 s (by upgrade level)|
|Android back|Pause during a run (closes Settings first if open); back to the menu from the Result page; from the menu the app goes to the background (no quit button)|

Swipes trigger as soon as the finger has moved far enough; you don't need to lift your finger.

**Goal:** survive 2 minutes. Hitting a hazard ends the run with a short slow-motion squash. Each run has 3 random missions that pay coins. On the Result page, spend coins on coin value, Shield (3 levels) and Magnet (3 levels).

**Settings:** haptics, screen shake, High FPS, graphics quality (Auto/Low/Mid/High, applies on restart), text size, music and effects volume.

## Test device

### Main phone (from 3 Nov 2026)

- Phone: Samsung Galaxy S26+ (SM-S947B)
- Android: 17
- Refresh rate: up to 120 Hz
- Architecture: ARM64

### Earlier phone (Weeks 1–7)

- Phone: Samsung Galaxy A02s (SM-A025F)
- Android: 12 (API 31)
- Graphics API: OpenGL ES 3
- Boot line: `[Boot] samsung SM-A025F | Android OS 12 / API-31 (SP1A.210812.016/A025FXXS8CXH1) | OpenGLES3 | 720x1600 @ 280 dpi`

## Build profiles

- Android Dev: Development Build on, Autoconnect Profiler on. Used for profiling and testing.
- Android Release: Development Build off, App Bundle off. Used for release APKs.

## Build

1. Clone the repo and open the project folder in Unity 6.6 (6000.6.0f1).
2. File > Build Profiles, select Android, then Switch Platform.
3. Edit > Project Settings > Player > Android > Other Settings, and check:
    - Package Name: `com.archil.whopper`
    - Product Name: `Whopper`
    - Version: `1.0.0`, Bundle Version Code: `11`
    - Scripting Backend: IL2CPP
    - Target Architectures: ARM64
4. Publishing Settings: select the release keystore (see Signing) and enter its passwords.
5. File > Build Profiles > Android Release, then Build.
6. Save to `Builds/Final/Whopper-1.0.0-arm64.apk`.
7. Install on a phone with USB debugging on:

```
adb devices
adb install -r Builds/Final/Whopper-1.0.0-arm64.apk
adb shell monkey -p com.archil.whopper 1
adb logcat -s Unity
```

Or copy the APK to the phone and open it (allow installing from unknown sources).

In the editor, always press Play from the **Boot** scene: it creates the persistent App object (wallet, scene loader, performance mode).

## Device targets

- Minimum API: 26 (Android 8.0)
- Target API: 36 (Android 16), Google Play's current floor. API 37 was tried but failed to build with Unity 6.6's SDK (see `docs/QA/release-checklist.md`). Play policy: [https://support.google.com/googleplay/android-developer/answer/11926878](https://support.google.com/googleplay/android-developer/answer/11926878)
- Orientation: portrait
- Tested devices: see `docs/CA1/device-matrix.md` and `docs/CA3/qa/device-matrix.md`

## Internet and data

- The game makes no network requests and plays the same in airplane mode. Unity Diagnostics are off. The INTERNET permission is still merged into the manifest by a package (known issue B14).
- Coins, upgrade level and settings are saved locally with PlayerPrefs.
- Telemetry is written only to logcat and a local `telemetry.log`; nothing leaves the device (see `docs/CA1/privacy-statement.md`).

## Branching

- `main` holds working, tested builds.
- New features go on `feat/<name>` branches (e.g. `feat/missions`), bug fixes on `fix/<name>` (e.g. `fix/swipe-on-release`), then merge into `main`.
- Weeks 1–4 were committed straight to `main`; from Week 5 onwards all work uses `feat/` and `fix/` branches.

## Versioning

- Package name: `com.archil.whopper`. It was changed once in Week 4 (from `com.archil.Whopper`) to follow the lower-case convention, before any release. It will not change again.
- versionCode is increased for every build installed on a phone (currently 11, versionName 1.0.0).

## Signing

- Keystore file: `mygame-release.keystore`, stored outside the repo (local Desktop/Keystores folder, backup on OneDrive)
- Keystore type: PKCS12
- Alias: `mygame`
- Valid: 19 Sep 2026 to 06 Sep 2076
- SHA-256 fingerprint: C3:35:79:4F:94:0C:C1:B2:94:10:23:23:EC:F1:CB:6C:42:FC:91:52:8A:E7:68:40:BF:20:5A:66:86:76:2C:A8
- Passwords are kept in a password manager, never in the repo.
- Note: keytool warns the certificate uses SHA1withRSA (weak). Fine for sideloading; a new SHA-256 key would be needed before a real store release.

## Known Issues

Full details in KnownIssues.md.

- Memory over budget on the S26+ (TOTAL PSS 505 MB after a full run vs 300 MB budget).
- INTERNET permission still in the manifest although unused.
- Some hazard models are smaller than their shared box collider.
- Fixed since CA2: scenery beside the lane (walls, ceiling, lights); floating slide; pickups counted twice; Back leaving Settings open; power-ups usable while paused.

## Assets and credits

- Kenney – Food Kit (CC0)
- Kay Lousberg – KayKit Restaurant Bits (CC0)
- ambientCG – Tiles074 (kitchen floor), Tiles010 (walls, ceiling), WoodFloor032 (dining floor) (CC0)
- Zane Little Music – Flowerbed Fields [Loop] (CC0, OpenGameArt)
- Till Behrend – Glass Break (CC0, OpenGameArt), trimmed
- Kenney – Interface Sounds `toggle_001` (coin) (CC0)
- Jump, slide and hit sounds: my own recordings

## AI assistance

I used Claude (Anthropic) as a step-by-step guide while working through the lab sheets, mainly to explain settings and error logs. I reviewed and edited everything it suggested. All builds, installs and measurements were carried out by me on my own device.

For the vertical slice I also used it for:

- **Code suggestions** for gameplay scripts (swipe input, runner controller, missions, chunk spawner, random models, floor scroll). I made every change myself, tested it on my phone, and found and fixed problems such as overlapping chunks and an impossible zigzag pattern.
- **Two generated assets:** the burger player model (made with a Python script and exported as OBJ) and the main menu background image. I imported, set up and animated them in Unity.
- **Docs:** help structuring and wording the CA2 documents. All numbers come from my own measurements on the device.

For CA3 I also used it to write and edit scripts (device tiers, thermal scaler and overlay, About page, safe area, sound, shield and magnet, the dining room biome and window, slide squash, death moment), to analyse the survey, to make the launcher icon layers, power-up icons, coin and light textures, and to draft the QA documents and journal from my notes and measurements. I did all the Unity editor work, building, installing and measuring myself; every number comes from my own device. Full statement in the journal.
