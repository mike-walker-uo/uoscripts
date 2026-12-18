# Changelog

## 1.47 — C# — 2026-12-18

- Bag of Sending now banks the largest gold stack at 95% carry weight, including during combat. It searches nested bags, skips depleted bags and retries when gold remains.
- Enemy of One now checks the bound creature type, resets mismatches and recognizes Cora’s full title.
- Line-of-sight checks exclude mobs behind walls from targeting, Honor, movement and Momentum Strike counts.

## 2026-12-17 — Standalone C# edition and Python updates

### C# edition

- Combined the attack engine and GUMP in one file. Existing character settings and slayer sets carry over.
- Added a compact attack bar, a visible override status and four per-character themes.
- Replaced generic queues with lists to avoid Razor Enhanced compiler error CS1069.

### Both editions

- Added a shared weapon special cooldown in milliseconds and separate Primary and Secondary overrides for single and multiple targets.
- Added independent reset-on-target-change checkboxes. Lightning Strike and Momentum Strike remain available during weapon cooldowns.
- Added Executioner's Axe and Crescent Blade rotations. Open with Mortal Strike, then use Bleed Attack or Double Strike between 12-second repeats.
- Added Mana Shield, Summon Reaper and Flaming Shot. Reduced the Playing the Odds retry interval from 95 to 30 seconds.
- Fixed melee movement and warnings at 2–3 tiles with AttackRange set to 1, including when Honor is off.

## 1.45 - 2026-11-30

### Fixed

- Continue attacking living mobs and bosses when the client reports 0 HP.
- Honor detects mobs beyond AttackRange up to HonorRange and caps the first-shot wait at one second.
- Dress List names save correctly from the GUMP.

### Changed

- Archers switch to closer mobs of the same priority.
- Confidence triggers at 90% HP or lower and retries after a failed cast.
- Lesser Hiryus are eligible targets and Gamans are ignored by default.

### Added

- Per-character Attack List overrides for individual mobs.
- Opt-in self-cast Gift of Life and Gift of Renewal outside combat.

## 1.42 - 2026-11-01

### Changed

- Split the GUMP into Main, Fight, Magic, Pots and Slayer tabs; highlighted SaveSettings.
- Updated the GUMP screenshot.

## 1.41 - 2026-10-27

### Changed

- Mirror Image, White Tiger Form and combat buffs can cast with adjacent enemies; their existing requirements still apply.
- Automatic slayer weapon and talisman swaps can run with adjacent enemies.
- Added regression tests for melee casting and slayer swaps.

## 1.40 - 2026-10-27

### Added

- Saved `Move Closer Msg` toggle under `3: Attacks`, on by default. Melee characters see `move closer` after the nearest mob stays 2-3 tiles away for one second; reminders repeat every three seconds.
- Saved, opt-in `Auto Move Closer` toggle under `3: Attacks`. Melee characters approach selected mobs from 2-3 tiles away, one pathfinding step at a time, stopping within one tile.

### Changed

- Target selection and automatic approach use the attack script's own combat state. Automatic approach pauses while hidden, paralyzed, casting or under Blood Oath.

### Fixed

- Lighthouse graphics filters use the explicit .NET `List[Int32]` type, fixing the Razor Enhanced collection type error.
- Added coverage for movement timing, range limits, combat priority and per-character GUMP persistence.

## 1.39 - 2026-10-23

### Fixed

- Honor gets priority over attacks, optional buffs and pet commands. Fresh ranged targets get up to one second for Honor targeting before the first attack; existing attacks and melee engagement continue immediately.
- Fresh ranged attack targets take Honor priority over other full-health mobs. Damaged current targets still allow honoring the next eligible mob.
- Honor attempts and pending cursors respect the 12-tile server range, including profiles saved with larger ranges. GUMP maximum and tooltip now match.
- Added regression tests for ranged Honor timing, missing/late cursors, damaged targets, uninterrupted combat and range checks.

## 1.38 - 2026-10-22

### Added

- Saved, opt-in `Attack Lighthouses` button under `3: Attacks`. Attacks Plunder Beacons and Blackthorn lighthouses within `AttackRange`, including all three damage graphics (`0x4724`, `0x9983`, `0x9984`). Hostile mobs keep priority.
- Optional shared timers and target signals let compatible controllers, trackers and loot scripts coordinate with combat. Attack script and GUMP still work standalone.

### Changed

- Adjacent mobs take priority over distant targets for melee builds. Current targets remain stable within the same priority; stalled targets can be replaced after eight seconds without progress. Ranged targeting is preserved.
- Spell and weapon-ability actions share guards against competing casts and repeated arming. Ordinary attack requests refresh once per second, with immediate requests on target changes or after ability setup.
- Optional buffs and automatic slayer swaps defer during melee. Dress upkeep and background inventory work defer during combat.
- Equipment swaps run across ticks with equip confirmation. GUMP manual equips queue requests; disarm recovery allows a 1.2-second swap grace period.
- Honor, pet commands and Bag of Sending targeting run across ticks. Property/context requests avoid blocking waits; missing artifact loot bags now require selection through the GUMP.

### Fixed

