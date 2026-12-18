# UO Ultimate Dexxer Attack Script

By Mike|Walker

Razor Enhanced combat automation for melee, Sampire, Ninja, Archer, Thrower, pet and summon templates. [See the changelog](CHANGELOG.md).

## Choose one edition

**Run only one edition at a time.** Stop both Python scripts before starting C#, or stop C# before switching back. Both editions use the same character profiles.

| Edition | Files | How to start |
| --- | --- | --- |
| C# 1.47 | [AttackScript_MikeWalker.cs](AttackScript_MikeWalker.cs) | Add it to Razor Enhanced’s C# scripts and start it once with Loop off. |
| Python | [AttackScript_MikeWalker.py](AttackScript_MikeWalker.py) and [AttackScript_MikeWalker_GUMP.py](AttackScript_MikeWalker_GUMP.py) | Put both files in the same folder. Start the attack script first, then start the GUMP in Loop mode. |

### C# controls

- **Minimize** keeps combat running. The compact bar lets you toggle attacks or press **+** to restore the full GUMP.
- **Themes** offers Moonforge, Dragonfire, Verdant Oath and Astral Veil using standard UO artwork. The theme and compact state are saved per character.
- Toggles apply immediately. Use **Save** for text fields and the Special Overrides panel. The Fight tab shows which override modes are enabled.

The C# edition compiled against Razor Enhanced 1.0.0.14 using its bundled `Newtonsoft.Json.dll`. Offline simulations covered key controls and combat scenarios. Live shard timing and GUMP appearance remain unverified.

### Python controls

Use Razor Enhanced 0.8.2.215 or newer with corrected skill names. Configure options in the GUMP and press **SaveSettings**. The attack script can keep running after you stop the GUMP. **Attack Off** pauses automatic combat.

![Python GUMP showing the Main tab](attackscriptgump-1.42.png)

The Python edition was mainly tested on UOAlive. Spell names, item properties and context menus may vary by shard. Both editions require the skills, mana, items and expansions for your selected options.

## Character profiles

Settings are stored separately for each character, using the character serial in the file name:

- `AttackScript_settings_<serial>.json`
- `AttackScript_SlayerSets_<serial>.json`

This includes combat options, ranges, loot-bag serial, dress-list name, targeted ignores and slayer registrations. Old shared settings files are imported into the character profile when possible.

The GUMP hides options when the character does not meet their skill requirements. Changing characters therefore gives each character its own settings and its own available controls.

## Targeting and normal combat

- `AttackRange` controls how far away a mobile may be before the script considers it a target.
- C# checks line of sight every 200 ms, including for changelings and manual Attack List entries. Mobs behind walls are excluded from targeting, Honor, movement and the count used for Momentum Strike.
- `NearbyRange` controls the single-target and multi-target combat logic. It can be set wider than melee range; Momentum Strike can hit separated targets.
- `HonorRange` controls Honor attempts, up to 12 tiles (default 10). Honor runs before optional buffs and pet commands. A fresh ranged attack target gets priority and up to one second for the Honor cursor before its first attack; missing cursors do not stall combat indefinitely. Existing attacks and melee engagement continue immediately. While attacking a damaged target, the script can honor the closest full-health eligible mob. Honor is normally skipped while the Honored buff is active.
- The script can attack the nearest target, favor a low-health target in a melee group, prioritize changelings, or use the optional smart-target scoring.
- Blue mobiles and red humans are excluded by default. Both filters can be changed in the GUMP, but enabling them can attack players or other unintended targets.
- For melee builds, an adjacent enemy takes priority over a distant target. Otherwise, targets remain stable until invalid, outranked or stalled for eight seconds without progress.
- `Move Closer Msg` under `3: Attacks` warns melee characters after the nearest mob stays 2-3 tiles away for one second, repeating every three seconds. It defaults to on.
- `Auto Move Closer` under `3: Attacks` is off by default. With Attack on, it approaches a selected mob from 2-3 tiles away, stopping within one tile. It moves one pathfinding step at a time and pauses while hidden, paralyzed, casting or under Blood Oath. Both toggles save per character; ranged builds are excluded. Both features detect mobs at 2–3 tiles even with `AttackRange` set to 1 and Honor disabled. Attack range stays unchanged.
- Distance markers show whether the selected target is within the configured combat range.
- Pet Sync sends `all kill` when the selected target changes without repeating the command on every loop.

## Lighthouse attacks

Enable `Attack Lighthouses` under `3: Attacks` to attack Plunder Beacons and Blackthorn Dungeon lighthouses. It defaults to off and saves immediately per character. `Attack On` must also be enabled.

The script scans ground items within `AttackRange` for `0x4724` (intact), `0x9983` (damaged) and `0x9984` (heavily damaged), then attacks the nearest visible match by serial. Destroyed items are discarded. Hostile mobiles keep priority; Honor and pet commands are not used on lighthouse items. Server vulnerability and weapon-range requirements still apply.

## Weapon abilities

### Default rotation

