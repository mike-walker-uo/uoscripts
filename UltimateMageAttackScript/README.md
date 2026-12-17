# UO Ultimate Mage Attack Script

By Mike|Walker

Razor Enhanced combat automation for Mage, Mystic, Necromancer, Spellweaver, Bard, Tamer and summoner builds. Developed primarily for UOAlive. [See the changelog](CHANGELOG.md).

## Choose one edition

**Run only one edition at a time.** Stop both Python scripts before starting C#, or stop C# before switching back. Keep the scripts in the same folder to reuse your character profile.

| Edition | Files | How to start |
| --- | --- | --- |
| C# 0.56 | [MageAttackScript_MikeWalker.cs](MageAttackScript_MikeWalker.cs) | Add this file to Razor Enhanced’s C# scripts. Start it once with **Loop off**. The GUMP opens automatically. |
| Python 0.55 | [MageAttackScript_MikeWalker.py](MageAttackScript_MikeWalker.py) and [MageAttackScript_MikeWalker_GUMP.py](MageAttackScript_MikeWalker_GUMP.py) | Start the attack script first, then run the GUMP with **Loop on**. Press **SaveSettings** after configuring it. |

Both editions require ClassicUO with Razor Enhanced and the skills, spellbooks, masteries, mana and items for your enabled options. The Python edition requires Razor Enhanced 0.8.2.215 or newer and uses Windows `winsound` for spawn alerts.

### C# controls

- **Minimize** keeps combat running. Toggle **Attack** on the compact bar or press **+** to restore the full GUMP.
- **Themes** offers Moonforge, Dragonfire, Verdant Oath and Astral Veil. The script saves your theme and compact view per character.
- Use **Next** and **Prev** to page through longer tabs. Click a section heading to collapse or expand it. Changes save automatically.

The C# edition compiled against Razor Enhanced 1.0.0.14 using its bundled `Newtonsoft.Json.dll` and `IronPython.dll`. It passed 46 offline simulation checks. In-game timing and GUMP appearance still need live testing.

### Python GUMP

![Python 0.55 GUMP](magescriptgump-0.55.png)

## Presets and settings

The attack script loads the current character's saved settings when it starts. GUMP changes reach the running attack script immediately. `Attack Off` pauses offensive targeting while healing and safety handling remain available.

Choose a starting preset in the GUMP.

- `Trash`: fast and mana-efficient attacks with expensive debuffs reduced.
- `Boss`: stronger nukes, debuffs and defensive buffs.
- `Solo`: summons and defensive options for unsupported play.

Presets are starting points. Review enabled spells before entering combat.

## Character profiles

Each character has a settings file beside the scripts.

```text
mage_settings_<character>_<serial>.json
```

The character serial prevents characters with the same name from sharing settings. An old `mage_settings.json` file is imported and migrated automatically when no character profile exists.

These local files contain the character name, serial and personal preferences. Keep `mage_settings.json` and `mage_settings_*.json` out of Git.

## Combat priority and recovery

In C#, a ready Nether Blast takes priority over pet care, optional buffs, summons and debuffs after player self-care. This keeps life leech available during combat. Pausing attacks cancels pending hostile targeting, including a spell cursor that arrives after pausing.

The Python edition follows this order.

1. Detect server cast failures, fizzles and interruptions.
2. Resolve an existing target cursor before starting another spell.
3. Handle Paralyze and Blood Oath safety.
4. Heal or cure the player, then care for pets.
5. Run maintenance and legendary/astral checks.
6. Manage required summons.
7. Select a fresh visible hostile and cast buffs, debuffs or attacks.

Damage and the journal's disturbed-cast message release healing quickly after an interrupted spell. Busy messages such as `You are already casting a spell` and `You must wait to perform another action` are tracked so the script can recover without repeatedly stacking casts. Target waits account for cast speed and can tolerate temporary lag.

Only the newest running attack-script instance owns combat. Starting a new copy makes an older copy stop instead of letting both copies compete for target cursors.

## Targeting and line of sight

