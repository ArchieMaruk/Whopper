# Reflective Journal: Whopper (CA3)

Archil Marukashvili · Mobile Game Development (A12581) · Weeks 9 to 12 · Final build 1.0.0 (versionCode 10)

Whopper is a portrait endless runner for Android. You steer a burger through three lanes of a kitchen, jumping knives, sliding under dish racks and collecting coins. This journal covers the final sprint from the CA2 slice (0.7.0) to the release build (1.0.0). The day-by-day log is in `docs/dev-journal.md`, and the evidence it points to is in `docs/QA/`.

## Timeline

| Date | Milestone |
|---|---|
| Wed 11 Nov | CA2 showcase. Feedback: side walls, a biome-change moment, and an About screen |
| Sun 15 Nov | CA2 submitted. 0.7.0 (`b84fe7de`), 10-minute soak +1.7 °C, p99 16.93 ms |
| Mon 16 Nov | Async Pack 2: store presence deck (icon, screenshots plan, descriptions, competitor scan) |
| Wed 18 Nov | Week 10 Lab A store assets: 512 px icon, 1024x500 feature graphic, two short descriptions |
| Sun 29 Nov | Pack 3 survey closed with 10 responses |
| Tue 1 Dec | Device tiers, thermal scaler, resume guard, safe area, jump buffer, About screen, release checklist, QA pack |
| Wed 2 Dec | Showcase postponed by the lecturer |
| Fri 4 Dec | Side walls, ceiling lights, fog, sound, shield and magnet, dining room biome at 1000 m; dev-build measurements |
| Sun 6 Dec | UI restyle, gold coins, death squash, final signed APK (versionCode 11), submission |


## Structured reflection

As in CA2, I use a shortened version of Gibbs' reflective cycle (Gibbs, 1988): what happened, what was good or bad about it, why, and what I did next.

### 1. Device tiers, and the two scripts that were quietly undoing them

**What happened.** In Week 9 Lab A I added three quality levels (Low, Mid and High), each with its own URP asset. Low has no MSAA, a 0.75 render scale and no shadows. Mid has 2x MSAA, 0.9 and 1024 shadows. High has 4x MSAA, 1.0 and 2048 shadows. A `DeviceTier` script picks one from the phone's RAM (under 4 GB is Low, under 8 GB is Mid, otherwise High). It also sets 30 fps on Low and 60 fps on the others. A Settings dropdown lets the player override it.

**Evaluation.** The tier code was correct, but when I traced what actually ran at startup, two older scripts were overriding it. `Bootstrap` still set `Application.targetFrameRate = 60` from Week 5, so a Low-tier phone would never get its 30 fps cap. `PerformanceMode` (Week 7) reset the URP render scale to a hard-coded 1.0 whenever Balanced mode was applied. That wiped out Low's 0.75 and Mid's 0.9.

**Analysis.** Nothing crashed or logged an error; every tier would simply have run the same. This is the same lesson as CA2's impossible chunks: values that are each fine on their own break when another system also writes them. The fix was to give one script ownership of each value. `DeviceTier` now runs first (Script Execution Order -100), Bootstrap no longer touches the frame rate, and `PerformanceMode` remembers the tier's own render scale and scales from that (x0.8 for High FPS) instead of resetting it.

**Action.** I added a tier row to the test plan: force Low in Settings, restart, and check that it runs at 30 fps with URP-Low. The tier is also logged in `session_start`.

### 2. Resume robustness

**What happened.** Week 11 Lab A asked us to check that async loops survive the app being backgrounded. My hazard spawner is an `Awaitable` loop. Pausing set `Time.timeScale` to 0, but the loop itself kept its place and was never cancelled.

**Evaluation and analysis.** With time scaled to 0 the wait mostly holds, but the loop and the pause state were not linked. Resuming quickly or repeatedly could leave the next chunk's timing out of step with the run, and the Week 8 resume test would not have caught it, because it only checked that the game paused. I rewrote the spawner with the lab's ResumeGuard pattern. It cancels the loop's `CancellationTokenSource` when `LifecycleGuard` reports a pause, and starts a fresh loop on resume. The fresh loop waits one gap first, so a chunk never appears the instant the player comes back. `OperationCanceledException` is the expected path and is caught.

**Action.** Six resume cases go in `docs/CA3/qa/resume-tests.md`, run on the final build.

### 3. Listening to the survey

