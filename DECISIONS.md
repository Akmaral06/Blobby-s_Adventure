# DECISIONS.md — AI Usage Log

##  (Assignment 10 — Three Enemy Types)

- Used Claude (AI agent) to write the initial C# scripts for all three enemy types: EnemyPatroller (Patrol→Chase→Attack→Cooldown), EnemyShooter (Idle→Aim→Fire→Cooldown), EnemyCharger (Idle→WindUp→Charge→Recover). I set up all the GameObjects, waypoints, layers, and sprites myself in the Unity Editor.
- Mistake found: the assignment requires enemies to check distance, angle AND line-of-sight, but the first version only checked distance + raycast, no field-of-view angle. Caught this by comparing the code against the assignment checklist and fixed it by adding a `visionAngle` field + `Vector2.Angle()` check to all three scripts.
- Mistake found: EnemyShooter and EnemyCharger had a facing-direction bug — the enemy could only "see" the player from one side because flipX was being set automatically only after the player was already detected (circular dependency). Fixed by setting Flip X manually in the Inspector for stationary enemies instead of computing it automatically.
- Mistake found: EnemyShooter was firing bullets in the opposite direction from where it was facing. Fixed the `dir` sign in FireState() to match the facing vector used in detection.
- Mistake found: accidentally staged the entire iOSBuild/ folder (4700+ generated Xcode files) into a git commit. Caught it before pushing, fixed by `git reset --soft`, adding `iOSBuild/` to `.gitignore`, and re-committing only the actual script/scene changes.
- I reviewed and understand every method in EnemyPatroller.cs, EnemyShooter.cs, EnemyCharger.cs, and EnemyBullet.cs — I can explain the FSM states, the raycast/angle vision check, and the wind-up/cooldown timing for each enemy at the defense.

## Playtesting

- Playtested with 2 outside testers on my iPhone (real device, not simulator).
- Tester 1: 4 tries to complete the level. Tester 2: 2 tries to complete the level.
- Tuning changes made after playtest (old → new):
    - visionAngle on EnemyShooter: 100 → 160 — reason: tester said the enemy didn't seem to react to the player at all; the detection cone was too narrow, so the enemy rarely noticed the player even when walking right past it.
    - windUpTime on EnemyCharger: 0.7 → 1.0 — reason: the charge attack's red warning flash went by too quickly for tester to react to, making the attack feel sudden/unfair. Lengthening the wind-up gives more visible warning time before the charge.
- Both testers found the Patroller and Shooter enemies fair after the visionAngle fix; the Charger needed the wind-up adjustment to feel readable.



17.11.2026 - Used Claude (chat) to help move balance values into ScriptableObjects (EnemyStats, PlayerStats), the JSON save system, Reset Progress, and level selection.

17.11.2026 -  With Claude's help, found and fixed bugs: the patrol enemy only walked in one direction (issue with Transform-based waypoints), the boss's HP bar wasn't updating (the UI reference couldn't be saved on the prefab), and the volume slider didn't respond to touch (it was overlapped by other UI elements).

18.11.2026 -  Pasted and tested all the code in Unity myself, through a regular chat, not through an autonomous AI agent working inside the project.


01.12.2026 
- Bug: Post-processing effects not showing
- Set up a Volume (Bloom, Color Adjustments, Vignette) with a profile, but nothing appeared in-game. Cause: the "Post Processing" checkbox was disabled in the Main Camera's Rendering settings. Enabling it fixed the issue immediately.
- Bug: Xcode build folder tracked by git again
- The buil/ folder (Xcode build output) showed up as untracked again and risked failing the push due to GitHub's 100MB file size limit. Re-added buil/ to .gitignore before committing.

# Decisions Log — Blobby's Adventure (Release Sprint)

Agent wrote AdManager.cs with Google's official test ad unit IDs. 

UI bug: duplicated a button to make "Watch Ad for Bonus" and the old OnClick listener (ResetProgress.ShowConfirm) stayed attached. Button triggered the wrong action. Fixed by removing the leftover OnClick entry in Inspector.

Rewarded ad failed to load on Android emulator with "Unable to obtain a JavascriptEngine" error. Diagnosed as a missing Google Play Services/WebView issue on "Google APIs"-only emulator images, not a code bug.

Tried creating a Google Play emulator image to fix the ad rendering issue. Found that Apple Silicon Macs only support ARM64 emulators, and Google does not provide Google Play images for ARM64 — only x86/x86_64. Had to find another testing method instead of fighting this.

Tried Appetize.io (cloud emulator) as a workaround. Failed with INSTALL_FAILED_NO_MATCHING_ABIS because my APK is ARM64-only and Appetize's servers are x86_64. Confirmed this path was a dead end and moved on.

Pivoted to Firebase Test Lab (real physical Android devices in Google's cloud) instead of emulators. Ran a Robo Test on a Pixel 5 — passed, and the banner ad screenshot confirmed real-device ad rendering works correctly.

Before building the signed .aab, checked that the keystore file was not tracked by git. It wasn't, but .gitignore didn't explicitly list *.keystore/*.jks yet — added those rules as a safety net.

Set Scripting Backend to IL2CPP and Target Architectures to ARM64-only in Player Settings, per the assignment's build requirements. Also set Bundle Version Code and connected the existing release keystore through Publishing Settings.

Needed a font that supports Kazakh letters (ә ғ қ ң ө ұ ү һ і). Agent suggested Noto Sans.

Built a simple LocalizationManager (dictionary of keys per language) + LocalizedText component pattern, instead of a more complex localization package, since the game only has a small, fixed set of UI strings across 3 languages.

Added store page draft (name, descriptions, icon, feature graphic) based on actual gameplay features, double-checked the text matched what the game actually does before finalizing.
