# Known Issues – Whopper 1.0.0 (versionCode 11)

## Open

### 1. Memory over budget

- Scenario: one full run through both biomes
- Steps: play a run, stay on the Result page, then `adb shell dumpsys meminfo com.archil.whopper`
- Expected: TOTAL PSS under 300 MB (MDA budget)
- Actual: TOTAL PSS 505 MB (374 MB in 0.7.0); the dining room materials, models and audio outweighed the texture compression fix
- Build: 1.0.0 (code 11), Galaxy S26+, Android 17
- Next: Memory Profiler snapshot; smaller dining textures; stream the music

### 2. INTERNET permission still requested

- Steps: `adb shell dumpsys package com.archil.whopper | findstr android.permission`
- Expected: VIBRATE only
- Actual: INTERNET, ACCESS_LOCAL_NETWORK, VIBRATE; nothing uses the network and the game plays the same in airplane mode
- Next: find the package that merges it into the manifest and remove or override it

### 3. Some hazard models are smaller than their collider

- Scenario: normal play
- Actual: every model in a hazard shares one box collider, so smaller models (e.g. cupcake) can hit slightly before they appear to touch
- Workaround: the larger models were scaled to fill the box (e.g. the cake)

### 4. Startup "Not Responding" reported by 2 of 10 testers

- Scenario: first launch on Galaxy S24 and S25 (build 0.6.0)
- Actual: Android showed "Not Responding" once; relaunching worked
- Not reproduced on the S26+ (cold start 94 ms on 1.0.0); see `docs/QA/bugs.md` B1

## Fixed

- Swipe only triggered on finger lift (9 Nov)
- Impossible three-wide hazard walls (11 Nov)
- No scenery beside the lane: walls, ceiling and light strip added (4 Dec)
- Burger floated while sliding; slide hitbox now stays on the floor (1 Dec)
- Pickups counted twice for missions (1 Dec)
- Back during Settings resumed the game with Settings open (4 Dec)
- Power-ups usable while paused (6 Dec)

Full list with repro steps and severities: `docs/QA/bugs.md`.