**What happened.** Ten people answered the Pack 3 survey. Averages out of 5 were: smoothness 4.0, heat 4.6, battery 4.7, responsiveness 4.3, understood the goal 4.6, wanted one more go 4.0, and difficulty felt fair 4.5. Players spent 9.3 minutes on average. I tagged each "one thing to fix" comment: wish 5, difficulty 2, bug 1, performance 1.

**Evaluation.** The clearest positive was the character: 6 of 10 named the burger as the thing to keep, so I kept it as the icon, the feature graphic and the launcher icon. The clearest problem was that two testers (Galaxy S24 and S25) saw "Not Responding" on first launch. Both relaunched and then played for 5 to 8 minutes. I could not reproduce it on my S26+, where cold start is 85 ms. I ranked it S2 rather than S1 in `docs/QA/bugs.md` because a workaround exists, and recorded what I will check next.

**Analysis and action.** One tester said the jump "sometimes doesn't register", and responsiveness had two 3s. I think the cause is a swipe that arrives a few frames before landing: the old `Jump()` simply returned if the burger was in the air. I added a 0.15 s jump buffer to `RunnerController`. A swipe up just before landing is remembered and fires on landing, and the latest input wins if the player swipes down instead. Two testers found the dish rack hard to time, which I plan to fix with a thinner collider. Five "wish" comments asked for more content, and that matches the CA2 showcase feedback about side walls.

The survey has limits. Every respondent used a recent Samsung phone, so the Low tier has only been tested by forcing it. Nine of ten entered `28fbc052` as the build ID, which is both the shared 0.6.0 APK and the example in the question, so I treat that column as indicative only.

## Performance story

**Before (Week 3, Galaxy A02s).** The game was CPU-bound. Halving the render scale only moved the frame time from 16.85 to 17.14 ms, and `Gfx.WaitForPresentOnGfxThread` was 0.00 ms. The main thread drew 200 stress cubes one at a time and produced 59 B of garbage per frame. Cold start was 716 ms.

**Fix and after (Week 5).** I pooled every hazard (16 prewarmed per pool) and wrote the spawner with `Awaitable`. Garbage fell from 59 B to 18 B per frame, with 0 B from my scripts, and frame time held at 16.71 ms average and 16.80 ms p99. Moving scene loading into a persistent loader cut cold start from 716 to 453 ms.

**New phone, new problem (Weeks 8 to 9, Galaxy S26+).** Frame time was never the issue on the S26+. It averaged 16.67 ms, p99 was 16.93 ms over 20 minutes, there was about 2 ms of real CPU work per frame, and a 10-minute soak added only +1.7 °C with no thermal warnings. Memory was the issue: TOTAL PSS was 374 MB after 5 minutes, over my 300 MB budget. The Profiler showed most of that was Native (291 MB), and some of my textures were imported carelessly. The floor texture was set to Sprite with no mipmaps at 2K, and the menu background was uncompressed. For CA3 I set the floor to a normal texture with mipmaps and an Android override of 1024 ASTC 6x6, the normal map to 1024 ASTC 4x4, and the menu background to 2048 ASTC 4x4.

**After (final build, S26+).** TOTAL PSS **505 MB** (was 374 MB). Frame time **16.67 / 16.93 ms** avg/p99 (1.0.0, one full run through both biomes), the same as 0.7.0, even after adding a second biome, walls, ceiling, sound and power-ups; the worst p99 window fell from 17.43 to 17.01 ms. Cold start **94 ms**. APK **37.5 MB** (was 55.5 MB). Memory went the wrong way: the texture fix was outweighed by the second biome's materials, models and audio. It is now my biggest open issue, and a Memory Profiler snapshot is the next step.

**Thermals.** Since the S26+ never got warm, I made the game ready for phones that do. `ThermalScaler` lowers the render scale to 80% at `ThrottlingImminent` and also caps at 30 fps at `Throttling`, restoring both at `NoWarning` (Unity Technologies, 2026a). `ThermalOverlay` shows frame time, the warning level, the temperature trend and the tier on the HUD in dev builds.

## Release readiness

Week 12 Lab A was mostly about removing things. I removed the CA2 back button's `Application.Quit()` call: Back on the main menu now moves the app to the background with `moveTaskToBack`, which follows Android's guidance that games shouldn't have a quit button (Android Developers, 2026a). The debug "Shot" and "Probe" buttons were still visible in the Game scene, on top of the pause menu. I also didn't know where `FrameTimeSampler` was until I searched the scene files for its script GUID and found it on a Bootstrap object in the Game scene rather than in Boot. All three are now off.

