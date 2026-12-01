# Test plan and results

Week 8 matrix with result columns. Resume details: [`../CA3/qa/resume-tests.md`](../CA3/qa/resume-tests.md) (_pending_).

| # | Scenario | Trigger | Expected | S26+ 0.6.0 (code 8) | S26+ final | 2nd phone final | Notes |
|---|---|---|---|---|---|---|---|
| 1 | Resume / background | Home, wait 30 s, relaunch (x10); force-stop and relaunch | Paused, silent, resumes in place; save intact | Pass | _pending_ | _pending_ | 10/10 cycles, coins kept |
| 2 | No network | Airplane mode before launch and mid-play | No hang or exception | Pass | _pending_ | _pending_ | |
| 3 | Rotation | Rotate mid-play | Stays portrait; safe area respected | Pass | _pending_ | _pending_ | [`rotation.png`](../CA3/qa/screens/rotation.png) |
| 4 | Battery saver | On, play 2 min | Frame cap respected; playable | Pass | _pending_ | _pending_ | |
| 5 | Low RAM | Trim memory, camera and browser, return | No black screen; save restored | Pass | _pending_ | _pending_ | RUNNING_CRITICAL |
| 6 | Cold start | `am start -W` x3 | TotalTime recorded; no hang | Pass, 85 ms | _pending_ | _pending_ | |
| 7 | Warm start | Home, relaunch | Resumes quickly | Pass, 49 ms | _pending_ | _pending_ | |
| 8 | Back button | Back on Menu, Game, Result | Menu: app goes to background, no quit. Others: go back a screen | n/a | _pending_ | _pending_ | added 1 Dec (B9) |
| 9 | Device tier | Settings, set Low, restart | 30 fps, URP-Low | n/a | _pending_ | _pending_ | added 1 Dec |
