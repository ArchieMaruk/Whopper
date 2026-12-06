# Bug list (severity-ranked)

Severity: **S1** = crash, data loss, can't progress or resume. **S2** = broken but a workaround exists, or a spike over 33 ms. **S3** = minor visual, text or sound issue.

| ID | Sev | Frequency | Repro steps | Device / build | Status | Resolution |
|---|---|---|---|---|---|---|
| B1 | S2 | 2/10 testers, first launch only | Install, then launch for the first time | Galaxy S24, S25 / 0.6.0 (code 8) | Open: can't reproduce on S26+ | Both testers relaunched and played (5 to 8 min), so a workaround exists, which makes it S2 rather than S1. Not reproduced on S26+ (cold start 85 ms). Next: cold start on a second phone and check logcat for ANR traces. Known issue if not reproduced |
| B2 | S2 | 1/10 testers | Swipe up a few frames before the burger lands | Other / 0.7.0 | Fixed 1 Dec, play-test pending | Jump buffer in `RunnerController.cs`: a swipe up up to 0.15 s before landing is remembered and the jump fires on landing; the latest input wins over a queued slam-slide |
| B3 | S2 | 2/10 testers | Dish rack approaches, slide timing feels unfair | S23 Ultra, S24 / 0.6.0 | Planned | Thinner dish rack collider |
| B4 | S2 | Code review, 1 Dec | `Bootstrap` forced 60 fps and `PerformanceMode` reset the render scale to 1.0, overriding the Week 9 device tiers | All / 0.7.0 | Fixed 1 Dec | Removed the forced cap; `PerformanceMode` now respects `DeviceTier` |
| B5 | S2 | Code review, 1 Dec | Background the app mid-run and return: the hazard loop wasn't cancelled on pause, so it could double-spawn on resume | All / 0.7.0 | Fixed 1 Dec, re-test pending | `HazardSpawner` cancels its token on pause and restarts on resume (ResumeGuard pattern) |
| B6 | S3 | All notched phones | `SafeArea` script was an empty stub, so UI could sit under the camera cutout | All / 0.7.0 | Fixed 1 Dec | `SafeArea.cs` fits panels to `Screen.safeArea` in Menu, Game and Result |
| B7 | S3 | All | Floor texture imported as Sprite with no mipmaps (shimmer, wasted memory) | All / 0.7.0 | Fixed 1 Dec | Default texture type, mipmaps on, Android 1024 ASTC 6x6 |
| B8 | S3 | Result screen | "Upgrade" / "Buy 500 coins" text overflows on narrow screens | S26+ / 0.7.0 | Fixed 1 Dec | TMP Auto Size on both labels |
| B9 | S3 | Every back press on the Menu | `Application.Quit` reachable from Back (against Android guidance) | All / 0.7.0 | Fixed 1 Dec | Back on the Menu moves the task to background (`moveTaskToBack`) |
| B10 | S3 | Every pickup | Collect a pickup with a "Collect N pickups" mission active: the count goes up by 2 | All / 0.7.0 | Fixed 1 Dec | `PlayerHit.cs` reported the pickup to `MissionManager` twice; removed the duplicate call |
| B11 | S2 | Every time | Pause, open Settings, press Escape (PC) or Back (Android): the game resumes with the Settings panel still on screen | All / 0.7.0 | Fixed 1 Dec | `PauseMenu.cs`: Back closes Settings first and stays paused; resuming always hides Settings |
| B12 | S3 | Every time | Pause, then tap the Shield or Magnet button: the power-up starts while paused | All / 1.0.0 dev | Fixed 6 Dec | `PowerUps.cs`: `CanUse()` only allows activation while the state is Playing and the game is not paused |
| B13 | S2 | Always | TOTAL PSS after a full run is 505 MB, over the 300 MB budget (374 MB in 0.7.0) | S26+ / 1.0.0 (code 11) | Known issue | Next: Memory Profiler snapshot; likely cuts are texture sizes on the dining materials and streaming the music |
| B14 | S3 | Always | INTERNET (and ACCESS_LOCAL_NETWORK) still in the merged manifest although nothing uses the network | All / 1.0.0 (code 11) | Known issue | Find the package that merges it (Library/Bee/.../unityLibrary/src/main/AndroidManifest.xml) and remove or override it; privacy statement says so |

## Before and after numbers
To fill from the next dev build (same phone, same section, 30 s, `FrameTimeSampler`):

| Fix | Before (avg / p99) | After (avg / p99) | Build |
|---|---|---|---|
| B4 tier fix | 16.67 / 16.93 ms (CA2 baseline, 0.7.0) | _pending_ | _pending_ |
| B7 texture fix (memory) | TOTAL PSS 374 MB (0.7.0) | _pending_ | _pending_ |
