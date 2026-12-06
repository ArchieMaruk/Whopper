# Data-use and privacy statement: Whopper 1.0.0 (versionCode 10)

Updated 1 Dec 2026 for the final build. Earlier version: [`CA1/privacy-statement.md`](CA1/privacy-statement.md).

## Summary
Whopper collects no personal data and sends nothing off the phone. There are no accounts, ads, analytics or online features. The game plays fully offline.

## What changed since CA1
The CA1 statement said Unity's engine services contacted Unity servers, and promised to turn that off before release. For 1.0.0:
- Build Profile > **Diagnostics Data: Disabled** (Unity Cloud Diagnostics off)
- Player > **Internet Access: Auto**, so Unity only adds the INTERNET permission if code uses the network. No game code does (no `UnityWebRequest`, analytics or ads SDKs).

## Data stored on the device
Settings and progress are saved with PlayerPrefs and never leave the phone:
- `haptics`, `shake`, `textScale`: accessibility and feel settings
- `perf_mode`: Balanced or High FPS
- `tier_override`: graphics quality chosen in Settings (Auto, Low, Mid, High)
- `wallet.coins`, `wallet.level`: coins and upgrade level

A local gameplay log, `telemetry.log` in `Application.persistentDataPath`, records session start and end, run results, upgrades bought and the graphics tier, with a random session id, app version and device model. It never leaves the phone and was only used for balancing during development.

To delete all of it, uninstall the game (or clear its storage in Android Settings > Apps > Whopper).

## Third-party SDKs
None. The Unity packages used (Input System, Adaptive Performance, TextMeshPro, URP) collect nothing.

## Permissions (from `adb shell dumpsys package com.archil.whopper`, final APK)
Confirmed on the final APK (versionCode 11, 6 Dec):
- `android.permission.VIBRATE`: haptic buzz on jump; can be turned off in Settings
- `com.archil.whopper.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION`: added by Android to keep the app's internal messages private; not user data
- `android.permission.INTERNET`: **present**, although no game code uses the network and Unity Diagnostics are off. A package is still merging it into the manifest; the game makes no requests and plays identically in airplane mode. Removing it is a known issue for the next version
- `android.permission.ACCESS_LOCAL_NETWORK`: added by Android 17 alongside INTERNET; not used

## Google Play Data safety answers
| Question | Answer |
|---|---|
| Is any user data collected or shared? | No |
| What type? | None |
| Why? | n/a |
| Optional or required? | n/a |
| Encrypted in transit? | n/a, nothing is transmitted |
| Can users ask for deletion? | All data is on the device; uninstalling deletes it |

Check: the game behaves identically in flight mode (test plan row 2).
