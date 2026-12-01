# Week 11, Lab B (2h): Fix, re-test and build the QA evidence pack

**Module:** Mobile Game Development (A12581) · **Engine:** Unity 6.6 · **Platform:** Android (sideload) · **Date:** Wed 25 Nov 2026
**Feeds:** CA3 Performance & Quality Dossier + Final Build (due Sun 6 Dec 2026, 23:59): QA evidence pack (section C, 15 marks) and performance page (section B); Async Pack 3 (closes Sun 29 Nov 2026) · **LOs:** LO4

> **Goal:** Turn Lab A measurements and Pack 3 survey answers into a severity-ranked fix list, fix the top two with before and after numbers, check the privacy statement against the real build, and create the four-file QA evidence pack skeleton in `/docs/QA/`.

## What you will complete today
1. Pack 3 CSV exported, comments tagged, first insights drafted.
2. A severity-ranked bug list in `/docs/QA/bugs.md`.
3. Two fixes shipped and re-tested with `FrameTimeSampler` numbers before and after.
4. `docs/privacy-statement.md` corrected against permissions, network, files and SDKs of the current build.
5. `/docs/QA/` skeleton: `test-plan.md`, `performance.md`, `bugs.md`, `survey.md`.

## Pre-flight
- Lab A evidence in `docs/CA3/perf/` and `docs/CA3/qa/resume-tests.md`.
- Access to your Pack 3 survey responses; the form closes Sun 29 Nov 2026, 23:59.
- Your CA1 privacy statement (`docs/privacy-statement.md`).
- Your Week 8 test plan template and the Week 3 baseline sheet.
- A Development Build of the current project for the sampler, and the phone you used in Lab A (same phone for before and after).

## Severity (read before Part B)
- **S1 blocker**: crash, data loss, cannot progress, cannot resume. Fix first, even if rare. One S1 in the final build caps section A at a 2.2.
- **S2 major**: a feature is broken but a workaround exists; frame-time spikes over 33 ms in normal play. Fix in order of how often players hit it.
- **S3 minor**: visual glitch, text overflow, wrong sound. Batch them; the known-issues list is the honest home for leftovers.

Every entry needs repro steps, device, build versionCode, and a resolution or a known-issue note with workaround.

## Part A: Export and tag the survey (~20 min)
1. Export the CSV from your form into `docs/CA3/survey/responses-2026-11-25.csv`. Keep this file untouched; work in a copy or a sheet.
2. Tag every free-text comment with one word: **bug**, **UX**, **difficulty**, **performance**, **wish**. Add the tag as a new column.
3. Count the tags. The top three are your insight candidates.
4. Cross-check ratings against tags: a low fun score paired with performance tags is a frame-time problem, not a design problem.
5. Draft your first three insights in `/docs/QA/survey.md` using the four-part shape: insight, evidence (n of responses), change, build it landed in (or "won't fix, because").
6. Note bias: if most respondents are family or the same course group, say so.

*Expected result: tagged sheet, counts, three insights drafted; the target is 5 to 8 by Week 12 Lab A.*

## Part B: Build the ranked fix list (~15 min)
1. Create `/docs/QA/bugs.md` with a table: ID, severity, frequency (how many players or how often), repro steps, device and versionCode, status, resolution.
2. Pull in every known issue: Lab A resume failures, the AGI bottleneck, survey bug tags, your own backlog.
3. Sort: S1 first, then S2 by frequency, then S3 batched at the bottom.
4. Mark the top two as "in progress" with today's date.

*Expected result: a list you could hand to someone else and they would know what to fix first.*

## Part C: Fix the top two and re-test (~35 min)
1. Add `Assets/Scripts/Debug/FrameTimeSampler.cs`:

```csharp
using System.Collections.Generic;
using UnityEngine;

public class FrameTimeSampler : MonoBehaviour
{
    [SerializeField] private float windowSeconds = 10f;
    private readonly List<float> _ms = new(4096);
    private float _elapsed;
    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        _ms.Add(dt * 1000f);
        _elapsed += dt;
        if (_elapsed < windowSeconds) return;
        _ms.Sort();
        float sum = 0f;
        foreach (float v in _ms) sum += v;
        float p99 = _ms[(int)((_ms.Count - 1) * 0.99f)];
        Debug.Log($"FT avg {sum / _ms.Count:F2} ms p99 {p99:F2} ms");
        _ms.Clear(); _elapsed = 0f;
    }
}
```

   The list is pre-sized and sorted in place, so the sampler adds no per-frame allocation and does not pollute the numbers. `unscaledDeltaTime` keeps pause menus and slow motion from skewing the window.

