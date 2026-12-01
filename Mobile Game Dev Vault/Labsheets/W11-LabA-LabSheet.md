# Week 11, Lab A (2h): Quality evaluation: traces and resume robustness

**Module:** Mobile Game Development (A12581) · **Engine:** Unity 6.6 · **Platform:** Android (sideload) · **Date:** Mon 23 Nov 2026
**Feeds:** CA3 Performance & Quality Dossier + Final Build (due Sun 6 Dec 2026, 23:59): performance page (section B) and test plan (section C) · **LOs:** LO4

> **Goal:** Measure the three things that define quality on a phone: stable frame time under heat (Perfetto), the cost of one heavy frame (AGI), and reliable resume (an Awaitable pattern with a CancellationToken tied to pause, verified against six lifecycle cases).

## What you will complete today
1. A 10-second Perfetto trace of your heaviest section, with a screenshot of the frame track and the average and 99th percentile frame time written under it.
2. An AGI capture of one heavy frame with draw calls, render passes, overdraw and CPU-versus-GPU bound answered.
3. The `ResumeGuard` pattern applied to every timed Awaitable in your game.
4. A six-case resume test table in `docs/CA3/qa/resume-tests.md`.
5. Evidence filed under `docs/CA3/perf/` and `docs/CA3/qa/`.

## Pre-flight
- Current build installed on your phone: a **release** build for the Perfetto numbers and a **Development Build** for AGI.
- Android 11 or newer on the phone for the `adb shell perfetto` command line (older phones: use the Perfetto UI record flow, which needs Chrome and WebUSB).
- Android GPU Inspector installed on your laptop (see references) and your phone in the supported list; if not, the fallback in Part B is the Unity Profiler Rendering module.
- Your Week 3 baseline numbers (draw calls, frame time) and the Week 7 thermal soak result to compare against.
- Your Week 8 test plan template.
- A neighbour with a phone who can ring you during Part D.

## Part A: Record and read a Perfetto trace (~20 min)
1. Install the release build. Play to the heaviest section (boss wave, densest chunk, largest board) and keep it there.
2. From a terminal on the laptop:

```bash
# 1) Record 10 s of scheduling, CPU frequency and frame data
#    while you play a heavy section of your game
adb shell perfetto -o /data/misc/perfetto-traces/pace.pftrace \
  -t 10s sched freq idle gfx view input

# 2) Pull it into your evidence folder
adb pull /data/misc/perfetto-traces/pace.pftrace docs/CA3/perf/
```

3. No terminal, or the command is rejected? Open https://ui.perfetto.dev, **Record new trace > Android > WebUSB**, tick **Scheduling details**, **CPU frequency** and **Frame timeline**, **Start recording**, play for 10 s, **Stop**, then download the file into `docs/CA3/perf/`.
4. Open https://ui.perfetto.dev and drag the file in. Find your package name in the process list and expand it. Read the frame track: even gaps are good pacing; long bars are janky frames.
5. Count the frames longer than 16.7 ms and divide by the total frames: that is your jank rate. Look at the `freq` track: CPU clocks dropping during the trace mean thermal throttling, not your code.
6. Screenshot the frame track. Under it, write the average and 99th percentile frame time (from your Week 3 baseline method or the Lab B sampler) into `docs/CA3/perf/perfetto-2026-11-23.md`.

*Expected result: `pace.pftrace`, a screenshot, and two numbers with a one-line reading of the freq track.*

## Part B: AGI capture of one heavy frame (~20 min)
1. Get AGI and install it: https://github.com/google/agi/releases
2. Install the Development Build. Open AGI, connect the phone, choose your package, **Capture** with the Frame Profiler on the same heavy section.
3. Answer four questions in `docs/CA3/perf/agi-2026-11-23.md`, with a screenshot each:
   - **Draw calls**: how many? Compare with Week 3. SRP Batcher and static batching should have cut the number.
   - **Render passes**: how many? Each post-processing effect and each camera is a pass.
   - **Overdraw**: where is it? Transparent particles and full-screen UI panels are the usual suspects.
   - **CPU or GPU bound**: GPU time under 16.7 ms while frame time is over means the CPU is the limit; look at Update and physics in the Unity Profiler.
4. If AGI cannot capture on your phone, use **Window > Analysis > Profiler** attached to the device with the Rendering module for draw calls and batches, and Perfetto for pacing. Say so in the file.

*Expected result: one bottleneck named, with a number, that becomes a fix in Lab B.*

## Part C: Apply the ResumeGuard pattern (~20 min)
1. Create `Assets/Scripts/Lifecycle/ResumeGuard.cs`:

```csharp
using System.Threading;
using UnityEngine;
public class ResumeGuard : MonoBehaviour
{
    private CancellationTokenSource _cts = new();
    private bool _paused, _done;
    private void Start() => _ = BossTimerAsync(_cts.Token);
    private void OnDestroy() => _cts.Cancel();
    private void OnApplicationPause(bool paused)
    {
        if (paused == _paused) return;   // repeat, or launch (false)
        _paused = paused; _cts.Cancel(); _cts = new(); // stop awaits
        if (paused) { /* save state */ return; }
        if (!_done) _ = BossTimerAsync(_cts.Token); // if not fired
    }
    private async Awaitable BossTimerAsync(CancellationToken ct)
    {
        try { await Awaitable.WaitForSecondsAsync(5f, ct); Spawn(); }
        catch (System.OperationCanceledException) { }   // on pause
    }
    private void Spawn() { _done = true; Debug.Log("Boss spawned"); }
}
```

