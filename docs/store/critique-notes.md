# Critique notes (self-critique), written Tue 1 Dec 2026

I wasn't at the Wed 18 Nov critique session, so there were no live peer votes. This is a self-critique of the Pack 2 assets against the lab rubric. The outside feedback comes from the 10 survey responses (`docs/CA3/survey/`), which are real players and not a classroom vote. I haven't invented any vote counts.

Method: score each item 1 to 5 against the rubric. Write it as **see** (what I notice first), **feel** (what it promises) and **change** (one edit).

## Round 1: icon (`icon-512.png`)
- Test: shrunk to 48 px on a dark and a light background (`icon-48-test.png`).
- **See:** one subject (the burger character), orange background and no text. The eyes and the red nose still read at 48 px.
- **Feel:** a cartoon character game, which matches the tone.
- **Score:** 4/5. The thin legs disappear at 48 px, but the silhouette still reads.
- **Outside evidence:** 6 of 10 survey respondents named the burger character as the thing to keep, so the icon puts the strongest asset up front.
- **Change:** none to the store icon. Make the in-APK launcher icon from it as two layers (Change 1).

## Round 2: screenshots
- **See:** the Pack 2 capture plan puts gameplay first and never a menu.
- **Score:** not scored yet. The final screenshots get re-captured from the release build with the HUD hidden.
- **Change:** order for the re-shoot is (1) a jump over a knife, (2) a slide under a dish rack, (3) a lane change mid-air, (4) the mission or result screen.

## Round 3: short description
| | Text | Chars | Verb | Feeling | Hook |
|---|---|---|---|---|---|
| A | Swipe a runaway burger past knives, bottles and dish racks. How far can you go? | 79 | swipe | weak | endless distance |
| B | Dodge, jump and slide a nervous burger through a kitchen that wants it cooked. | 78 | dodge, jump, slide | nervous, threatened | the kitchen is the enemy |

- Both are under 80, so both are valid.
- **Winner: B.** It has the verbs and a feeling, and names the twist, which is what the rubric asks for. A's question ending is generic.
- **Change:** use B as the store short description (Change 2).

## Changes made
| Asset | Reason | New file |
|-------|--------|----------|
| Launcher icon | Android needs a two-layer adaptive icon. The store icon alone left the default Unity icon on the home screen | `launcher-background.png`, `launcher-foreground.png` (432x432, silhouette inside the central 264). Assigned in Player > Android > Icon > Adaptive |
| Short description | B gives the verbs and a feeling and names the twist; A ends on a generic question | `descriptions.md` (B marked as the chosen one) |

## Survey status
- Responses: **10 of 10 minimum** (form closed 29 Nov).
- Raw export: `docs/CA3/survey/` (untouched copy).