The release checklist (`docs/QA/release-checklist.md`) records:
- version 1.0.0, versionCode 10
- target API 36, Google Play's current floor (Google, 2026). API 37 failed to build, because Unity saved the new SDK as `android-37.0` while Gradle looked for `android-37`; reading `Editor.log` found it in minutes
- ARM64 only, IL2CPP
- the CA1 keystore stored outside the repository
- Development Build off

I also turned Unity's Diagnostics Data off and left Internet Access on Auto. My CA1 privacy statement admitted that Unity contacted its servers and promised to fix that before release, and the 1.0.0 statement now says the game sends nothing. I'll confirm that with `dumpsys` on the final APK rather than assume it.

The About screen shows the title, version, build ID, build date, git hash, device, Android version, tier and Unity version. An editor script (`IPreprocessBuildWithReport`) stamps the date and hash before every build, so they can't go stale (Unity Technologies, 2026b). I also replaced an empty `SafeArea` stub with a working one in all three scenes, so the HUD no longer sits under the camera cutout. The launcher icon is now a proper two-layer adaptive icon, with the burger inside the central 264 px safe zone (Android Developers, 2026b).

## What I would do differently

I would test on a low-end phone throughout, not only at the start. Changing to the S26+ in Week 8 made performance look solved. But the two "Not Responding" reports and the "older phones" comment both came from outside my test setup, and I had no cheap phone left to check them on. I would also have searched the project for debug objects and hard-coded settings each week instead of at release. Every bug in deep-dive 1 and in the release checklist was something that worked when I wrote it and was forgotten later.

## AI use statement

I used Claude (Anthropic, 2026) throughout CA3. I used it to explain lab steps; to write and edit C# scripts (DeviceTier, TierDropdown, ThermalScaler, ThermalOverlay, AboutScreen, BuildInfoStamper, SafeArea, Sfx, PowerUps, BiomeManager, WindowWall, SlideSquash, and the HazardSpawner, BackButton, GameManager and RunnerController changes); to tag and summarise the survey; to make the launcher icon layers from my burger artwork; and to draft the QA documents and this journal from my notes and measurements. I did the Unity editor work myself and checked each change in the editor. Every number in this journal comes from my own captures, the survey export or the docs linked above. I edited the AI's drafts and I'm responsible for the final content.

## References

Android Developers (2026a) *Core app quality guidelines*. Available at: https://developer.android.com/docs/quality-guidelines/core-app-quality (Accessed: 1 December 2026).

Android Developers (2026b) *Adaptive icons*. Available at: https://developer.android.com/develop/ui/views/launch/icon_design_adaptive (Accessed: 1 December 2026).

Anthropic (2026) *Claude* [AI assistant]. Available at: https://claude.ai (Accessed: 1 December 2026).

ambientCG (2026a) *Tiles010* [CC0 texture]. Available at: https://ambientcg.com/view?id=Tiles010 (Accessed: 1 December 2026).

ambientCG (2026b) *Tiles074* [CC0 texture]. Available at: https://ambientcg.com (Accessed: 10 November 2026).

Gibbs, G. (1988) *Learning by Doing: A Guide to Teaching and Learning Methods*. Oxford: Further Education Unit, Oxford Polytechnic.

Google (2026) *Target API level requirements for Google Play apps*. Play Console Help. Available at: https://support.google.com/googleplay/android-developer/answer/11926878 (Accessed: 1 December 2026).

Kenney (2026) *Food Kit* [CC0 3D models]. Available at: https://kenney.nl/assets/food-kit (Accessed: 9 November 2026).

Lousberg, K. (2026) *KayKit Restaurant Bits* [CC0 3D models]. Available at: https://kaylousberg.itch.io/restaurant-bits (Accessed: 9 November 2026).

Unity Technologies (2026a) *Adaptive Performance*. Unity Manual 6.6. Available at: https://docs.unity3d.com/6000.6/Documentation/Manual/ (Accessed: 1 December 2026).

Unity Technologies (2026b) *IPreprocessBuildWithReport*. Unity Scripting Reference 6.6. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Build.IPreprocessBuildWithReport.html (Accessed: 1 December 2026).

Zane Little Music (2023) *Flowerbed Fields [Loop]* [CC0 music]. Available at: https://opengameart.org/content/flowerbed-fields-loop (Accessed: 1 December 2026).