2. Attach it to an empty object, build, play, and test the shape: press Home at second 3, come back at second 10. Logcat must show one "Boss spawned" five seconds after you tap Resume on your Week 2 pause menu (the menu holds time at 0, so the wait counts from Resume), never two. Then press Home again and come back: no second "Boss spawned", because a timer that has fired is not restarted.
3. Now apply the shape to your own timed Awaitables (wave spawner, combo timer, idle tick, offline reward), driven by your Week 2 pause menu instead of `OnApplicationPause`: in a `LifecycleGuard.PausedChanged` handler, on `true` cancel and replace the source, on `false` restart every loop that has not finished (a one-shot timer restarts only if it has not fired). Back and the notification shade raise `PausedChanged(true)` without any `OnApplicationPause(true)`, so a cancel only in `OnApplicationPause` would leave a frozen copy that fires alongside the new one. Keep your own paused flag in the handler and ignore a call that does not change it, as the snippet does with `_paused`. `WaitForSecondsAsync` throws `OperationCanceledException` when cancelled; catch it, it is the expected path.
4. Replace the `/* save state */` comment with your real work: save on pause, and on resume reload or validate the save before the loops restart. For offline progression store `System.DateTime.UtcNow` on pause and compare on resume; do not trust `Time.time` across a background period.
5. Anything that must stop on quit: link with `Application.exitCancellationToken` using `CancellationTokenSource.CreateLinkedTokenSource`.

*Expected result: no timer in your game can fire twice or keep running while the app is paused.*

## Part D: Run the six-case resume matrix (~25 min)
Create `docs/CA3/qa/resume-tests.md` with columns: case, expected, observed, pass or fail, Logcat line if failed. Run each case on the release build with Logcat open (`adb logcat -s Unity`).

1. **Home button**, then reopen from Recents after 30 seconds.
2. **Incoming call**: your neighbour rings you mid-run; answer, hang up, return to the game.
3. **Notification shade** pulled down and released. This fires `OnApplicationFocus(false)` only; Home and calls fire `OnApplicationPause(true)`. Decide whether your game should pause on focus loss and make it consistent.
4. **Screen lock** with the power button, unlock after a minute.
5. **Rotation**, if you allow it: UI stays inside the safe area, no drift.
6. **Process death**: background the game, then `adb shell am kill com.yourname.game`, reopen from the launcher; the save must load and the player must land somewhere sensible.

Three checks per case: state intact, audio and timers resume once, no exception in Logcat.

*Expected result: six rows, each pass or fail with evidence; failures become S1 or S2 entries in Lab B.*

## Part E: File the evidence (~10 min)
1. `docs/CA3/perf/`: `pace.pftrace`, the frame-track screenshot, `perfetto-2026-11-23.md`, `agi-2026-11-23.md` with screenshots.
2. `docs/CA3/qa/resume-tests.md`.
3. Journal entry: what the trace showed, what AGI named, what the resume matrix broke.

## Troubleshooting
- **`perfetto` command fails with "unknown option" or permission error** -> Android 10 or older; use the Perfetto UI record flow with WebUSB, or update the phone.
- **Trace shows no frame track for your app** -> the `gfx` and `view` categories were not enabled, or the app was not in the foreground during the 10 s; record again with the game visible.
- **AGI cannot connect or capture** -> unsupported GPU driver or not a Development Build; use the Unity Profiler Rendering module and note the fallback.
- **Boss spawned twice after resume** -> one of four causes: a timer that had already fired was restarted (keep a flag such as `_done`); the `OnApplicationPause(false)` Android sends at launch started a second copy (ignore a call that does not change the pause state); the old source was not cancelled before the new one was made (a pause from back or the shade must cancel too), or an await in the loop was not given the token; or there are two instances of the script.
- **`OperationCanceledException` logged as an error** -> the catch is missing on one of your own loops; every awaited call that takes the token needs it.
- **Process-death case loses progress** -> you save on quit instead of on pause; move the save call into `OnApplicationPause(true)`.

## Checkpoints to commit
1. `docs/CA3/perf/pace.pftrace`, frame-track screenshot, `perfetto-2026-11-23.md`.
2. `docs/CA3/perf/agi-2026-11-23.md` with screenshots.
3. `Assets/Scripts/Lifecycle/ResumeGuard.cs` and the token change in your own timed scripts.
4. `docs/CA3/qa/resume-tests.md` with six rows.

## Exit ticket
Post a screenshot of your Perfetto frame track with the average and 99th percentile frame time written under it in the Moodle forum.

## Reference links
- Perfetto documentation, recording Android traces: https://perfetto.dev/docs/getting-started/local-android-trace-recording
- Perfetto UI: https://ui.perfetto.dev
- Android GPU Inspector: https://developer.android.com/agi
- Unity 6.6 Manual, Awaitable completion and continuation (cancellation, `Application.exitCancellationToken`): https://docs.unity3d.com/6000.6/Documentation/Manual/async-awaitable-continuations.html
- Unity 6.6 Script Reference, `Awaitable.WaitForSecondsAsync`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Awaitable.WaitForSecondsAsync.html
- Unity 6.6 Script Reference, `Application.exitCancellationToken`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Application-exitCancellationToken.html
- Unity 6.6 Script Reference, `MonoBehaviour.OnApplicationPause`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/MonoBehaviour.OnApplicationPause.html
- Unity 6.6 Script Reference, `MonoBehaviour.OnApplicationFocus`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/MonoBehaviour.OnApplicationFocus.html
- Unity 6.6 Manual, Profiler overview: https://docs.unity3d.com/6000.6/Documentation/Manual/Profiler.html
- Android Debug Bridge (`adb shell am kill`, `adb logcat`): https://developer.android.com/tools/adb