2. Attach it to a persistent object, Development Build, install, play the same heavy section as Lab A for 30 seconds. Read three `FT` lines with `adb logcat -s Unity | grep FT` (Git Bash) or by filtering `FT` in **Window > Analysis > Android Logcat**. Record the **before** numbers in the bug entry.
3. Fix bug 1. Typical fixes from Lab A findings: pool the particle system that spawns per hit; disable the post-processing pass that costs a render pass on your tier; move the allocation out of Update; add the `ResumeGuard` token to the loop that fired twice.
4. Rebuild, install, same section, same phone, 30 seconds. Record the **after** numbers. Write the sentence the rubric wants: "p99 41 ms before, 19 ms after, build 12".
5. Repeat for bug 2. If the fix made no measurable difference, say so and revert it; a reverted fix with numbers is still evidence.
6. Disable the sampler component before any release build; it stays in the project for Week 12 re-tests.

*Expected result: two bug entries with before and after numbers and the build versionCode each landed in.*

## Part D: Privacy statement check (~15 min)
List four things from the actual build, then compare with `docs/privacy-statement.md` line by line.

1. **Permissions**: `adb shell dumpsys package com.yourname.game | grep -A8 requested`. INTERNET and VIBRATE are typical; anything else needs a sentence explaining why, or needs removing from the manifest.
2. **Network calls**: none unless you added them. Check **Edit > Project Settings > Services**: Analytics, Cloud Diagnostics and Ads must be off. Confirm with the phone in flight mode: the game must behave identically.
3. **Files written**: saves and screenshots under `Application.persistentDataPath`. Say so, and say they never leave the phone.
4. **Third-party SDKs**: Input System, Adaptive Performance and TextMeshPro collect nothing. Any analytics or ads SDK would; if you have one, the statement must name it.
5. Rewrite the statement so every sentence is true of the versionCode you will submit. Structure it around the six Data safety questions: collected or shared, what type, why, optional or required, encrypted in transit, deletable. You never upload, but the statement should answer what the form asks.

*Expected result: a statement that promises exactly what the build does, no more and no less.*

## Part E: Create the QA pack skeleton (~10 min)
Create `/docs/QA/` (this is the CA3 handout's folder layout) with four files, headings filled, today's evidence linked:

1. `test-plan.md`: the Week 8 matrix with results columns. Rows: resume and background, no network, rotation, battery saver, low RAM, cold start, warm start. Columns: device, build, pass or fail, notes. Link `docs/CA3/qa/resume-tests.md`.
2. `performance.md`: devices tested, average and p99 frame time, memory footprint, GC allocations per frame, thermal notes, before and after per fix. Link the Perfetto and AGI files in `docs/CA3/perf/`.
3. `bugs.md`: the Part B list.
4. `survey.md`: response count, insights, evidence, changes made, bias note; the raw CSV alongside in `docs/CA3/survey/`.

*Expected result: four files a marker can open in order and find every claim linked to evidence.*

## Troubleshooting
- **`FT` lines never appear** -> the object with the sampler is destroyed on scene load; put it on a `DontDestroyOnLoad` object, or check Logcat is filtering on the Unity tag.
- **Before and after numbers are not comparable** -> different section, different phone, or the phone was warm for one run and cold for the other; wait two minutes with the screen off between runs.
- **p99 worse after a fix** -> the fix added work (a new allocation, a new camera); revert, measure again, record both.
- **Permission you did not ask for appears in dumpsys** -> a package or plugin merged it into the manifest; find it in `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/src/main/AndroidManifest.xml`, and remove the package or override the permission.
- **Survey CSV has fewer rows than the form shows** -> export "all responses"; some tools export only the summary tab.
- **Fewer than 10 responses with four days left** -> re-share the QR to a different group today; note in `survey.md` what you did to widen the sample.

## Checkpoints to commit
1. `docs/CA3/survey/responses-2026-11-25.csv` (raw) and `/docs/QA/survey.md` with three or more insights.
2. `/docs/QA/bugs.md` ranked, with two entries showing before and after numbers.
3. `Assets/Scripts/Debug/FrameTimeSampler.cs`.
4. `docs/privacy-statement.md` corrected and dated.
5. `/docs/QA/test-plan.md` and `/docs/QA/performance.md` skeletons with links.

## Exit ticket
Commit /docs/QA/ with the four skeleton files and your ranked bug list, and post your top fix with p99 before and after in the Moodle forum.

## Reference links
- Unity 6.6 Script Reference, `Time.unscaledDeltaTime`: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Time-unscaledDeltaTime.html
- Unity 6.6 Manual, Android manifest and permissions in Unity: https://docs.unity3d.com/6000.6/Documentation/Manual/android-manifest.html
- Unity 6.6 Manual, Profiler overview: https://docs.unity3d.com/6000.6/Documentation/Manual/Profiler.html
- Android Logcat package: https://docs.unity3d.com/Packages/com.unity.mobile.android-logcat@latest
- Android permissions overview: https://developer.android.com/guide/topics/permissions/overview
- Play Console help, Data safety section: https://support.google.com/googleplay/android-developer/answer/10787469
- Android Debug Bridge (`dumpsys`, `logcat`): https://developer.android.com/tools/adb
- Android core app quality guidelines (stability and performance): https://developer.android.com/docs/quality-guidelines/core-app-quality