- `AttackRange` controls the maximum target distance.
- `MultiThreshold` and `MassThreshold` control when the script switches to multi-target or mass-area spells.
- `HonorRange` controls the maximum Honor distance.
- The nearest current visible hostile is selected; a previously selected or low-health distant target is not retained when a nearer mob appears.
- Mobile target lists are refreshed while the script is ready to act and revalidated when a spell cursor arrives. Cast recovery does not repeatedly rebuild unusable target lists.
- Harmful targeted spells use a line-of-sight check. A mobile rejected for line of sight is reconsidered after it moves.
- Blue mobiles, red humans and blue changelings are excluded by default unless their options are enabled.
- Distance markers and the optional status overlay show current combat state without changing target selection.

Enabling blue or red-human attacks can target players or unintended mobiles. Use those options carefully.

## Spell selection

The GUMP separates spells into single-target, multi-target, mass-target, debuff, buff, summon and mastery groups. Options are available for Magery, Mysticism, Necromancy and Spellweaving.

Single-target selection can use MOBSLIST resistance data, prioritize enabled spells matching the target's weakest resistance and avoid expensive nukes on low-HP trash. Low-mana mode reserves resources, while the optional nuke cascade favors a strong follow-up after Evil Omen or Corpse Skin.

Available attacks include Magery circles, Word of Death, Eagle Strike, Bombard, Nether Cyclone, Hail Storm, Spell Plague, Wither, Poison Strike, Thunderstorm, Wildfire, Earthquake and an Explosion follow-up combo. The script falls back to another enabled spell when the preferred category is unavailable.

Debuff options include Evil Omen, Curse, Corpse Skin, Strangle, Mind Rot, Poison, Sleep, Mass Sleep, Paralyze and Mana Vampire. Expensive debuffs can be skipped on trash targets.

## Lighthouse and beacon attacks

Enable `Attack Lighthouses` under `5: Single Target`. It defaults to off and saves immediately in the current character's profile. `Attack On` must also be enabled.

When no hostile mobiles are in `AttackRange`, the script selects the nearest visible ground item matching `0x4724`, `0x9983` or `0x9984`. These cover intact and damaged Plunder Beacons and Blackthorn Dungeon lighthouses. Items are rescanned every 200 ms when the combat loop is ready; cached items are revalidated before targeting.

The mage uses whichever supported direct-damage spells you enabled: Flame Strike, Energy Bolt, Eagle Strike, Bombard, Lightning, Fireball, Harm, Nether Bolt or Magic Arrow. Normal skill, mana, low-mana and recovery rules apply; Harm requires a target within two tiles. Mind Blast, finishers, AoE rotations, Honor, debuffs and pet commands are not used on item targets. Server vulnerability, range and line-of-sight rules still apply.

An item that vanishes, changes to a destroyed graphic, leaves range or becomes disabled while casting causes the pending cursor to be cancelled safely. Late cursors use the existing cast-recovery logic.

## Nether Blast

Nether Blast has dedicated placement and recovery logic:

- Cooldown is 5100 ms from cast start to cast start.
- Directional alignment is checked before casting against a single target.
- Optional green client-side markers show valid casting tiles.
- Optional auto-move selects a valid tile only when HP and safety checks allow movement.
- The target's coordinates are saved before casting. If the mobile dies while the cursor is opening, the field is placed at its last known `(x, y, z)` position instead of being cancelled.
- Failed, interrupted or delayed casts release their synthetic state and retry without requiring a script restart.

Ground markers use client-only packets through Razor Enhanced's `PacketLogger`; disable `NBShowTiles` if a different client/plugin build does not support them.

## Summons

Supported summons include Animated Weapon, Rising Colossus, Animate Dead, Mirror Image, Nature's Fury, Summon Creature, elemental summons, Summon Daemon, Blade Spirits, Energy Vortex, Summon Fey, Summon Fiend and Summon Reaper.

- While safe, regular summons wait for Arcane Empowerment when `RequireArcaneEmpowerment` is enabled; this requirement can be disabled.
- When hostile mobiles are nearby, summons bypass that wait so defense is not delayed.
- Animated Weapon requires 33 Mysticism and four free follower slots, or two on UOAlive with at least 100 Magery, Mysticism and Spellweaving.
- Rising Colossus requires three free follower slots on UOAlive.
- Colossus placement cycles through nearby tiles when a location is blocked.
- A failed required summon blocks offense for that cycle instead of attacking without the requested summon.
- Follower updates receive confirmation time before another summon is attempted.
- `all guard me` is delayed until a successful summon has had time to appear.

