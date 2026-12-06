# Performance

Full CA2 baseline: [`../CA2/Performance_Baseline.md`](../CA2/Performance_Baseline.md) · Targets: [`../CA3/Targets.md`](../CA3/Targets.md)

## Devices
| Device | SoC / RAM | Display | Tier (auto) |
|---|---|---|---|
| Samsung Galaxy S26+ (SM-S947B), Android 17 | Exynos s5e9965 / 12 GB | 1080x2340, 120 Hz | High (>= 8 GB) |
| Second phone | _pending_ | | |

## Frame time
| Build | Mode | Avg | p99 | Source |
|---|---|---|---|---|
| 0.7.0 (code 9) | Balanced, 60 fps | 16.67 ms | 16.93 ms | CA2 baseline, 85 samples over 20 min |
| 1.0.0 dev (code 10), 4 Dec | Balanced, 60 fps, Mid/High tier, full run (kitchen + dining room) | 16.67 ms | 16.93 ms (median of 22; range 16.83–17.01) | `FrameTimeSampler`, same method as CA2; first sample (startup, 18.43 ms) excluded |

**Result:** walls, ceiling and light strip, fog, sound, power-ups, spawn pop-in and the dining room biome were all added between 0.7.0 and 1.0.0 with no change to average or median p99 frame time. The worst p99 window fell from 17.43 to 17.01 ms, inside the 17.5 ms target in `CA3/Targets.md`.

## Memory
| Build | TOTAL PSS | Notes |
|---|---|---|
| 0.7.0 | 374 MB | Native 291 MB, Graphics 57.5 MB |
| 1.0.0 release (code 11), 6 Dec | **505 MB** | after one full run (both biomes). **Up 131 MB**: the texture compression fix (B7) was outweighed by the content added for CA3 (dining room floor, wall and ceiling materials, Tiles010, about 15 extra dining models, music and sounds, a 100 m corridor). Over the 300 MB MDA budget; next step is a Memory Profiler snapshot to find the largest native allocations |

## GC allocations per frame
51 B, all from Unity's Input System; 0 B from my scripts (CA2, 0.7.0).

## Thermals
- 10-min soak (0.7.0, S26+): +1.7 °C, `NoWarning` throughout, no throttling.
- Since CA2: `ThermalScaler` drops the render scale to 80% at `ThrottlingImminent`, and also caps at 30 fps at `Throttling`; `ThermalOverlay` shows the warning level, temperature trend and tier on the HUD (dev builds).

## Device tiers (Week 9)
| Tier | Rule | Quality | Target fps |
|---|---|---|---|
| Low | < 4 GB RAM | URP-Low: no MSAA, scale 0.75, no shadows | 30 |
| Mid | 4 to 8 GB | URP-Mid: 2x MSAA, scale 0.9, 1024 shadows | 60 |
| High | >= 8 GB | URP-High: 4x MSAA, scale 1.0, 2048 shadows | 60 |

The player can override the tier in Settings.

## Start-up and size
| Build | Cold start (median of 3) | Warm | APK |
|---|---|---|---|
| 0.6.0 / 0.7.0 | 85 ms | 49 ms | 55.5 MB |
| 1.0.0 release (code 11) | 94 ms | not measured | **37.5 MB** (ARM64 only; was 55.5 MB) |

## Traces
Perfetto and Profiler captures go in [`../CA3/perf/`](../CA3/perf/) (_pending_).

## Before and after per fix
See [bugs.md](bugs.md#before-and-after-numbers).
