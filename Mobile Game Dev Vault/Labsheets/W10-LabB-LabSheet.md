# Week 10, Lab B (2h): A/B critique: iterating your store presence

**Module:** Mobile Game Development (A12581) · **Engine:** Unity 6.6 · **Platform:** Android (sideload) · **Date:** Wed 18 Nov 2026
**Feeds:** CA3 Performance & Quality Dossier + Final Build (due Sun 6 Dec 2026, 23:59): journal evidence and presentation video slides; Async Pack 2 (due Tue 17 Nov 2026, 10:00); Async Pack 3 Peer APK Distribution & Survey (closes Sun 29 Nov 2026) · **LOs:** LO2

> **Goal:** Run three rounds of structured A/B critique on your Pack 2 assets, ship two concrete iterations, turn your winning icon into the two-layer launcher icon your APK needs, and check where your Pack 3 survey stands with eleven days left. No new code today: this is mostly a critique session.

## What you will complete today
1. A/B pairs prepared for icon, screenshots and short description, one variable per pair.
2. Three 15-minute critique rounds completed with votes and reasons recorded.
3. Two assets revised, re-exported and re-checked against the Lab A specs.
4. The adaptive launcher icon (foreground and background layers) set in Unity and checked on your phone's home screen.
5. Pack 3 survey response count noted, QR re-shared, CSV exported.
6. `/docs/store/critique-notes.md` committed with the votes, reasons and the two changes made.

## Pre-flight
- Pack 2 submitted on Moodle by Tue 17 Nov 2026, 10:00. If it was not, you critique today and post your own assets to the Moodle forum for asynchronous feedback.
- Lab A outputs in `/docs/store/`: icon, feature graphic, 4 to 6 screenshots, short A and short B, long description.
- A second version of your icon and of your short description (from Lab A or made in the first ten minutes today).
- Your phone with the Pack 3 survey QR code ready to show, and access to the form's responses.
- Laptop or phone that can show two images side by side at the same size.
- Your Unity project open, and your phone with a USB cable for one build and install (Part D).

## Critique rubric (read before Part A)
Score each item 1 to 5, then give one change. This is the lens the deck's Part 1 slide shows:

- **Icon**: readable at 48 px, one silhouette, no text, distinct from its neighbours. Test: shrink it and put it on a launcher between two real apps.
- **Screenshots**: first two show the core verb, consistent orientation, nothing misleading. Test: cover the title and ask what the game is.
- **Short description**: a promise in 80 characters, a verb and a feeling, no superlatives.
- **Long description**: first three lines carry it, feature list honest, data statement present.
- **Consistency**: icon, feature graphic and screenshots share palette and mood.

How to say it: **see** (what you notice first), **feel** (what it promises), **change** (one specific edit). "I like it" is not critique. The owner writes reasons down and does not defend.

## Recording template (`/docs/store/critique-notes.md`)
Create the file before Round 1 and fill it in live. One block per pair:

```markdown
# Critique notes, Wed 18 Nov 2026

## Round 1: icon
- Pair: icon-A.png vs icon-B.png (variable: background colour)
- Votes: A 1, B 2
- Reasons:
  - B: "silhouette pops on dark launcher"
  - B: "A looks like a weather app"
  - A: "B is too busy at 48 px"
- Wrong guesses of what the game is: 1 of 3 ("a farming game")
- Change intended: keep B's background, simplify B's shape

## Round 2: screenshots
...

## Changes made
| Asset | Reason from critique | New file |
|-------|----------------------|----------|

## Survey status, 18 Nov
- Responses: 4 of 10 minimum; QR re-shared to group 2; CSV exported
```

## Part A: Prepare your A/B pairs (~10 min)
1. **Icon A/B**: two versions that differ in one variable (colour, silhouette, background). Export both at 512x512 and make a 48 px version of each (scale down in the editor, or view at 10% zoom).
2. **Screenshot pair**: your two best screenshots, the candidates for positions 1 and 2. The vote is on which goes first.
3. **Short description A/B**: two 80-character versions, each with a different hook. Count characters on both.
4. Put the pairs in a single document or slide, A on the left, B on the right, same size, no labels beyond A and B.