Follower thresholds are configurable per summon type.

## Slayer spellbooks

The Slayer Books section scans equipped items and the backpack for Magery, Necromancy, Spellweaving and Mysticism books. No personal item serials are stored in the script.

- Manual buttons request a safe book swap between casts.
- Auto-Swap equips a matching book for Reptile, Dragon, Repond, Fey, Undead, Elemental, Demon or Arachnid targets.
- A non-slayer Magery book can be restored when no slayer group matches.
- The target list is rebuilt after a swap before an offensive spell is chosen.

## Healing, curing and buffs

- Optional Spirit Speak healing is attempted first when ready; Cleansing Winds can follow when enabled.
- Optional emergency heal and cure potions, enchanted apples for Blood Oath, and orange petals are available.
- Magery healing and curing require Magery. Cleansing Winds can heal, cure and remove debuffs, but is suppressed while a hostile is within two tiles, including for pet care.
- Healing and curing take priority over routine buffs and summons; actual healing still depends on server responses and available options.
- Optional defensive maintenance includes Magic Reflect, Reactive Armor, Protection, Bless, Attune Weapon, Gift of Life, Gift of Renewal, Arcane Empowerment and mastery buffs.
- Supported forms include Reaper Form, Wraith Form, Lich Form, Vampiric Embrace and Stone Form.
- Gift of Renewal uses a 180-second retry interval for both player and pet handling.
- In **C#**, Magery heals and cures for players and pets wait until enemies are clear. Manage bandaging separately in Razor Enhanced. In the pet settings, `Ext` means external bandaging and `Ext+M` adds Magery when clear.
- In **Python**, the GUMP can control the Bandage Agent. Both editions can run the selected Dress list.

## Inventory and targeting options

Optional artifact sorting moves named items into a selected backpack bag outside combat. Optional heirloom drops also run outside combat. The GUMP can ignore or unignore a specific mobile per character. Honor selects the nearest eligible full-health mobile within range, and optional Pet Sync sends followers to the current target.

## Bard and Tamer support

Bard options include Discordance, Peacemaking, Area Peacemaking, Provocation and the Resilience, Perseverance, Inspire, Invigorate, Tribulation and Despair masteries. Instrument checks warn when no usable instrument is found.

Tamer options support configurable pet-heal thresholds, pet cure, Bless and Spellweaving gifts. Pet target cursors are owned and resolved before another spell can begin.

## Safety and supplies

- Legendary and astral spawn journal alerts show repeated warnings and run a blocking alarm. Combat remains blocked during the alert to reduce the risk of killing a spawned pet.
- Rare mobiles can be marked, and an optional setting stops combat when one appears.
- Blood Oath handling warns the player and leaves War mode.
- A trapped crate can break Paralyze.
- Bag of Sending support sends gold when the character approaches the weight limit.
- Bandage, instrument, town-buff and Arcane Focus checks run on throttled maintenance timers.
- Player, pet, summon and common harmless-mobile filters reduce accidental targeting.

## UOAlive and client-specific behavior

This release is designed for UOAlive and English spell, buff, item and journal names. Important shard/client assumptions include:

- Rising Colossus consumes three follower slots.
- Razor Enhanced exposes some buff names with its own spelling, which the script handles internally.
- MOBSLIST health, resistance and slayer data may differ on another shard.
- Journal-based recovery and alerts require matching English server messages.
- Sound alarms require Windows `winsound`.

If using another shard, begin with offensive options disabled and verify spell names, follower costs, journal text and target rules before enabling automatic combat.

## Optional companion coordination

The mage attack script and GUMP work standalone. Shared inventory/combat timers coordinate only with external scripts that implement them; running the mage script does not automatically pause an unmodified Lootmaster.

## Python regression tests

From the repository root, run `python3 -m unittest discover -s UltimateMageAttackScript/tests -p 'test_*.py'`. Tests use mocks; optional helper integration checks skip when their scripts are absent. Live shard behavior still requires in-game verification.
