# Resume tests: six cases

- **Date:** Fri 4 Dec 2026
- **Device:** Samsung Galaxy S26+ (SM-S947B), Android 17
- **Build:** Whopper 1.0.0 dev (versionCode 10)
- **Code under test:** `LifecycleGuard` (pauses, sets timeScale 0, mutes audio, saves on pause) and the ResumeGuard pattern in `HazardSpawner` (spawn loop cancelled on pause, restarted on resume)

| # | Case | Expected | Observed | Pass/Fail |
|---|---|---|---|---|
| 1 | Home mid-run, wait 30 s, reopen from Recents | Paused, silent, pause menu shown; coins and run intact; no double spawn on Resume | As expected | Pass |
| 2 | Lock the screen with the power button, wait 10 s, unlock | Same as 1 | As expected | Pass |
| 3 | Pull down the notification shade, then close it | Paused on focus loss; resumes only when Resume is tapped | As expected | Pass |
| 4 | Switch to another app (camera) and back | Same as 1 | As expected | Pass |
| 5 | Rotate the phone mid-run | Stays portrait, no restart, safe area respected | As expected | Pass |
| 6 | Airplane mode on mid-run, then off | No hang, no error; the game is fully offline | As expected | Pass |

**Result: 6/6 pass.** No Logcat errors were needed for any case.

The lab's "incoming call" case was replaced with "switch to another app": both send the app to the background the same way (`OnApplicationPause(true)`). The call case was covered in the Week 2 lifecycle test (`docs/dev-journal.md`, 15/09).