*Expected result: three pairs ready to show in under five seconds each.*

## Part B: Run rounds 1 to 3 (~45 min)
Groups of four. One person shows, three vote. The timekeeper is the person to the owner's left: under four minutes per owner, so each round fits in 15 minutes.

1. **Round 1, icons (15 min)**: show A and B at 48 px for five seconds, hide them, ask "which would you tap?" Hands up, count, record. Each voter gives one reason in under ten words. Next owner.
2. **Rotate groups** so nobody critiques the same person three times.
3. **Round 2, screenshots (15 min)**: show screenshot 1 and 2 as a pair. Vote on which should go first, then ask each voter what the game is about from the images alone. Record any answer that is wrong: that is your clearest signal.
4. **Rotate groups**.
5. **Round 3, short description (15 min)**: read A and B aloud, vote, then check both character counts in front of the group. Over 80 is disqualified regardless of the vote.
6. Write every vote and reason into `/docs/store/critique-notes.md` as you go: round, asset, votes A/B, reasons, and the change you intend.

*Expected result: nine or more reasons recorded per owner, and a clear winner or a tie for each pair.*

## Part C: Iterate two assets (~25 min)
Reasons you heard map to specific fixes. Use this table to turn a reason into an edit rather than a redesign:

| Reason heard | Fix |
|--------------|-----|
| "Can't tell what it is at 48 px" | Remove secondary shapes; one subject, higher contrast against the background |
| "Looks like a different genre" | Change the subject to your core verb's object (the weapon, the runner, the grid) |
| "Too dark on my phone" | Lift the background two steps; test on both launcher themes |
| "Screenshot 1 is a menu" | Swap in the capture where the core verb pays off; menus never go first |
| "Which one is the player?" | Add motion cues or a contrasting outline to the player in the captured frame |
| "Short description is generic" | Replace the adjective with the verb and the hook; name the twist |
| "Over 80 characters" | Cut the second clause; keep verb, feeling, hook |

1. Pick the two changes with the clearest reasons behind them. A tie is a change too: neither version did the work, so the third version needs a stronger variable.
2. Apply the change, re-export at the Lab A spec (icon 512x512 PNG; feature graphic 1024x500 without alpha, focal point towards the centre; screenshots 9:16 or 16:9, each side 1080 to 3840 px).
3. Re-run the Lab A check: update `/docs/store/asset-checklist.md` rows for the revised files.
4. Add a "Changes made" section to `critique-notes.md`: for each change, the asset, the reason from the critique, and the file name of the new version.

*Expected result: two revised files in `/docs/store/` and a dated note of why they changed.*

## Part D: The two-layer launcher icon (~20 min)
The 512x512 icon from Lab A is the **store listing icon**: one image that Google Play shows on your store page. The icon on the phone's home screen is a different asset, the **adaptive launcher icon** inside your APK, and Android builds it from **two layers**: a foreground and a background. Each launcher can cut it to its own shape (circle, squircle, rounded square) and move the layers for effects, so the two layers must be separate files.

1. From your winning icon, make two PNGs at **432x432 px** (108 dp at the highest density):
   - `launcher-background.png`: the background colour or texture only, filling the whole square, no transparency.
   - `launcher-foreground.png`: the silhouette only, on a transparent background, kept inside the **central 264x264 px** (66 dp). Anything outside that may be cut off by the mask; the outer 72 px on each side is reserved for masking and effects.
   - Save both in `/docs/store/`, then copy them into `Assets/Art/Icons/` in your Unity project: Unity can only assign textures that are inside `Assets/`.
