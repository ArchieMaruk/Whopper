# Survey: Pack 3 closed test

- **Responses:** 10 (form closed Sun 29 Nov 2026)
- **Raw export (untouched):** [`../CA3/survey/responses-2026-12-01.xlsx`](../CA3/survey/responses-2026-12-01.xlsx)
- **Build tested:** 9 of 10 entered `28fbc052` (0.6.0, versionCode 8, the shared APK) and 1 entered `b84fe7de` (0.7.0). `28fbc052` is also the example in the question text, so some answers may have been copied, and the column is treated as indicative only.
- **Average play time:** 9.3 min (median 8)

## Ratings (1 to 5, n = 10)
| Question | Avg | Lowest |
|---|---|---|
| Smoothness | 4.0 | 3 (x3) |
| Heat (5 = stayed cool) | 4.6 | 3 |
| Battery drain (5 = barely used) | 4.7 | 3 |
| Control responsiveness | 4.3 | 3 (x2) |
| I understood the goal | 4.6 | 3 |
| I wanted one more go | 4.0 | 3 (x3) |
| Difficulty felt fair | 4.5 | 4 |

## Tagged "one thing to fix" comments
| # | Comment (short) | Tag |
|---|---|---|
| 1 | Sometimes jump doesn't register | bug |
| 2 | Add more content | wish |
| 3 | None | - |
| 4 | Change the slide obstacle | difficulty |
| 5 | More content to make it more immersive | wish |
| 6 | More content for the upgrades | wish |
| 7 | Make sure it runs on older phones | performance |
| 8 | More polish | wish |
| 9 | The timing for sliding under the dish rack | difficulty |
| 10 | Animations | wish |

**Counts:** wish 5, difficulty 2, bug 1, performance 1, none 1. Separately, 2 of 10 reported "Not Responding" on first launch.

## Insights
| # | Insight | Evidence | Change | Landed in |
|---|---|---|---|---|
| 1 | The burger character is the hook | 6/10 named it as the thing to keep | Kept. It's the store icon, the feature graphic and the launcher icon | 0.7.0+ |
| 2 | Some phones hit "Not Responding" on first launch | 2/10 (S24, S25), both on first start; both went on to play 5 to 8 min | Logged as B1; see [bugs.md](bugs.md) | under investigation |
| 3 | Players want more content | 5/10 "wish" comments (content, upgrades, polish, animations) | Side walls and scenery along the track | planned |
| 4 | The slide obstacle is hard to time | 2/10 | Thinner dish rack hitbox so the slide window is fairer | planned |
| 5 | Jump input sometimes missed | 1/10 comment; responsiveness has two 3s | Jump buffer: a swipe up just before landing still jumps (`RunnerController.cs`, 0.15 s) | done 1 Dec, next build |
| 6 | Performance felt fine on the devices tested | heat 4.6, battery 4.7, smoothness 4.0 | No change. Matches the +1.7 °C 10-min soak (see [performance.md](performance.md)) | - |
| 7 | The Week 9 control changes landed | 4/10 named air control, slam into slide or the squish as the thing to keep | Kept | - |

## Bias
- Every respondent used a recent Samsung phone (S23 Ultra to S26+, plus 1 "Other"), so older and low-RAM phones are not represented. That's why the Low tier (Week 9) was tested only by forcing it, not on a real low-end phone.
- Respondents were from different groups, not one class group.