**Fight → Special CD (ms)** sets the shared wait between automatic weapon specials for modes without overrides. Enter `0` for no extra wait or `1500` for 1.5 seconds. The timer starts when Razor reports a consumed special.

The script recognizes the equipped weapon and selects its configured single-target or multi-target ability. Weapon abilities are re-armed after they are consumed so fast weapons can use them on successive swings. The three-second repeated-special mana penalty is included when checking whether enough mana is available; it does not impose a three-second attack delay.

- Single target: uses the configured primary or secondary ability. Optional Smart Specials can favor Mortal Strike, Paralyzing Blow, Concussion Blow or Armor Ignore for selected targets.
- Multiple targets: uses the configured group ability, normally Whirlwind when the weapon supports it.
- When enabled, Lightning Strike (single) and Momentum Strike (multi) can fill cooldowns or low-mana gaps. Neither uses the weapon special cooldown.
- `Weapon Specials Off` (`Specials OFF` in C#) disables primary and secondary weapon abilities. Lightning Strike becomes the normal enabled single-target move, and Momentum Strike can be used against multiple targets; Focus Attack, Death Strike, Onslaught and other spell-based moves still work.
- A readied weapon ability is not overwritten by Lightning Strike, Momentum Strike or another combat move.

### Special Overrides

Open **Fight → Special Overrides**, enable Single Target, Multi Target or both, then choose the slots and click **Save**. Each enabled mode replaces the default rotation and shared cooldown. An unchecked mode keeps the default behavior.

- With both slots enabled, the script alternates when both are ready. If only one is ready, it can repeat.
- **Reset** clears that slot’s cooldown on each target change and gives it opening priority. If both resets are checked, Primary goes first.
- Cooldowns use whole milliseconds. Skill, mana and weapon requirements still apply.

**Example for Executioner’s Axe and Crescent Blade**

| Mode | Primary | Primary reset | Secondary | Secondary reset |
| --- | --- | --- | --- | --- |
| Single target | Enabled, 0 ms | Off | Enabled, 12000 ms | On |
| Multi target | Enabled, 0 ms | Off | Enabled, 12000 ms | On |

These settings open with Mortal Strike on each target switch. Between Mortal Strikes, the axe uses Bleed Attack and the blade uses Double Strike. Overrides apply across weapons. With overrides disabled, these two weapons have a built-in 12-second Mortal Strike timer per mob, including when you switch back to that mob.

## Masteries and combat spells

- **Magic → Mana Shield** requires 90 base Spellweaving. The script checks for the buff before recasting.
- **Magic → Summon Reaper** requires 90 base Spellweaving, four free follower slots and a target within 10 tiles.
- **Fight → Flaming Shot** requires 90 base Archery and a target within 10 tiles. Playing the Odds uses a 30-second retry interval.

Available combat options also include Honor, Enemy of One, Divine Fury, Consecrate Weapon, Holy Light, Counter Attack, Confidence, Evasion, Onslaught, Honorable Execution, Curse Weapon and Playing the Odds. Spellweaving support includes Arcane Focus, Summon Fey, Immolating Weapon, Attune Weapon and Thunderstorm.

### Enemy of One in C#

Enable **Fight → EnemyOfOne** to check the creature type shown in the buff against your target. The script leaves a fresh buff alone until the first hit binds it. If the types differ, it toggles the buff off and waits for the icon to disappear before recasting on an eligible target. It recognizes common plurals and both “Cora” and “Cora the Sorceress.” If Razor cannot identify the bound type, the script skips the mismatch check.

## Low-stamina Divine Fury

Under `3: Attacks`, enable `DF Low Stam` to cast Divine Fury when stamina falls below an absolute threshold. This option defaults to off and is independent of the existing `DivineFury` toggle.

Enter a positive whole number in `DF Stam <:` and click its `Save` button. The default is 180; stamina equal to the threshold does not trigger a cast. Both this threshold and the opt-in toggle save immediately to the character profile. Casting still requires sufficient mana, no Paralyze, a clear spell timer and no existing Divine Fury buff.

## Ninjitsu

- `Mirror Image` casts when an attackable mobile is within `AttackRange`, including adjacent enemies, the character is not mounted and fewer than three follower slots are occupied.
- `Release Mirror` releases one verified Mirror Image when exactly four follower slots are occupied. It only releases an image while an attackable mobile is nearby, because releasing one without a target can cause bleed damage on UOAlive.
- When Mirror Image is enabled, Holy Light waits until three follower slots are occupied. Holy Light also requires at least three enemies within three tiles.
- `White Tiger Form` maintains the Ninjitsu mastery form when the character has 120 Ninjitsu and 120 Stealth. Casting the form dismounts the character.
- `Death Strike` and `Focus Attack` replace the normal weapon-ability rotation. They are mutually exclusive with each other and with the Backstab loop.

### Shadow Strike and Backstab

The optional Backstab loop keeps one target locked and uses this sequence:

1. Arm and land Shadow Strike.
2. Take one Stealth step while remaining beside the target.
3. Arm and attempt Backstab.
4. Use normal combat and the weapon's other useful ability during the five-second Backstab lock.
5. Stop filler abilities for the final three seconds, then start the next cycle.

The loop reserves mana for the next hiding move and Backstab. Whirlwind is only used as filler when multiple enemies are nearby. Egg Bombs and Smoke Bombs can be enabled as a hiding fallback if Shadow Strike is unavailable or misses. The normal combat loop is used whenever Backstab mode is disabled.

## Blood Oath

Blood Oath handling takes priority over normal combat:

- The script warns the player and leaves War mode when combat is blocked. Permitted Whirlwind combat keeps War mode active.
- If Enchanted Apples are enabled and an apple is in the backpack, it attempts to use one. The 60-second cooldown starts only after consumption is confirmed. Rejected uses retry after three seconds without pausing combat.
- Apples are used only for Blood Oath, not for other curses.
- If the curse persists, Python attempts Remove Curse when enabled. C# waits until no detected enemy is within six tiles and no lighthouse is targeted.
- While Blood Oath remains active, the only permitted attack is Whirlwind with more than two attackable mobiles within `AttackRange`. Other weapon abilities and normal single-target attacks are cleared or blocked.

## Slayer sets

The `Slayer` tab manages per-character weapons and talismans for Undead, Repond, Arachnid, Reptile, Demon, Elemental, Fey and Eodon targets.

- Target an item to register it as a weapon or talisman.
- Enable automatic weapon swapping, talisman swapping or both.
- Select a registered item manually to equip it and place the current target group on hold.
- Hold mode ends when the target group changes, returning control to automatic swapping. Automatic swaps also work with adjacent enemies.
- A neutral `none` entry can restore a default weapon or talisman when no slayer group matches.

## Healing, defense and supplies

- Automatic Greater Refresh, Greater Cure and optional emergency Greater Heal potions use their own cooldowns and configurable thresholds. Cooldowns begin after confirmed consumption; rejected uses can retry after three seconds.
- Remove Poison, Remove Curse and Close Wounds are normally used when no enemy is within six tiles. Blood Oath has its own Remove Curse handling.
- Confidence, Evasion, Counter Attack, Curse Weapon and other defensive actions can be enabled separately.
- A trapped crate can break Paralyze. The script also handles the Binding Bracelet. While Attack is on, a three-second watchdog clears lingering cursors, including bandage cursors; manual GUMP prompts and active external target reservations are protected.
- Bandage, arrow, quiver, Vampiric Embrace and town-buff checks warn when attention is needed.
- An optional Razor Enhanced dress list can be maintained. Save the exact Dress/Arm list name in the character profile.

## Loot and backpack handling

- `MoveArtisToLootBag` (`Artifacts to bag` in C#) scans for the artifacts listed in the script every ten seconds once previous work has finished, then moves them into a selected bag across ticks with 600 ms between moves. Use the GUMP to select a bag inside the backpack. If the saved bag cannot be found, automatic movement pauses and warns you to select a new bag through the GUMP.
- Chest of Heirlooms items are discovered every ten seconds and dropped onto nearby ground tiles across ticks. Ground-drop attempts are paced 600 ms apart and checked for success; same-graphic decoy items are skipped.
- Bag of Sending banks **gold only**. Equipment and other loot stay in your backpack.

### Bag of Sending in C#

Enable **Main → BagOfSending**. At 95% of maximum carry weight or above, the script sends the largest gold stack it can find, even during combat. It waits for casts, targeting and equipment changes to finish. If you remain over the threshold, it checks again after three seconds.

If gold stays in your backpack, open any nested bags containing gold or a Bag of Sending so Razor can see their contents. Check the bag’s charges and available bank space. The script skips bags reported as empty and warns when charges run low.

## Safety and ignored targets

- Common animals and summons are ignored by default. Character-specific mobile names, summon names and serials can also be stored in the settings file.
- `Ignore Target` permanently ignores one targeted mobile for the current character. `Unignore Target` removes it from the saved ignore list.
- Rare-mob detection can mark a rare and optionally stop combat.
- Legendary and astral pet alerts pause the Python script during the alarm. C# displays a warning and plays a sound while combat continues.
- Both editions retry transient errors. The C# script stops after ten consecutive tick errors.

## Optional companion coordination

Each edition works without companion scripts. Optional external scripts can read `attack_combat_busy` and `attack_inventory_busy` to defer background work, reserve targeting with `attack_external_target_busy`, and read the selected target through `attack_selected_target`. Missing timers do not block standalone operation.

Lootmaster pauses during combat only if its own version implements these checks. The original Lootmaster does not automatically pause because the attack script is running.

## Offline regression tests

Run `python3 -m unittest discover -s UltimateDexxerAttackScript/tests -p 'test_*.py'` from the repository root. Tests use mocks and do not require a game client. Optional companion integration tests skip when their scripts are absent. Live shard behavior still requires in-game verification.