2. No rounded corners and no drop shadow around the outline: the launcher applies the shape and the shadow.
3. In Unity, open **Edit > Project Settings > Player > Android > Icon** and, under **Adaptive**, assign the background and foreground textures. Unity needs at least one adaptive icon with both layers; fill the largest size slot.
4. Optional: if your Unity version shows a **Monochrome** layer, give it a single-colour copy of the foreground so themed icons (Android 13 and later) use your silhouette. From Android 16 QPR 2, Android themes icons automatically when there is no monochrome layer.
5. Build, uninstall the old version, install, and look at the home screen. If you can, check it on a peer's phone from a different manufacturer: the mask shape changes, your silhouette must not be clipped.

*Expected result: `/docs/store/launcher-foreground.png` and `/docs/store/launcher-background.png`, and your own icon, unclipped, on the home screen.*

## Part E: Pack 3 survey check and re-share (~10 min)
The survey feeds CA3 section C, QA evidence pack (15 marks): at least 10 responses, distilled into 5 to 8 insights with the changes you made.

1. Open your form's responses and note the count in `critique-notes.md` under "Survey status, 18 Nov".
2. Under five responses? Show the QR code to your group now and ask them to install and play tonight. Family and course-mates count, but note the bias in the pack if they dominate.
3. Export the CSV now, even if it is small, into `/docs/CA3/survey/responses-2026-11-18.csv`. You will learn what the columns look like before the deadline.
4. Read the free-text answers you already have. Any question people clearly misread can still be reworded for the remaining respondents; note the change and the date.
5. Pack 3 closes **Sun 29 Nov 2026, 23:59**. Put the date in your calendar.

*Expected result: response count recorded, QR re-shared, first CSV export committed.*

## Troubleshooting
- **Nobody can tell what the game is from the screenshots** -> you are showing menus or quiet moments; go back to the Part C capture list from Lab A and shoot the core verb paying off.
- **Icon vote is a tie** -> both versions are too similar or both too busy; change a bigger variable (silhouette, not hue).
- **Short description winner is over 80 characters** -> cut adjectives first, then the second clause; the verb and the hook stay.
- **Critique turns into defence** -> owner writes, does not talk; the timekeeper moves on at four minutes.
- **Survey has under three responses** -> the QR code or APK link is broken; test it on a group member's phone now, then re-share.
- **Launcher icon is clipped on the phone** -> the silhouette is outside the central 264x264 px of the foreground layer; scale it down and re-export.
- **Home screen still shows the Unity logo** -> the adaptive layers are not assigned, or the old build is still installed; check Player > Android > Icon > Adaptive, then uninstall and reinstall.
- **CSV export missing free-text columns** -> check the form export settings; export "all responses" rather than the summary.

## Checkpoints to commit
1. `/docs/store/critique-notes.md`: votes, reasons, changes made, survey status.
2. The two revised assets in `/docs/store/` with updated rows in `asset-checklist.md`, plus `launcher-foreground.png` and `launcher-background.png`.
3. `/docs/CA3/survey/responses-2026-11-18.csv` (first export, raw, untouched).
4. Journal entry for the week: what the critique changed and why (this is CA3 section D evidence).

## Exit ticket
Commit your revised assets to /docs/store/ with a critique-notes.md listing the two changes you made and the reasons that drove them.

## Reference links
- Play Console help, Add preview assets to showcase your app: https://support.google.com/googleplay/android-developer/answer/9866151
- Google Play icon design specifications (the 512x512 store icon): https://developer.android.com/distribute/google-play/resources/icon-design-specifications
- Android adaptive icons (the two-layer launcher icon): https://developer.android.com/develop/ui/views/launch/icon_design_adaptive
- Unity 6.6 Manual, Android Player settings (Icon > Adaptive): https://docs.unity3d.com/6000.6/Documentation/Manual/class-PlayerSettingsAndroid.html
- Play Console help, Create and set up your app's store listing (short and long description limits): https://support.google.com/googleplay/android-developer/answer/9859152
- Play Console help, Data safety section (the concepts behind your data statement): https://support.google.com/googleplay/android-developer/answer/10787469
- Android core app quality guidelines (visual design and user interaction): https://developer.android.com/docs/quality-guidelines/core-app-quality
- Unity 6.6 Manual index: https://docs.unity3d.com/6000.6/Documentation/Manual/