- Readied Whirlwind survives subsequent combat ticks. Permitted Blood Oath Whirlwind keeps War mode active; other Blood Oath attacks remain blocked.
- Pending cursor requests survive invalid targets and late responses. Rejected target execution no longer reports a command as completed.
- A three-second watchdog clears lingering cursors, including bandage cursors, while Attack is on. Manual GUMP prompts and active external target reservations are protected.
- Timer resets use positive intervals, avoiding Razor's zero-interval exception.
- Added regression coverage for combat flow, target priority, cursor recovery, equipment queues, saved lighthouse settings and item attacks.

## 1.37 - 2026-10-12

### Fixed

- Weapon swaps no longer select unarmed defaults or spam `No weapon!` during empty-hand gaps.
- Weapon abilities pause while hands are empty; pending specials clear. New weapons select the correct ability slot immediately.
- Added regression tests for swap gaps, pending specials, weapon detection and unknown-weapon fallback.

## 1.36 - 2026-10-10

### Fixed

- Removed the eagle body ignore `0x0005`, which Pyre also uses on this shard. Pyre and other mobiles sharing this body are now eligible under the existing targeting rules.

## 1.35 - 2026-10-10

### Fixed

- Corrected the squirrel body ignore from `0x0114` to `0x0116`, allowing Rend and other reptalons to be targeted.
- Removed the incorrectly labeled crane body ignore `0x0119`, allowing minotaur scouts to be targeted.

## 1.34 - 2026-10-08

### Fixed

- Disabled the default mobile-body ignore for `0x02D0` (highland boura), which is also used by lava elementals. Hostile lava elementals are now eligible targets; highland boura sharing this body are also eligible under the existing targeting rules.

## 1.33 - 2026-10-05

### Added

- Opt-in `DF Low Stam` button under `3: Attacks`, disabled by default. Low-stamina Divine Fury no longer runs unconditionally.
- `DF Stam <:` text field and Save button for an absolute stamina threshold, defaulting to 180. Only positive whole numbers are accepted; casting occurs strictly below the saved value. Toggle and threshold are saved per character, independently of the existing pre-attack `DivineFury` option.
- Automatic recovery of the last equipped weapon after disarm, with one-second retries and tracking of the weapon hand and other equipped hand item.
- Regression tests for Blood Oath, disarm recovery, Honor targeting, pet commands, potion consumption, loot handling, Mirror Image release, Momentum Strike, and stamina settings/GUMP persistence.

### Changed

- Honor now selects the closest full-health eligible mobile within `HonorRange`, even when the current attack target is damaged. Combat runs before the Honor attempt; the target cursor is completed on later ticks without blocking for it. Existing Honored-buff gating remains in place.
- Refresh, Cure and emergency Heal potion cooldowns now start after consumption is confirmed. Rejected uses can retry after three seconds; missing-potion backpack lookups are throttled to once per second.
- Artifact discovery and moves are queued across ticks, with at most one property lookup per tick and moves paced 600 ms apart. Ten-second scans wait for pending queues to drain so large backpacks do not repeatedly restart unfinished scans.
- Chest of Heirlooms discovery and ground-drop attempts are queued across ticks, with 600 ms between actions and confirmation of the drop before advancing.
- Mirror Image release candidates are checked one per tick. Follower count is rechecked after the context-menu wait; the release cooldown starts only when a release is issued.
- Shared settings refresh runs before hidden Backstab continuation. Dress-list upkeep uses its own timer.
- Pet Sync avoids an existing target cursor, waits at most 300 ms for its command cursor, and retries the same target if no cursor arrives.

### Fixed

- Blood Oath prevents weapon-special pre-arming and clears readied abilities when combat is blocked.
- Enchanted Apple cooldown starts only after confirmed consumption. Rejected apple uses retry after three seconds and show a warning, without the previous one-second pause.
- Momentum Strike can be used against multiple targets when `Weapon Specials Off` is enabled. With weapon specials enabled, it remains a low-mana fallback; the GUMP tooltip now explains both modes.
- Same-graphic decoy items no longer prevent real Chests of Heirlooms from being found and dropped.
- Removed a duplicate Cutlass registration that overwrote the existing weapon configuration.

## 1.32 - 2026-08-28

### Added

- Per-character settings and slayer profiles.
- Slayer weapon and talisman management in the main GUMP.
- Mirror Image, White Tiger Form, Death Strike, Focus Attack and Backstab options.
- Smoke and Egg Bomb support for the Backstab cycle.
- Artifact loot-bag handling and Chest of Heirlooms dropping.
- Permanent per-character target ignores.
- Pet target synchronization and automatic potion handling.

### Changed

- Weapon abilities can be chained on successive swings.
- Lightning Strike and Momentum Strike are now mana-aware fallbacks.
- Blood Oath combat is restricted to Whirlwind against more than two enemies.
- Artifact and heirloom scans now run every ten seconds.
- Settings, targeting and backpack scans were optimized.

### Fixed

- Enchanted Apples are detected by item ID and used only for Blood Oath.
- Weapon abilities are no longer overwritten by Bushido or Ninjitsu moves.
- Attack filters include previously missed hostile mobile bodies.
- Transient targeting and deleted-mobile errors no longer stop the script.
