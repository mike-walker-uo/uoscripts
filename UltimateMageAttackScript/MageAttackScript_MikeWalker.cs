//#assembly <Newtonsoft.Json.dll>
//#assembly <IronPython.dll>
// Ultimate Mage by Mike|Walker | standalone C# edition
// Add this one file to Razor Enhanced's C# scripts. Stop the Python pair first.
// Settings use the same per-character JSON files as the Python edition.
// Run once, without Loop. Minimize keeps the engine running. Attack toggles targeting.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RazorEnhanced;
using Timer = RazorEnhanced.Timer;
using GD = RazorEnhanced.Gumps.GumpData;

namespace Razorscripts
{
    public sealed class Mage
    {
        const string Version = "0.56 C#";
        sealed class Option
        {
            public readonly string Group, Label, Key, Tip, SkillName;
            public readonly int Min, Max, Step;
            public readonly double Level;
            public readonly bool Real;
            public Option(string group,string label,string key,string tip,string skill,double level,bool real,int min,int max,int step)
            {
                Group=group; Label=label; Key=key; Tip=tip; SkillName=skill; Level=level; Real=real; Min=min; Max=max; Step=step;
            }
            public bool Available() => SkillName=="" || (Real ? Player.GetRealSkillValue(SkillName) : Skill(SkillName)) >= Level;
        }
        static readonly Option[] Options = {
            new("0: Presets","Trash","","Apply Trash preset — cheap fast spells, debuffs off, mana-aware.","",0.1,false,0,5,0),
            new("0: Presets","Boss","","Apply Boss preset — full debuff stack, top-tier nukes, defensive shields.","",0.1,false,0,5,0),
            new("0: Presets","Solo","","Apply Solo preset — summons + defensives + Vampiric Embrace.","",0.1,false,0,5,0),
            new("1: Status & Ranges","AttackRange","attackrange","Range at which mobs are targeted. Mage default is 12. (Max useful: 14)","",0.1,false,1,14,1),
            new("1: Status & Ranges","MultiThreshold","multi_threshold","Minimum nearby mobs to switch from single-target to multi-target spells. (Default: 2)","",0.1,false,1,30,1),
            new("1: Status & Ranges","MassThreshold","mass_threshold","Minimum nearby mobs to switch to mass AoE spells like Earthquake/Wildfire. (Default: 4)","",0.1,false,1,30,1),
            new("1: Status & Ranges","HonorRange","honordistance","Range to honor mobs. (Default == Max: 10 tiles)","",0.1,false,1,10,1),
            new("2: Global","Messages","use_messages","Show overhead messages for most script actions.","",0.1,false,0,5,0),
            new("2: Global","AttackBlue","attack_blues","Attack blue (innocent) mobs. Use with care to avoid criminal flags.","",0.1,false,0,5,0),
            new("2: Global","AttackRedHumans","attack_red_humans","Attack red human mobiles. Disable if red players are nearby.","",0.1,false,0,5,0),
            new("2: Global","AttackBlueChangeling","attack_blue_changelings","Attack blue changelings that have mimicked you. Useful in Twisted Weald.","",0.1,false,0,5,0),
            new("2: Global","BagOfSending","use_bagofsending","Automatically send gold to bank with Bag of Sending when almost overweight.","",0.1,false,0,5,0),
            new("2: Global","MoveArtifacts","use_move_artis","Move named artifacts from your backpack to a selected bag while outside combat. Enabling asks you to select the bag.","",0.1,false,0,5,0),
            new("2: Global","DropHeirlooms","use_drop_heirlooms","Drop Chests of Heirlooms outside combat.","",0.1,false,0,5,0),
            new("2: Global","IgnoreTarget","","Select a specific mobile to ignore, saved per character.","",0.1,false,0,5,0),
            new("2: Global","UnignoreTarget","","Select a previously ignored mobile to remove it from the list.","",0.1,false,0,5,0),
            new("2: Global","TrappedCrate","use_trappedcrate","Use a Trapped Crate to escape paralysis.","",0.1,false,0,5,0),
            new("2: Global","TownBuff","use_townbuff","Check if the City Trade Deal town buff is active.","",0.1,false,0,5,0),
            new("2: Global","CheckforLegendaries","use_checkforlegendaries","Play a sound and show overhead text when a legendary spawn appears nearby.","",0.1,false,0,5,0),
            new("2: Global","CheckforRare","use_checkforraremobs","Show overhead message when a rare mob (purple Rare tag) is nearby.","",0.1,false,0,5,0),
            new("2: Global","StopWhenRare","use_stopwarwhenrare","Stop the attack script and leave war mode when a rare mob is nearby.","",0.1,false,0,5,0),
            new("2: Global","DistanceMarker","use_distancemarker","Show colored triangles over mobs indicating whether they are in attack range.","",0.1,false,0,5,0),
            new("2: Global","Honor","use_honor","Invoke Honor virtue on each new target for bonus damage.","",0.1,false,0,5,0),
            new("2: Global","LoadSettings","","Load settings from current character","",0.1,false,0,5,0),
            new("2: Global","SaveSettings","","Save current settings to current character","",0.1,false,0,5,0),
            new("2: Global","BlueDistanceMarker","use_bluemarkermode","Use blue triangles (1-3) instead of colored ones for the distance markers.","",0.1,false,0,5,0),
            new("2: Global","ShowMobInfo","use_mobinfo","Show mob info overhead (HP, weakest resist, karma).","",0.1,false,0,5,0),
            new("2: Global","Dresslist","use_dresslist","Periodically check and restore your equipped gear using a Razor Enhanced Dresslist.","",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","AutoHeal","use_heal","Heal at HealThreshold. With no Magery, uses Cleansing Winds if enabled and available.","",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","SpiritSpeakHeal","use_spirit_speak_heal","Use Spirit Speak first at HealThreshold. If still injured, use Cleansing Winds when enabled, even with AutoHeal off. Retries every 5 seconds.","Spirit Speak",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","HealThreshold","heal_threshold","HP percentage at or below which AutoHeal and SpiritSpeakHeal activate. (Default: 90)","",0.1,false,1,100,1),
            new("3: Heal Cure & Buff","EnchantedApple","use_enchanted_apple","Use an Enchanted Apple for Blood Oath. Cooldown starts after consumption is confirmed.","",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","EmergencyHealPotion","use_mage_heal_potion","Use a greater heal potion below the potion HP threshold.","",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","HealPotionHP","mage_heal_potion_pct","Emergency heal potion HP percentage (default 20).","",0.1,false,1,100,1),
            new("3: Heal Cure & Buff","CurePotion","use_mage_cure_potion","Use a greater cure potion while poisoned.","",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","OrangePetals","use_orange_petals","Maintain Orange Petals poison protection while enabled, including outside combat.","",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","AutoCure","use_cure","Auto-cast Cure (or Arch Cure) when poisoned.","Magery",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","MagicReflect","use_magicreflect","Keep Magic Reflect active — reflects the next harmful spell back at the attacker.","Magery",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","ReactiveArmor","use_reactivearmor","Keep Reactive Armor active — increases physical resistance.","Magery",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","Protection","use_protection","Keep Protection active — prevents spell interruption. WARNING: -2 FC penalty while active.","Magery",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","Bless","use_bless","Magery C3: Bless self — +10 to all stats. 5 mana. Refreshed on expiry.","Magery",22,false,0,5,0),
            new("3: Heal Cure & Buff","AttuneWeapon","use_attuneweapon","Keep SW Attune Weapon active — absorbs physical damage like a mana shield.","Spellweaving",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","GiftOfLife","use_giftoflife","Keep Gift of Life active on yourself outside combat. Requires 38 Spellweaving.","Spellweaving",38,false,0,5,0),
            new("3: Heal Cure & Buff","GiftOfRenewal","use_giftofrenewal","Cast Gift of Renewal on yourself outside combat for healing over time. 180s between attempts.","Spellweaving",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","ArcaneFocus","use_arcanefocus","Warn when an Arcane Focus is missing.","Spellweaving",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","CleansingWinds","use_cleansingwinds","Cleansing Winds heals, cures poison and removes debuffs. Requires 58 Mysticism; waits if a hostile is within 2 tiles.","Mysticism",58,false,0,5,0),
            new("3: Heal Cure & Buff","ArcaneEmpowerment","use_arcaneempowerment","SW: Arcane Empowerment — boosts spell damage and healing. Keep active. 3s cast, 50 mana. (req. 24 SW)","Spellweaving",24,false,0,5,0),
            new("3: Heal Cure & Buff","ReaperForm","use_reaperform","SW: Reaper Form — transform into a reaper, boosting spellweaving spell damage. 3s cast, 34 mana.","Spellweaving",0.1,false,0,5,0),
            new("3: Heal Cure & Buff","WraithForm","use_wraithform","Necro: Wraith Form — drains mana from enemies on melee hit. Mutually exclusive with Lich Form and Vampiric Embrace. (req. 15 Necro)","Necromancy",15,false,0,5,0),
            new("3: Heal Cure & Buff","LichForm","use_lichform","Necro: Lich Form — mana regenerates from INT, immune to poison. Mutually exclusive with Wraith Form and Vampiric Embrace. (req. 70 Necro)","Necromancy",70,false,0,5,0),
            new("3: Heal Cure & Buff","VampiricEmbrace","use_vampiricembrace","Necro: Vampiric Embrace — life drain on melee hit. Mutually exclusive with Wraith Form and Lich Form. (req. 99 Necro)","Necromancy",99,false,0,5,0),
            new("3: Heal Cure & Buff","StoneForm","use_stoneform","Mysticism: Stone Form — increases physical resistance significantly. 1.75s cast, 11 mana. (req. 33 Mysticism)","Mysticism",33,false,0,5,0),
            new("4: Mob Debuffs","EvilOmen","use_evil_omen","Necro: Evil Omen — next harmful spell against the target does increased damage. 6s cooldown. (req. 20 Necro)","Necromancy",20,false,0,5,0),
            new("4: Mob Debuffs","Curse","use_curse","Magery C4: Curse — reduces all mob stats. 55s duration, cast once per target. (req. 20 Magery)","Magery",20,false,0,5,0),
            new("4: Mob Debuffs","CorpseSkin","use_corpse_skin","Necro: Corpse Skin — lowers mob fire and poison resistance. 25s cooldown. (req. 20 Necro)","Necromancy",20,false,0,5,0),
            new("4: Mob Debuffs","Strangle","use_strangle","Necro: Strangle — damage over time. Tracks each mob separately and recasts near the estimated end. (req. 65 Necro)","Necromancy",65,false,0,5,0),
            new("4: Mob Debuffs","MindRot","use_mind_rot","Necro: Mind Rot — increases mana cost for the target. Excellent vs caster mobs. 25s cooldown. (req. 30 Necro)","Necromancy",30,false,0,5,0),
            new("4: Mob Debuffs","Poison","use_poison","Magery C3: Poison — poisons the target for damage over time. 20s cooldown.","Magery",0.1,false,0,5,0),
            new("4: Mob Debuffs","Wither","use_wither","Necro: Wither — self-centered cold AoE, also slows mobs. (req. 60 Necro)","Necromancy",60,false,0,5,0),
            new("4: Mob Debuffs","ManaVampire","use_mana_vampire","Magery C7: Mana Vampire — drains mana from the target and transfers it to you. 40 mana. (req. 60 Magery)","Magery",60,false,0,5,0),
            new("4: Mob Debuffs","MassSleep","use_mass_sleep","Mysticism C5: Mass Sleep — puts all nearby mobs to sleep (broken by damage). 20 mana. (req. 50 Mysticism)","Mysticism",50,false,0,5,0),
            new("4: Mob Debuffs","Paralyze","use_paralyze","Magery C6: Paralyze — freezes the target in place. 20 mana, 8s cooldown. (req. 50 Magery)","Magery",50,false,0,5,0),
            new("4: Mob Debuffs","Sleep","use_sleep","Mysticism C2: Sleep — puts a single target to sleep (broken by damage). 9 mana.","Mysticism",0.1,false,0,5,0),
            new("4: Mob Debuffs","SpellPlague","use_spellplague","Mysticism C7: Spell Plague — 40 mana. Chains explosions between nearby targets on contact with a spell.","Mysticism",66,false,0,5,0),
            new("5: Single Target","WordOfDeath","use_wordofdeath","SW: Word of Death — priority finisher below 30% target HP. Skips known mobs with 500 max HP or less. 50 mana, 3.5s cast. Damage depends on Arcane Focus.","Spellweaving",83,false,0,5,0),
            new("5: Single Target","FlameStrike","use_flamestrike","Magery C7: Flame Strike — 40 mana, 2.75s cast. Strong fire damage.","Magery",60,false,0,5,0),
            new("5: Single Target","EnergyBolt","use_energybolt","Magery C6: Energy Bolt — 20 mana, 2.5s cast. Good energy damage.","Magery",50,false,0,5,0),
            new("5: Single Target","MindBlast","use_mindblast","Magery C5: Mind Blast — 14 mana, 2.25s cast. Damage based on highest vs lowest stat diff.","Magery",40,false,0,5,0),
            new("5: Single Target","Lightning","use_lightning","Magery C4: Lightning — 11 mana, 2s cast. Reliable energy damage.","Magery",0.1,false,0,5,0),
            new("5: Single Target","Fireball","use_fireball","Magery C3: Fireball — 9 mana, 1.75s cast. Low-mana fire damage.","Magery",0.1,false,0,5,0),
            new("5: Single Target","Harm","use_harm","Magery C2: Harm — 6 mana, 1.5s cast. Close range only (2 tiles)!","Magery",0.1,false,0,5,0),
            new("5: Single Target","MagicArrow","use_magicarrow","Magery C1: Magic Arrow — 4 mana, 1.25s cast. Last-resort low-mana spell.","Magery",0.1,false,0,5,0),
            new("5: Single Target","EagleStrike","use_eaglestrike","Mysticism C3: Eagle Strike — 9 mana. Physical damage, bypasses magic resistance.","Mysticism",9,false,0,5,0),
            new("5: Single Target","Bombard","use_bombard","Mysticism C6: Bombard — physical damage, paralyzes target briefly. 2.25s cast, 20 mana. (req. 51 Mysticism)","Mysticism",51,false,0,5,0),
            new("5: Single Target","NetherBolt","use_nether_bolt","Mysticism C1: Nether Bolt — 4 mana. Low-mana fallback for Mysticism builds.","Mysticism",0.1,false,0,5,0),
            new("5: Single Target","ExplosionCombo","use_explosion_combo","Magery v0.5: Explosion + immediate follow-up burst — both land ~3s after cast.","Magery",40,false,0,5,0),
            new("5: Single Target","ComboFollowup","combo_followup","Spell paired with Explosion in the combo. Click to cycle: EB / FS / MB / Lit.","Magery",40,false,0,5,1),
            new("5: Single Target","Attack Lighthouses","use_attack_lighthouses","Opt in to Plunder Beacon / Blackthorn lighthouse item attacks within AttackRange. Uses enabled direct-damage spells after hostile mobs; includes damaged graphics. Saves per character.","",0.1,false,0,5,0),
            new("6: Multi Target","ChainLightning","use_chainlightning","Magery C7: Chain Lightning — 40 mana. Hits main target and jumps to nearby mobs.","Magery",60,false,0,5,0),
            new("6: Multi Target","MeteorSwarm","use_meteorswarm","Magery C7: Meteor Swarm — 40 mana. Fire AoE around target.","Magery",60,false,0,5,0),
            new("6: Multi Target","EssenceOfWind","use_essenceofwind","SW: Essence of Wind — 40 mana. Air AoE around target. Also lowers mob FCR.","Spellweaving",52,false,0,5,0),
            new("6: Multi Target","HailStorm","use_hailstorm","Mysticism C7: Hail Storm — 50 mana. Cold AoE around target. (req. 66 Mysticism)","Mysticism",66,false,0,5,0),
            new("6: Multi Target","NetherCyclone","use_nethercyclone","Mysticism C8: Nether Cyclone — 50 mana. Strong chaos AoE around target. Needs 80 Mysticism.","Mysticism",80,false,0,5,0),
            new("6: Multi Target","PoisonStrike","use_poison_strike","Necro: Poison Strike — targeted AoE poison damage. 17 mana. Closer mobs take more dmg. (req. 65 Necro)","Necromancy",65,false,0,5,0),
            new("7: Mass Target","Earthquake","use_earthquake","Magery C8: Earthquake — 50 mana. Self-centered AoE, hits all nearby mobs. Best mass spell.","Magery",70,false,0,5,0),
            new("7: Mass Target","Thunderstorm","use_thunderstorm","SW: Thunderstorm — 32 mana. Self-centered lightning AoE. Great for grouped mobs. (req. 10 SW)","Spellweaving",10,false,0,5,0),
            new("7: Mass Target","Wildfire","use_wildfire","SW: Wildfire — 50 mana. Targeted large fire AoE. Excellent for tight mob clusters. (req. 66 SW)","Spellweaving",66,false,0,5,0),
            new("8: Summons","Require Empowerment","summon_require_empowerment","When enabled, summons wait for Arcane Empowerment while no hostiles are nearby. Disable to summon without it. Summon Reaper is unaffected.","",0.1,false,0,5,0),
            new("8: Summons","AnimateDead","use_animate_dead","Necromancy: animate a corpse within 10 tiles only when a hostile is within AttackRange. Requires 40 Necromancy.","Necromancy",40,false,0,5,0),
            new("8: Summons","MirrorImage","use_mirror_image","Ninjitsu: cast Mirror Image when a hostile is within AttackRange and a follower slot is free. Requires 20 Ninjitsu and no mount.","Ninjitsu",20,false,0,5,0),
            new("8: Summons","ReleaseMirrorImage","use_mage_release_mirror","Release a Mirror Image at four followers while a hostile is nearby.","",0.1,false,0,5,0),
            new("8: Summons","NaturesFury","use_natures_fury","Spellweaving: summon Nature's Fury only when a hostile is within AttackRange and a follower slot is free.","Spellweaving",0.1,false,0,5,0),
            new("8: Summons","SummonFey","use_summonfey","SW: Summon Fey — summon pixies to assist in combat. Re-summons when followers drop below threshold.","Spellweaving",38,false,0,5,0),
            new("8: Summons","SummonFiend","use_summonfiend","SW: Summon Fiend — summon imps to assist in combat. Re-summons when followers drop below threshold.","Spellweaving",38,false,0,5,0),
            new("8: Summons","AnimatedWeapon","use_animated_weapon","Mysticism: Animated Weapon — summons when enough follower slots are free. Requires 33 Mysticism.","Mysticism",33,false,0,5,0),
            new("8: Summons","RisingColossus","use_risingcolossus","Mysticism: Rising Colossus — summon a powerful elemental colossus. Needs 80+ Mysticism.","Mysticism",80,false,0,5,0),
            new("8: Summons","SummonElemental","use_summonelemental","Magery C8: Summon Elemental — summon an elemental of the chosen type. Set ElementalType below.","Magery",70,false,0,5,0),
            new("8: Summons","SummonDaemon","use_summon_daemon","Magery C8: Summon Daemon — summon a daemon. Re-summons when followers drop below threshold. (req. 70 Magery)","Magery",70,false,0,5,0),
            new("8: Summons","DaemonThreshold","daemon_threshold","Re-summon Daemon when follower count drops below this value. (Default: 1)","",0.1,false,0,5,1),
            new("8: Summons","EnergyVortex","use_energy_vortex","Magery C7: Energy Vortex — summon an energy vortex near player. Re-summons when followers drop below threshold. (req. 60 Magery)","Magery",60,false,0,5,0),
            new("8: Summons","EnergyVortexThreshold","energy_vortex_threshold","Re-summon Energy Vortex when follower count drops below this value. (Default: 1)","",0.1,false,0,5,1),
            new("8: Summons","BladeSpirit","use_blade_spirit","Magery C6: Blade Spirits — summon blade spirits near player. Re-summons when followers drop below threshold. (req. 50 Magery)","Magery",50,false,0,5,0),
            new("8: Summons","BladeSpiritThreshold","blade_spirit_threshold","Re-summon Blade Spirits when follower count drops below this value. (Default: 1)","",0.1,false,0,5,1),
            new("8: Summons","SummonCreature","use_summon_creature","Magery C5: Summon Creature — summons a random creature to assist. Re-summons when followers drop below threshold.","Magery",0.1,false,0,5,0),
            new("8: Summons","ElementalType","elemental_type","Elemental type: 0=Air  1=Earth  2=Fire  3=Water","",0.1,false,0,3,1),
            new("8: Summons","FeyThreshold","fey_threshold","Re-summon Fey/Fiend when follower count drops below this value. (Default: 3)","",0.1,false,0,5,1),
            new("8: Summons","ElementalThreshold","elemental_threshold","Re-summon Elemental when follower count drops below this value. (Default: 2)","",0.1,false,0,5,1),
            new("8: Summons","CreatureThreshold","creature_threshold","Re-summon Creature when follower count drops below this value. (Default: 1)","",0.1,false,0,5,1),
            new("9: Skill Masteries","CommandUndead","use_command_undead","Necromancy Mastery: Command Undead — seizes control of a nearby undead. 3s cast. (req. 90 real Necromancy)","Necromancy",90,true,0,5,0),
            new("9: Skill Masteries","Conduit","use_conduit","Necromancy Mastery: Conduit — channels necromantic energy around you. 2.25s cast. (req. 90 real Necromancy)","Necromancy",90,true,0,5,0),
            new("9: Skill Masteries","DeathRay","use_death_ray","Magery Mastery: Death Ray — fires a powerful targeted beam. 2.25s cast. (req. 90 real Magery)","Magery",90,true,0,5,0),
            new("9: Skill Masteries","EtherealBlast","use_ethereal_blast","Magery Mastery: Ethereal Blast — self-centered AoE explosion. 2.25s cast. (req. 90 real Magery)","Magery",90,true,0,5,0),
            new("9: Skill Masteries","ManaShield","use_mana_shield","Spellweaving Mastery: Mana Shield — converts damage received into mana loss. Keep active. (req. 90 real Spellweaving)","Spellweaving",90,true,0,5,0),
            new("9: Skill Masteries","MysticWeapon","use_mystic_weapon","Mysticism Mastery: Mystic Weapon — imbues your weapon with mystical energy. Keep active. (req. 90 real Mysticism)","Mysticism",90,true,0,5,0),
            new("9: Skill Masteries","NetherBlast","use_nether_blast","Mysticism Mastery: Nether Blast — directional ground field. 2s cast, 40 base mana. (req. 90 real Mysticism)","Mysticism",90,true,0,5,0),
            new("9: Skill Masteries","NBShowTiles","use_nb_show_tiles","Mark valid Nether Blast casting tiles on the ground (green runes, client-side only).","Mysticism",90,true,0,5,0),
            new("9: Skill Masteries","NBAutoMove","use_nb_auto_move","Auto-walk to the nearest valid NB tile when misaligned. Blocked while poisoned, bleeding, casting, or below the HP threshold.","Mysticism",90,true,0,5,0),
            new("9: Skill Masteries","NBMoveHP","nb_move_hp_min","Minimum HP % required for NB auto-move. Default 50.","Mysticism",90,true,20,95,5),
            new("9: Skill Masteries","ReaperThreshold","reaper_threshold","Re-summon Reaper when follower count drops below this value. (Default: 4)","Spellweaving",90,true,0,5,1),
            new("9: Skill Masteries","SummonReaper","use_summon_reaper","Spellweaving Mastery: Summon Reaper — summon a reaper to assist in combat. Re-summons when followers drop below threshold. (req. 90 real Spellweaving)","Spellweaving",90,true,0,5,0),
            new("A: Bard","AreaPeace","use_area_peace","Bard: Area Peacemaking — peaces all nearby mobs, centered on self.","Peacemaking",0.1,false,0,5,0),
            new("A: Bard","CheckInstrument","use_check_instrument","Warn if no instrument is found in your backpack.","",0.1,false,0,5,0),
            new("A: Bard","Despair","use_despair","Bard Mastery: Despair — reduces the target's stats and skills. (req. 90 real Musicianship)","Musicianship",90,true,0,5,0),
            new("A: Bard","Discordance","use_discordance","Bard: Discordance — reduces the nearest mob's skills and stats.","Discordance",0.1,false,0,5,0),
            new("A: Bard","Inspire","use_inspire","Bard Mastery: Inspire — boosts damage for you and nearby allies. (req. 90 real Musicianship)","Musicianship",90,true,0,5,0),
            new("A: Bard","Invigorate","use_invigorate","Bard Mastery: Invigorate — regenerates stamina for you and nearby allies. (req. 90 real Musicianship)","Musicianship",90,true,0,5,0),
            new("A: Bard","Peace","use_peace","Bard: Peacemaking — peaces the nearest mob.","Peacemaking",0.1,false,0,5,0),
            new("A: Bard","Perseverance","use_perseverance","Bard Mastery: Perseverance — reduces damage taken for you and nearby allies. (req. 90 real Musicianship)","Musicianship",90,true,0,5,0),
            new("A: Bard","Provocation","use_provocation","Bard: Provocation — provokes two mobs to fight each other. Requires 2+ mobs in range.","Provocation",0.1,false,0,5,0),
            new("A: Bard","Resilience","use_resilience","Bard Mastery: Resilience — increases HP regeneration for you and nearby allies. (req. 90 real Musicianship)","Musicianship",90,true,0,5,0),
            new("A: Bard","Tribulation","use_tribulation","Bard Mastery: Tribulation — target takes extra damage from all sources. (req. 90 real Musicianship)","Musicianship",90,true,0,5,0),
            new("B: Tamer","PetSync","use_mage_pet_sync","Command followers to attack your current target.","",0.1,false,0,5,0),
            new("B: Tamer","AutoCurePet","use_auto_cure_pet","Automatically cure poisoned pets using the selected heal method.","",0.1,false,0,5,0),
            new("B: Tamer","BlessPets","use_bless_pets","Magery C3: Bless each pet — +10 to all stats. Re-cast every ~90s per pet.","Magery",22,false,0,5,0),
            new("B: Tamer","AutoHealPet","use_auto_heal_pet","Automatically heal pets when their HP drops below the threshold.","",0.1,false,0,5,0),
            new("B: Tamer","PetGiftOfLife","use_pet_giftoflife","Cast Gift of Life on all pets — auto-resurrects on death. Refreshed every 90s. (req. 80 SW)","Spellweaving",80,false,0,5,0),
            new("B: Tamer","PetGiftOfRenewal","use_pet_giftofrenewal","Cast Gift of Renewal on the closest pet for healing over time. 180s cooldown.","Spellweaving",0.1,false,0,5,0),
            new("B: Tamer","PetHealOption","pet_heal_option","Heal method: 1=External agent  2=Magery (Greater Heal/Arch Cure)  3=Mysticism (Cleansing Winds)  4=External agent + Magery","",0.1,false,1,4,1),
            new("B: Tamer","PetHPThreshold","pet_hp_threshold","Pet HP percentage below which healing is triggered (default: 90).","",0.1,false,1,100,1),
            new("C: Advanced","ResistAware","use_resist_aware","Re-rank the single-target cascade by mob.weakres (MOBSLIST). Prefers the strongest enabled spell that matches the mob's elemental weakness.","",0.1,false,0,5,0),
            new("C: Advanced","NukeCascade","use_nuke_cascade","After Evil Omen or Corpse Skin lands, bias the next cast toward the strongest enabled nuke for ~1.5s.","",0.1,false,0,5,0),
            new("C: Advanced","ComboCooldown","combo_cooldown_ms","Min delay between Explosion-combo repeats (ms). Default 1500.","",0.1,false,500,5000,250),
            new("C: Advanced","UrgentBuffHP","urgent_buff_threshold","HP% below which defensive buffs may be refreshed. Buffs wait while healing or cure is needed. Default 60.","",0.1,false,30,95,5),
            new("C: Advanced","StatusOverlay","use_status_overlay","Periodic overhead status line: HP%/MP%/Followers/active-buff badges/target HP.","",0.1,false,0,5,0),
            new("C: Advanced","OverlayMs","status_overlay_ms","Throttle for the status overlay (ms). Default 8000.","",0.1,false,2000,30000,1000),
            new("C: Advanced","SummonCounter","use_summon_counter","Head-message follower count after each successful summon.","",0.1,false,0,5,0),
            new("C: Advanced","SkipDebuffsOnTrash","use_skip_debuffs_on_trash","Skip expensive debuffs (Evil Omen, Strangle, Corpse Skin etc.) on trash mobs — they die before payoff lands.","",0.1,false,0,5,0),
            new("C: Advanced","ManaAware","use_mana_aware","Skip top-tier nukes (Flame Strike) on trash mobs when mana is below 70%.","",0.1,false,0,5,0),
            new("C: Advanced","SlayerAnnounce","use_slayer_announce","Head-message when an equipped slayer matches a mob in MOBSLIST.","",0.1,false,0,5,0),
            new("C: Advanced","TrashHpCap","trash_hp_cap","Real HP threshold below which a mob counts as 'trash'. Default 250.","",0.1,false,50,1000,25),
            new("C: Advanced","BossHpMin","boss_hp_min","Real HP threshold at/above which a mob counts as 'boss'. Default 3000.","",0.1,false,1000,50000,500),
            new("C: Advanced","LowManaMode","use_low_mana_mode","Below the mana threshold: skip debuffs and expensive nukes until mana recovers.","",0.1,false,0,5,0),
            new("C: Advanced","LowManaPct","low_mana_threshold","Mana % below which low-mana mode activates. Default 25.","",0.1,false,10,60,5),
        };
        static JObject Defaults() => JObject.Parse(@"{
            ""attack_blues"": 0,
            ""attack_red_humans"": 0,
            ""attack_blue_changelings"": 0,
            ""use_attack_lighthouses"": 0,
            ""use_messages"": 1,
            ""use_mobinfo"": 0,
            ""use_bagofsending"": 1,
            ""use_move_artis"": 0,
            ""lootbag_serial"": 0,
            ""mage_ignored_serials"": ""[]"",
            ""use_drop_heirlooms"": 0,
            ""use_mage_heal_potion"": 0,
            ""use_mage_cure_potion"": 0,
            ""mage_heal_potion_pct"": 20,
            ""use_mage_pet_sync"": 0,
            ""use_mage_release_mirror"": 0,
            ""use_trappedcrate"": 1,
            ""use_townbuff"": 1,
            ""use_checkforlegendaries"": 1,
            ""use_checkforraremobs"": 1,
            ""use_stopwarwhenrare"": 0,
            ""use_distancemarker"": 1,
            ""use_bluemarkermode"": 0,
            ""use_arcanefocus"": 1,
            ""use_dresslist"": 0,
            ""attackrange"": 12,
            ""multi_threshold"": 2,
            ""mass_threshold"": 4,
            ""honordistance"": 10,
            ""use_spirit_speak_heal"": 0,
            ""use_heal"": 1,
            ""heal_threshold"": 90,
            ""use_enchanted_apple"": 0,
            ""use_orange_petals"": 0,
            ""use_cure"": 1,
            ""use_magicreflect"": 1,
            ""use_reactivearmor"": 1,
            ""use_protection"": 0,
            ""use_attuneweapon"": 0,
            ""use_giftoflife"": 0,
            ""use_cleansingwinds"": 1,
            ""use_arcaneempowerment"": 1,
            ""use_giftofrenewal"": 0,
            ""use_reaperform"": 0,
            ""use_wraithform"": 0,
            ""use_lichform"": 0,
            ""use_vampiricembrace"": 0,
            ""use_stoneform"": 0,
            ""use_evil_omen"": 0,
            ""use_curse"": 0,
            ""use_corpse_skin"": 0,
            ""use_strangle"": 0,
            ""use_mind_rot"": 0,
            ""use_poison"": 0,
            ""use_sleep"": 0,
            ""use_mass_sleep"": 0,
            ""use_paralyze"": 0,
            ""use_mana_vampire"": 0,
            ""use_flamestrike"": 0,
            ""use_energybolt"": 1,
            ""use_mindblast"": 0,
            ""use_lightning"": 0,
            ""use_fireball"": 0,
            ""use_harm"": 0,
            ""use_magicarrow"": 0,
            ""use_wordofdeath"": 1,
            ""use_nether_bolt"": 0,
            ""use_eaglestrike"": 0,
            ""use_bombard"": 0,
            ""use_explosion_combo"": 0,
            ""combo_followup"": ""energybolt"",
            ""use_chainlightning"": 0,
            ""use_meteorswarm"": 0,
            ""use_thunderstorm"": 0,
            ""use_wither"": 0,
            ""use_essenceofwind"": 0,
            ""use_hailstorm"": 0,
            ""use_nethercyclone"": 1,
            ""use_earthquake"": 0,
            ""use_wildfire"": 0,
            ""use_spellplague"": 0,
            ""summon_require_empowerment"": 1,
            ""use_animate_dead"": 0,
            ""use_mirror_image"": 0,
            ""use_natures_fury"": 0,
            ""use_summonfey"": 0,
            ""use_summonfiend"": 0,
            ""use_animated_weapon"": 0,
            ""use_risingcolossus"": 1,
            ""use_summonelemental"": 0,
            ""elemental_type"": 0,
            ""fey_threshold"": 3,
            ""elemental_threshold"": 4,
            ""use_summon_creature"": 1,
            ""creature_threshold"": 4,
            ""use_summon_daemon"": 0,
            ""daemon_threshold"": 4,
            ""use_blade_spirit"": 0,
            ""blade_spirit_threshold"": 2,
            ""use_energy_vortex"": 0,
            ""energy_vortex_threshold"": 2,
            ""use_death_ray"": 0,
            ""use_ethereal_blast"": 0,
            ""use_mana_shield"": 0,
            ""use_summon_reaper"": 0,
            ""reaper_threshold"": 4,
            ""use_command_undead"": 0,
            ""use_conduit"": 0,
            ""use_nether_blast"": 1,
            ""use_mystic_weapon"": 0,
            ""use_check_instrument"": 1,
            ""use_discordance"": 0,
            ""use_peace"": 0,
            ""use_area_peace"": 0,
            ""use_provocation"": 0,
            ""use_tribulation"": 0,
            ""use_despair"": 0,
            ""use_resilience"": 0,
            ""use_perseverance"": 0,
            ""use_inspire"": 0,
            ""use_invigorate"": 0,
            ""use_auto_heal_pet"": 0,
            ""use_auto_cure_pet"": 0,
            ""pet_hp_threshold"": 90,
            ""pet_heal_option"": 1,
            ""use_pet_giftoflife"": 0,
            ""use_pet_giftofrenewal"": 0,
            ""use_resist_aware"": 1,
            ""use_nuke_cascade"": 1,
            ""combo_cooldown_ms"": 1500,
            ""urgent_buff_threshold"": 60,
            ""use_status_overlay"": 0,
            ""status_overlay_ms"": 8000,
            ""use_summon_counter"": 1,
            ""use_skip_debuffs_on_trash"": 1,
            ""use_mana_aware"": 1,
            ""use_slayer_announce"": 1,
            ""trash_hp_cap"": 250,
            ""boss_hp_min"": 3000,
            ""use_low_mana_mode"": 1,
            ""low_mana_threshold"": 25,
            ""use_nb_show_tiles"": 0,
            ""use_nb_auto_move"": 0,
            ""nb_move_hp_min"": 50,
            ""use_slayer_autoswap"": 0,
            ""use_bless"": 0,
            ""use_bless_pets"": 0,
            ""use_poison_strike"": 0,
            ""activeattack"": 1,
            ""use_honor"": 0
        }");
        static readonly JObject Presets = JObject.Parse(@"{
            ""trash"": {
                ""use_evil_omen"": 0,
                ""use_corpse_skin"": 0,
                ""use_strangle"": 0,
                ""use_mind_rot"": 0,
                ""use_explosion_combo"": 0,
                ""use_flamestrike"": 0,
                ""use_energybolt"": 1,
                ""use_mindblast"": 1,
                ""use_lightning"": 1,
                ""use_chainlightning"": 1,
                ""use_meteorswarm"": 0,
                ""use_wither"": 1,
                ""use_skip_debuffs_on_trash"": 1,
                ""use_mana_aware"": 1,
                ""multi_threshold"": 2,
                ""mass_threshold"": 4,
                ""urgent_buff_threshold"": 50
            },
            ""boss"": {
                ""use_evil_omen"": 1,
                ""use_corpse_skin"": 1,
                ""use_strangle"": 1,
                ""use_mind_rot"": 1,
                ""use_explosion_combo"": 1,
                ""use_flamestrike"": 1,
                ""use_energybolt"": 1,
                ""use_wordofdeath"": 1,
                ""use_arcaneempowerment"": 1,
                ""use_magicreflect"": 1,
                ""use_reactivearmor"": 1,
                ""use_mana_shield"": 1,
                ""use_nuke_cascade"": 1,
                ""use_resist_aware"": 1,
                ""use_skip_debuffs_on_trash"": 1,
                ""urgent_buff_threshold"": 70
            },
            ""solo"": {
                ""use_summonfey"": 1,
                ""use_summonfiend"": 1,
                ""use_risingcolossus"": 1,
                ""use_magicreflect"": 1,
                ""use_reactivearmor"": 1,
                ""use_protection"": 0,
                ""use_mana_shield"": 1,
                ""use_vampiricembrace"": 1,
                ""use_energybolt"": 1,
                ""use_flamestrike"": 1,
                ""use_evil_omen"": 1,
                ""use_corpse_skin"": 1,
                ""urgent_buff_threshold"": 70
            }
        }");
        static readonly HashSet<string> Artifacts = new(StringComparer.OrdinalIgnoreCase) {"Flute of Renewal","blighted cotton","gnaw's fang","thorny briar","sabrix's eye","lissith's silk","irk's brain","Raptor Claw","Tome of Enlightenment","Void Infused Kilt","Axe of Abandon","Ancient Farmer's Kasa","Totem of the Void","Bloodwood Spirit","Soul Seeker","Fey Leggings","Boomstick","Talon Bite","Robe of the Equinox","Blade Dance","Flesh Ripper","Aegis of Grace","Righteous Anger","Bonesmasher","Raed's Glory","Brightsight Lenses","Wildfire Bow","Quiver of the Elements","Quiver of Rage","Helm of Swiftness","Robe of the Eclipse","Windsong","Gauntlets of Villainous Epiphany","Breastplate of Virtuous Epiphany","Legs of Virtuous Epiphany","Helm of Villainous Epiphany","Arms of Villainous Epiphany","Kilt of Virtuous Epiphany","Tattered Remnants of an Ancient Scroll","Helm of Virtuous Epiphany","Gorget of Villainous Epiphany","Earrings of Villainous Epiphany","Gorget of Virtuous Epiphany","Demon Bridle Ring","Sword of Shattered Hopes","Blade of Battle","Giant Steps","Demon Forks","Peasant's Bokuto","Pigments of Tokuno","Exiler","Pilfered Dancer Fans","Gloves of the Pugilist","Ancient Samurai Do","Dragon Nunchaku","Staff of Power","Honorable Swords of Nami","Honorable Swords of Ryo","Arms of Tactical Excellence","Hanzo's Bow","Gloves of the Sun","Legs of Stability","Daimyo's Helm","Black Lotus Hood","Leurocian's Mempo of Fortune","The Destroyer","Brightblade","Blight of the Tundra","Storm Caller","Pixie Swatter","Blaze of Death","Cavorting Club","Enchanted Titan Leg Bone","Bow of the Juka King","Burglar's Bandana","Night's Kiss","Phillip's Wooden Steed","Nox Ranger's Heavy Crossbow","Iolo's Lute","Wrath of the Dryad","Alchemist's Bauble","Orcish Visage","Polar Bear Mask","Katrina's Crook","Heart of the Lion","a map of the known world","Sollerets of Sacrifice (Virtue Armor Set)","Sentinel's Guard","Legs of Honor (Virtue Armor Set)","Jaana's Staff","Helm of Spirituality (Virtue Armor Set)","Violet Courage","Lord Blackthorn's Exemplar","Arms of Compassion (Virtue Armor Set)","Gauntlets of Valor (Virtue Armor Set)","Shield of Invulnerability","Dragon's End","Breastplate of Justice (Virtue Armor Set)","Arctic Death Dealer","Luna Lance","Ankh Pendant","Gold Bricks","Gwenno's Harp","Gorget of Honesty (Virtue Armor Set)"};
        static readonly HashSet<string> IgnoredNames = new(StringComparer.OrdinalIgnoreCase) {"a reaper","a rising colossus","a nature's fury","a blade spirit","an energy vortex"};
        static readonly Dictionary<string,string[]> Groups = new() {
            ["Reptile"] = new string[] {"Reptile","DragonSlaying","Snake","Lizardman"},
            ["Dragon"] = new string[] {"DragonSlaying","Reptile"},
            ["Repond"] = new string[] {"Repond"},
            ["Fey"] = new string[] {"Fey"},
            ["Undead"] = new string[] {"Undead"},
            ["Elemental"] = new string[] {"Elemental"},
            ["Demon"] = new string[] {"Demon"},
            ["Arachnid"] = new string[] {"Arachnid"},
        };
        static readonly Dictionary<string,(int Hp,int Karma,string Weak,string[] Slayers)> Monsters = new(StringComparer.OrdinalIgnoreCase) {
            ["400Adrian"] = (60000,22000,"Physical",new string[] {}),
            ["728Medusa"] = (60000,-22000,"Physical",new string[] {}),
            ["38aservantofSemidar"] = (0,-1,"Physical",new string[] {}),
            ["176Silvani"] = (600,20000,"Fire",new string[] {"Fey"}),
            ["400asoulboundpirateraider"] = (250,-2000,"Physical",new string[] {}),
            ["400asoulboundswashbuckler"] = (125,-2000,"Physical",new string[] {}),
            ["306adaemon"] = (1000,-24000,"Fire",new string[] {}),
            ["58amysteriouswisp"] = (135,-1,"Poison",new string[] {}),
            ["293avollem"] = (315,0,"Energy",new string[] {}),
            ["265Abscess"] = (7540,-1,"Cold",new string[] {}),
            ["147DrelgortheImpaler"] = (136,-3600,"Fire",new string[] {}),
            ["13Flurry"] = (477,-4500,"Poison",new string[] {}),
            ["400GrimmochDrummel"] = (207,-1000,"Energy",new string[] {}),
            ["400LysanderGathenwale"] = (207,-10000,"Fire",new string[] {}),
            ["13Mistral"] = (609,-4500,"Poison",new string[] {}),
            ["400MorgBergen"] = (207,-1000,"Fire",new string[] {}),
            ["780NightTerror"] = (50000,-8000,"Physical",new string[] {}),
            ["311ashadowknight"] = (5000,-25000,"Energy",new string[] {}),
            ["401TavaraSewel"] = (207,-1000,"Physical",new string[] {}),
            ["13Tempest"] = (602,-4500,"Cold",new string[] {}),
            ["206Thrasher"] = (984,-22400,"Cold",new string[] {}),
            ["400Tyball'sShadow"] = (3000,-20000,"Physical",new string[] {}),
            ["11Virulent"] = (740,-21000,"Fire",new string[] {}),
            ["312anabyssmalhorror"] = (6000,-26000,"Physical",new string[] {}),
            ["312anAbyssalAbomination"] = (750,-26000,"Physical",new string[] {}),
            ["158anacidelemental"] = (213,-10000,"Fire",new string[] {}),
            ["51anacidslug"] = (370,-1,"Fire",new string[] {}),
            ["107anagapiteelemental"] = (153,-3500,"Energy",new string[] {}),
            ["13anairelemental"] = (93,-4500,"Cold",new string[] {}),
            ["202analligator"] = (60,-600,"Cold",new string[] {}),
            ["1290anallosaurus"] = (18000,-21000,"Fire",new string[] {}),
            ["1292ananchisaur"] = (3718,-8000,"Cold",new string[] {}),
            ["78anancientlich"] = (595,-23000,"Fire",new string[] {"Undead"}),
            ["46anancientwyrm"] = (711,-22500,"Poison",new string[] {"Reptile","DragonSlaying"}),
            ["787anantlion"] = (162,-4500,"Fire",new string[] {}),
            ["784anarcanedaemon"] = (115,-10000,"Cold",new string[] {}),
            ["40anarchdeamon"] = (711,-24000,"Energy",new string[] {}),
            ["1287anArchaeosaurus"] = (2500,-8100,"Physical",new string[] {}),
            ["135anarcticogrelord"] = (552,-15000,"Fire",new string[] {"Repond"}),
            ["246abakekitsune"] = (350,-8000,"Physical",new string[] {}),
            ["40abalron"] = (711,-24000,"Energy",new string[] {}),
            ["716abattlechickenlizard"] = (177,0,"Cold",new string[] {}),
            ["767abetrayer"] = (300,-15000,"Energy",new string[] {}),
            ["6acrow"] = (55,0,"Physical",new string[] {}),
            ["211ablackbear"] = (60,0,"Fire",new string[] {}),
            ["807ablacksoleninfiltrator"] = (162,-6500,"Cold",new string[] {}),
            ["806ablacksoleninfiltrator"] = (107,-3000,"Cold",new string[] {}),
            ["807ablacksolenqueen"] = (162,-4500,"Cold",new string[] {}),
            ["806ablacksolenwarrior"] = (107,-3000,"Cold",new string[] {}),
            ["805ablacksolenworker"] = (72,-1500,"Cold",new string[] {}),
            ["159abloodelemental"] = (369,-12500,"Fire",new string[] {}),
            ["1423BloodFox"] = (200,-1,"Fire",new string[] {}),
            ["287abloodworm"] = (422,-1,"Energy",new string[] {}),
            ["290aboar"] = (15,0,"Cold",new string[] {}),
            ["780abogthing"] = (540,-8000,"Cold",new string[] {}),
            ["153abogle"] = (60,-4000,"Physical",new string[] {}),
            ["779abogling"] = (72,-450,"Fire",new string[] {}),
            ["308abonedemon"] = (3600,-20000,"Fire",new string[] {}),
            ["57aboneknight"] = (150,-3000,"Fire",new string[] {"Undead"}),
            ["148abonemage"] = (60,-3000,"Fire",new string[] {"Undead"}),
            ["401afemale"] = (100,-1000,"Physical",new string[] {}),
            ["400afemale"] = (100,-1000,"Physical",new string[] {}),
            ["400amale"] = (2400,4500,"Cold",new string[] {}),
            ["108abronzeelemental"] = (153,-5000,"Cold",new string[] {}),
            ["167abrownbear"] = (60,-1,"Fire",new string[] {}),
            ["775abulbousputrification"] = (1231,-1,"Fire",new string[] {}),
            ["232abull"] = (64,0,"Fire",new string[] {}),
            ["233abull"] = (64,0,"Fire",new string[] {}),
            ["81abullfrog"] = (42,0,"Fire",new string[] {}),
            ["201acat"] = (6,150,"Fire",new string[] {}),
            ["101acentaur"] = (172,-1,"Cold",new string[] {"Fey"}),
            ["264Changeling"] = (211,-15000,"Fire",new string[] {}),
            ["792achaosdaemon"] = (110,-4000,"Poison",new string[] {}),
            ["400achaosdragoon"] = (225,-5000,"Physical",new string[] {}),
            ["400achaosdragoonelite"] = (350,-8000,"Fire",new string[] {}),
            ["208achicken"] = (3,0,"Fire",new string[] {}),
            ["716achickenlizard"] = (95,0,"Cold",new string[] {}),
            ["142ClanChitterAssistant"] = (145,-6500,"Energy",new string[] {}),
            ["142ClanScratchTinkerer"] = (2068,-6500,"Poison",new string[] {}),
            ["42ClanRibbonCourtier"] = (2100,-1500,"Fire",new string[] {}),
            ["42ClanRibbonSupplicant"] = (127,-1500,"Energy",new string[] {}),
            ["238ClanRibbonPlagueRat"] = (92,-150,"Poison",new string[] {}),
            ["42ClanScratchHenchrat"] = (2065,-1500,"Energy",new string[] {}),
            ["142ClanScratchScrounger"] = (135,-6500,"Poison",new string[] {}),
            ["98ClanScratchSavageWolf"] = (65,-3400,"Fire",new string[] {}),
            ["717aclockworkscorpion"] = (210,-3500,"Energy",new string[] {}),
            ["60acolddrake"] = (500,-12000,"Fire",new string[] {}),
            ["61acolddrake"] = (500,-12000,"Fire",new string[] {}),
            ["109acopperelemental"] = (153,-4800,"Energy",new string[] {}),
            ["52acoralsnake"] = (200,-300,"Cold",new string[] {"Reptile","Snake"}),
            ["260acorporealbrume"] = (1250,-12000,"Energy",new string[] {}),
            ["8acorpser"] = (108,-1000,"Energy",new string[] {}),
            ["51acorrosiveslime"] = (19,-300,"Fire",new string[] {}),
            ["970acorruptedsoul"] = (69,-5000,"Poison",new string[] {}),
            ["63acougar"] = (48,0,"Energy",new string[] {}),
            ["216acow"] = (18,0,"Fire",new string[] {}),
            ["231acow"] = (18,0,"Fire",new string[] {}),
            ["254acrane"] = (35,200,"Fire",new string[] {}),
            ["784acrystaldaemon"] = (220,-15000,"Fire",new string[] {}),
            ["300acrystalelemental"] = (150,-6500,"Fire",new string[] {}),
            ["265acrystalhydra"] = (1500,-17000,"Fire",new string[] {}),
            ["123CrystalLatticeSeeker"] = (550,-17000,"Fire",new string[] {}),
            ["13acrystalvortex"] = (400,-17000,"Fire",new string[] {}),
            ["147cursedmetallicknight"] = (150,-3000,"Fire",new string[] {}),
            ["148cursedmetallicmage"] = (66,-3000,"Fire",new string[] {}),
            ["3acursedsoul"] = (20,-200,"Cold",new string[] {}),
            ["75acyclopeanwarrior"] = (231,-4500,"Cold",new string[] {}),
            ["9adaemon"] = (303,-15000,"Poison",new string[] {}),
            ["78adarkguardian"] = (180,-5000,"Fire",new string[] {}),
            ["165adarkwisp"] = (135,-4000,"Poison",new string[] {}),
            ["313adarknightcreeper"] = (4000,-22000,"Physical",new string[] {}),
            ["242adeathwatchbeetle"] = (145,-1400,"Fire",new string[] {}),
            ["242adeathwatchbeetlehatchling"] = (60,-700,"Fire",new string[] {}),
            ["150adeepseaserpent"] = (255,-6000,"Energy",new string[] {"Reptile","Snake"}),
            ["318ademonknight"] = (30000,-28000,"Fire",new string[] {}),
            ["717adesertscorpion"] = (400,-8100,"Cold",new string[] {}),
            ["303adevourerofsouls"] = (650,-9500,"Cold",new string[] {}),
            ["1285adimetrosaur"] = (5400,-17000,"Fire",new string[] {}),
            ["23adirewolf"] = (72,-2500,"Cold",new string[] {}),
            ["217adog"] = (22,300,"Fire",new string[] {}),
            ["151adolphin"] = (27,2000,"Poison",new string[] {}),
            ["777adoppleganger"] = (120,-1000,"Fire",new string[] {}),
            ["12adragon"] = (495,-15000,"Poison",new string[] {"Reptile","DragonSlaying"}),
            ["59adragon"] = (495,-15000,"Poison",new string[] {"Reptile","DragonSlaying"}),
            ["1294adragonturtlehatchling"] = (850,-16000,"Cold",new string[] {}),
            ["719adragonwolf"] = (860,-8500,"Fire",new string[] {}),
            ["60adrake"] = (258,-5500,"Poison",new string[] {"Reptile","DragonSlaying"}),
            ["61adrake"] = (258,-5500,"Poison",new string[] {"Reptile","DragonSlaying"}),
            ["11adreadspider"] = (132,-5000,"Fire",new string[] {"Arachnid","Spider"}),
            ["740adreamwraith"] = (650,-4000,"Energy",new string[] {}),
            ["110adullcopperelemental"] = (153,-3500,"Cold",new string[] {}),
            ["5aneagle"] = (27,0,"Poison",new string[] {}),
            ["14anearthelemental"] = (93,-3500,"Fire",new string[] {}),
            ["4aneffeteputridgargoyle"] = (111,-3500,"Energy",new string[] {}),
            ["722aneffeteundeadgargoyle"] = (70,-3500,"Fire",new string[] {}),
            ["131anefreet"] = (213,-10000,"Cold",new string[] {}),
            ["22aneldergazer"] = (195,-12500,"Cold",new string[] {}),
            ["14EnragedEarthElemental"] = (550,-3500,"Fire",new string[] {}),
            ["753anenslavedgargoyle"] = (212,-1,"Cold",new string[] {}),
            ["334enslavedgoblinkeeper"] = (174,-1500,"Poison",new string[] {}),
            ["334enslavedgoblinmage"] = (174,-1500,"Energy",new string[] {}),
            ["334enslavedgoblinscout"] = (182,-1500,"Poison",new string[] {}),
            ["334enslavedgraygoblin"] = (179,-1500,"Energy",new string[] {}),
            ["334enslavedgreengoblin"] = (184,-1500,"Energy",new string[] {}),
            ["723greengoblinalchemist"] = (196,-1500,"Energy",new string[] {}),
            ["123anetherealwarrior"] = (471,7000,"Fire",new string[] {}),
            ["18anettin"] = (99,-3000,"Fire",new string[] {"Repond"}),
            ["124anevilmage"] = (63,-2500,"Cold",new string[] {}),
            ["125anevilmagelord"] = (63,-10500,"Fire",new string[] {}),
            ["126anevilmagelord"] = (63,-10500,"Fire",new string[] {}),
            ["757exodusminion"] = (570,-18000,"Cold",new string[] {}),
            ["756exodusoverseer"] = (390,-10000,"Cold",new string[] {}),
            ["718fairydragon"] = (403,-15000,"Physical",new string[] {}),
            ["247afandancer"] = (430,-9000,"Physical",new string[] {}),
            ["301aferaltreefellow"] = (1320,-3000,"Fire",new string[] {}),
            ["279aferret"] = (50,0,"Fire",new string[] {}),
            ["273afetidessence"] = (650,-3700,"Physical",new string[] {}),
            ["738afireant"] = (299,-1,"Cold",new string[] {}),
            ["9afiredaemon"] = (1174,-15000,"Cold",new string[] {}),
            ["15afireelemental"] = (93,-4500,"Cold",new string[] {}),
            ["130afiregargoyle"] = (240,-3500,"Cold",new string[] {}),
            ["304afleshgolem"] = (120,-1800,"Cold",new string[] {}),
            ["315afleshrenderer"] = (4500,-23000,"Fire",new string[] {}),
            ["12afrostdragon"] = (2250,-25000,"Fire",new string[] {"Reptile","DragonSlaying"}),
            ["59afrostdragon"] = (2250,-25000,"Fire",new string[] {"Reptile","DragonSlaying"}),
            ["1424FrostMite"] = (1000,-1,"Fire",new string[] {}),
            ["94afrostooze"] = (17,-450,"Fire",new string[] {}),
            ["20afrostspider"] = (60,-775,"Fire",new string[] {}),
            ["55afrosttroll"] = (156,-4000,"Fire",new string[] {}),
            ["1286agallusaurus"] = (900,-8100,"Fire",new string[] {}),
            ["248agaman"] = (160,-2000,"Fire",new string[] {}),
            ["666aGargoyleMale"] = (1200,-12000,"Physical",new string[] {}),
            ["667aGargoyleMale"] = (1200,-12000,"Physical",new string[] {}),
            ["4agargoyle"] = (105,-3500,"Energy",new string[] {}),
            ["755GargoyleDestroyer"] = (485,-10000,"Cold",new string[] {}),
            ["754GargoyleEnforcer"] = (485,-5000,"Energy",new string[] {}),
            ["755AbyssGuardian"] = (485,-10000,"Cold",new string[] {}),
            ["4agargoyleshade"] = (64,-4000,"Energy",new string[] {}),
            ["22agazer"] = (75,-3500,"Poison",new string[] {}),
            ["778agazerlarva"] = (47,-900,"Fire",new string[] {}),
            ["153aghoul"] = (60,-2500,"Fire",new string[] {"Undead"}),
            ["157agiantblackwidow"] = (60,-3500,"Fire",new string[] {"Arachnid","Spider"}),
            ["89agianticeworm"] = (147,-4500,"Fire",new string[] {}),
            ["215agiantrat"] = (39,-300,"Cold",new string[] {}),
            ["21agiantserpent"] = (129,-2500,"Fire",new string[] {"Reptile","Snake"}),
            ["28agiantspider"] = (60,-600,"Fire",new string[] {"Arachnid","Spider"}),
            ["80agianttoad"] = (60,-750,"Cold",new string[] {}),
            ["1026agiantturkey"] = (25000,-1,"Cold",new string[] {}),
            ["307agibberling"] = (99,-1500,"Poison",new string[] {}),
            ["209agoat"] = (12,0,"Fire",new string[] {}),
            ["166agoldenelemental"] = (153,-3500,"Fire",new string[] {}),
            ["400agolemcontroller"] = (90,-4000,"Poison",new string[] {}),
            ["305agorefiend"] = (111,-1500,"Poison",new string[] {}),
            ["29agorilla"] = (51,-1,"Poison",new string[] {}),
            ["723agraygoblin"] = (194,-1500,"Poison",new string[] {}),
            ["723agraygoblinkeeper"] = (186,-1500,"Energy",new string[] {}),
            ["723agraygoblinmage"] = (151,-1500,"Poison",new string[] {}),
            ["234agreathart"] = (41,0,"Fire",new string[] {}),
            ["12agreaterdragon"] = (2000,-15000,"Cold",new string[] {"Reptile","DragonSlaying"}),
            ["59agreaterdragon"] = (2000,-15000,"Cold",new string[] {"Reptile","DragonSlaying"}),
            ["39agreatermongbat"] = (48,-450,"Fire",new string[] {}),
            ["832agreaterphoenix"] = (240,-10000,"Cold",new string[] {}),
            ["162greaterpoisonelemental"] = (702,-12500,"Fire",new string[] {}),
            ["723agreengoblin"] = (208,-1500,"Energy",new string[] {}),
            ["723agreengoblinalchemist"] = (197,-1500,"Energy",new string[] {}),
            ["723agreengoblinscout"] = (198,-1500,"Energy",new string[] {}),
            ["724agremlin"] = (70,-1,"Poison",new string[] {}),
            ["25agreywolf"] = (48,0,"Fire",new string[] {}),
            ["27agreywolf"] = (48,0,"Fire",new string[] {}),
            ["212agrizzlybear"] = (93,0,"Fire",new string[] {}),
            ["270agrubber"] = (200,-1,"Physical",new string[] {}),
            ["30aharpy"] = (72,-2500,"Fire",new string[] {}),
            ["31aheadlessone"] = (30,-450,"Fire",new string[] {}),
            ["201ahellcat"] = (67,-1000,"Cold",new string[] {}),
            ["98ahellhound"] = (300,-3400,"Physical",new string[] {}),
            ["715ahighplainsboura"] = (618,-5000,"Cold",new string[] {}),
            ["237ahind"] = (29,0,"Fire",new string[] {}),
            ["776ahordeminion"] = (24,-500,"Cold",new string[] {}),
            ["265ahydra"] = (1500,-22000,"Cold",new string[] {}),
            ["161aniceelemental"] = (111,-4000,"Fire",new string[] {}),
            ["43anicefiend"] = (243,-18000,"Fire",new string[] {}),
            ["98anicehound"] = (125,-3400,"Fire",new string[] {}),
            ["89agianticeserpent"] = (147,-3500,"Fire",new string[] {"Reptile","Snake"}),
            ["52anicesnake"] = (77,-900,"Fire",new string[] {}),
            ["74animp"] = (70,-2500,"Cold",new string[] {}),
            ["306animpaler"] = (5000,-24000,"Fire",new string[] {}),
            ["159aninfernus"] = (243,-10000,"Cold",new string[] {}),
            ["259aninterredgrizzle"] = (1500,-3700,"Fire",new string[] {}),
            ["714anironbeetle"] = (830,-15000,"Fire",new string[] {}),
            ["205ajackrabbit"] = (9,0,"Fire",new string[] {}),
            ["768ablackthornjuggernaut"] = (240,-12000,"Energy",new string[] {}),
            ["766ajukalord"] = (300,-15000,"Poison",new string[] {}),
            ["765ajukamage"] = (180,-15000,"Poison",new string[] {}),
            ["764ajukawarrior"] = (210,-10000,"Poison",new string[] {}),
            ["240akappa"] = (180,-1700,"Energy",new string[] {}),
            ["196akazekemono"] = (330,-8000,"Fire",new string[] {}),
            ["726akepetch"] = (400,-6000,"Fire",new string[] {}),
            ["726akepetchambusher"] = (544,-2500,"Cold",new string[] {}),
            ["400ZealotofKhaldun"] = (480,-10000,"Fire",new string[] {}),
            ["77akraken"] = (468,-11000,"Energy",new string[] {}),
            ["252aladyofthesnow"] = (625,-15200,"Fire",new string[] {}),
            ["720alavaelemental"] = (290,-1,"Fire",new string[] {}),
            ["206alavalizard"] = (90,-3000,"Cold",new string[] {}),
            ["90alavaserpent"] = (249,-4500,"Cold",new string[] {"Reptile","Snake"}),
            ["52alavasnake"] = (32,-600,"Cold",new string[] {}),
            ["739aleatherwolf"] = (329,-4500,"Fire",new string[] {}),
            ["24alich"] = (120,-8000,"Fire",new string[] {"Undead"}),
            ["79alichlord"] = (303,-18000,"Fire",new string[] {"Undead"}),
            ["303alifestealer"] = (4650,-9500,"Cold",new string[] {}),
            ["1426Lion"] = (370,-11000,"Energy",new string[] {}),
            ["35alizardman"] = (72,-1500,"Energy",new string[] {}),
            ["36alizardman"] = (72,-1500,"Energy",new string[] {}),
            ["220allama"] = (27,0,"Fire",new string[] {}),
            ["715alowlandboura"] = (553,-3500,"Cold",new string[] {}),
            ["266adryad"] = (321,5000,"Fire",new string[] {}),
            ["721amaddeninghorror"] = (660,-23000,"Fire",new string[] {}),
            ["273amantraeffervescence"] = (250,-6500,"Fire",new string[] {}),
            ["773ameercaptain"] = (66,5000,"Fire",new string[] {}),
            ["772ameereternal"] = (303,18000,"Fire",new string[] {}),
            ["770ameermage"] = (120,8000,"Fire",new string[] {}),
            ["771ameerwarrior"] = (60,5000,"Fire",new string[] {}),
            ["729amimic"] = (543,-1,"Cold",new string[] {}),
            ["9aminionofscelestus"] = (30000,-12500,"Fire",new string[] {}),
            ["263aminotaur"] = (340,-5000,"Fire",new string[] {}),
            ["280aminotaurcaptain"] = (440,-7000,"Fire",new string[] {}),
            ["281aminotaurscout"] = (383,-5000,"Fire",new string[] {}),
            ["785amoloch"] = (200,-7500,"Poison",new string[] {}),
            ["39amongbat"] = (6,-150,"Fire",new string[] {}),
            ["319amoundofmaggots"] = (85,-1000,"Fire",new string[] {}),
            ["88amountaingoat"] = (33,-1,"Fire",new string[] {}),
            ["154amummy"] = (222,-4000,"Fire",new string[] {"Undead"}),
            ["1402amyrmidexdrone"] = (597,-2500,"Physical",new string[] {}),
            ["1293amyrmidexlarvae"] = (588,-2500,"Fire",new string[] {}),
            ["1403amyrmidexwarrior"] = (3000,-8000,"Physical",new string[] {}),
            ["1289anajasaurus"] = (854,-17000,"Energy",new string[] {}),
            ["1anogre"] = (117,-3000,"Fire",new string[] {"Repond"}),
            ["83anogrelord"] = (552,-15000,"Fire",new string[] {"Repond"}),
            ["241anoni"] = (530,-15000,"Cold",new string[] {}),
            ["85OphidianArchmage"] = (183,-11500,"Fire",new string[] {}),
            ["86OphidianKnight"] = (342,-10000,"Fire",new string[] {}),
            ["85OphidianMage"] = (123,-4000,"Physical",new string[] {}),
            ["87anophidianmatriarch"] = (303,-16000,"Fire",new string[] {"Reptile","Ophidian"}),
            ["86OphidianWarrior"] = (155,-4500,"Fire",new string[] {"Reptile","Ophidian"}),
            ["17anorc"] = (72,-1500,"Cold",new string[] {}),
            ["182anorcbomber"] = (123,-2500,"Cold",new string[] {}),
            ["189anorcbrute"] = (552,-15000,"Cold",new string[] {}),
            ["7anorc"] = (87,-2500,"Poison",new string[] {}),
            ["7anorcchopper"] = (139,-4500,"Cold",new string[] {}),
            ["181anorcscout"] = (72,-1500,"Cold",new string[] {}),
            ["138anorcishlord"] = (123,-2500,"Cold",new string[] {}),
            ["140anorcishmage"] = (90,-3000,"Cold",new string[] {}),
            ["58Ortanord"] = (100,-8000,"Physical",new string[] {}),
            ["1425OsseinRam"] = (550,-1,"Fire",new string[] {}),
            ["291apackhorse"] = (80,200,"Fire",new string[] {}),
            ["292apackllama"] = (50,200,"Fire",new string[] {}),
            ["214apanther"] = (51,0,"Energy",new string[] {}),
            ["309apatchworkskeleton"] = (72,-500,"Energy",new string[] {}),
            ["154apestilentbandage"] = (445,-20000,"Fire",new string[] {}),
            ["832aphoenix"] = (383,-1,"Cold",new string[] {}),
            ["203apig"] = (12,0,"Fire",new string[] {}),
            ["43apitfiend"] = (243,-18000,"Fire",new string[] {}),
            ["128apixie"] = (18,7000,"Fire",new string[] {"Fey"}),
            ["775aplaguebeast"] = (404,-13000,"Cold",new string[] {}),
            ["775aplaguebeastlord"] = (1800,-2000,"Cold",new string[] {}),
            ["215aClanRibbonPlagueRat"] = (92,-300,"Poison",new string[] {}),
            ["162apoisonelemental"] = (309,-12500,"Fire",new string[] {}),
            ["213apolarbear"] = (84,-1,"Fire",new string[] {}),
            ["127apredatorhellcat"] = (131,-2500,"Cold",new string[] {}),
            ["401AProtector"] = (450,-10000,"Fire",new string[] {}),
            ["722aputridundeadgargoyle"] = (665,-3500,"Fire",new string[] {"Undead"}),
            ["722anputridundeadguardian"] = (553,-3000,"Fire",new string[] {}),
            ["789aquagmire"] = (105,-1500,"Fire",new string[] {}),
            ["205arabbit"] = (6,0,"Fire",new string[] {}),
            ["212araginggrizzlybear"] = (930,10000,"Fire",new string[] {}),
            ["199aRai-Ju"] = (280,-8000,"Cold",new string[] {}),
            ["238arat"] = (6,-150,"Fire",new string[] {}),
            ["42aratman"] = (72,-1500,"Fire",new string[] {"Repond"}),
            ["142aratman"] = (108,-6500,"Fire",new string[] {"Repond"}),
            ["143aratman"] = (108,-7500,"Fire",new string[] {"Repond"}),
            ["314aravager"] = (175,-3500,"Energy",new string[] {}),
            ["47areaper"] = (129,-3500,"Cold",new string[] {}),
            ["783aredsoleninfiltrator"] = (162,-6500,"Cold",new string[] {}),
            ["782aredsoleninfiltrator"] = (107,-3000,"Cold",new string[] {}),
            ["783aredsolenqueen"] = (162,-4500,"Cold",new string[] {}),
            ["782aredsolenwarrior"] = (107,-3000,"Cold",new string[] {}),
            ["781aredsolenworker"] = (72,-1500,"Cold",new string[] {}),
            ["970restlesssoul"] = (24,-500,"Fire",new string[] {}),
            ["251aRevenantLion"] = (280,-4000,"Fire",new string[] {}),
            ["155arottingcorpse"] = (1200,-6000,"Fire",new string[] {"Undead"}),
            ["732arotworm"] = (250,-500,"Cold",new string[] {}),
            ["715aruddyboura"] = (509,-2500,"Cold",new string[] {}),
            ["244arunebeetle"] = (360,-15000,"Fire",new string[] {}),
            ["1416sabre-toothedtiger"] = (423,-11000,"Fire",new string[] {}),
            ["790asandvortex"] = (62,-4500,"Fire",new string[] {}),
            ["271asatyr"] = (400,-1,"Fire",new string[] {"Fey"}),
            ["1291asaurosaurus"] = (1468,-11000,"Poison",new string[] {}),
            ["184asavage"] = (107,-1000,"Physical",new string[] {}),
            ["183asavage"] = (107,-1000,"Physical",new string[] {}),
            ["185asavagerider"] = (135,-1000,"Physical",new string[] {}),
            ["186asavageshaman"] = (122,-1000,"Fire",new string[] {}),
            ["48ascorpion"] = (63,-2000,"Fire",new string[] {}),
            ["150aseaserpent"] = (127,-6000,"Energy",new string[] {"Reptile","Snake"}),
            ["157aSentinelspider"] = (265,-775,"Fire",new string[] {}),
            ["103aserpentinedragon"] = (480,15000,"Fire",new string[] {"Reptile","DragonSlaying"}),
            ["238asewerrat"] = (6,-300,"Fire",new string[] {}),
            ["26ashade"] = (60,-4000,"Fire",new string[] {"Undead"}),
            ["740ashadowdweller"] = (120,-8000,"Fire",new string[] {}),
            ["111ashadowironelemental"] = (153,-4500,"Poison",new string[] {}),
            ["165ashadowwisp"] = (24,-1,"Cold",new string[] {}),
            ["106ashadowwyrm"] = (599,-22500,"Poison",new string[] {}),
            ["207asheep"] = (12,0,"Fire",new string[] {}),
            ["92asilverserpent"] = (216,-7000,"Fire",new string[] {"Reptile","Snake"}),
            ["29asilverbackgorilla"] = (588,-5000,"Fire",new string[] {}),
            ["104askeletaldragon"] = (599,-22500,"Fire",new string[] {"Reptile","DragonSlaying","Undead"}),
            ["104askeletaldrake"] = (400,-15000,"Fire",new string[] {}),
            ["147askeletalknight"] = (150,-3000,"Fire",new string[] {"Undead"}),
            ["309askeletallich"] = (1200,-6000,"Fire",new string[] {"Undead"}),
            ["148askeletalmage"] = (60,-3000,"Fire",new string[] {"Undead"}),
            ["50askeleton"] = (48,-450,"Fire",new string[] {"Undead"}),
            ["56askeleton"] = (48,-450,"Fire",new string[] {"Undead"}),
            ["302askitteringhopper"] = (45,-1,"Fire",new string[] {}),
            ["733askree"] = (300,-1,"Cold",new string[] {}),
            ["51aslime"] = (19,-300,"Fire",new string[] {}),
            ["734aslith"] = (85,-1,"Cold",new string[] {}),
            ["52asnake"] = (19,-300,"Fire",new string[] {}),
            ["163asnowelemental"] = (213,-5000,"Fire",new string[] {}),
            ["64asnowleopard"] = (48,0,"Fire",new string[] {}),
            ["65asnowleopard"] = (48,0,"Fire",new string[] {}),
            ["637spectralarmour"] = (201,-7000,"Fire",new string[] {}),
            ["26aspectre"] = (60,-4000,"Fire",new string[] {"Undead"}),
            ["26aspectralspellbinder"] = (50,-2500,"Fire",new string[] {}),
            ["278asquirrel"] = (50,0,"Fire",new string[] {}),
            ["67astonegargoyle"] = (165,-4000,"Cold",new string[] {}),
            ["73astoneharpy"] = (192,-4500,"Cold",new string[] {}),
            ["86StoneMonster"] = (155,-8000,"Fire",new string[] {}),
            ["722StoneMonster"] = (155,-8000,"Fire",new string[] {}),
            ["59StoneMonster"] = (155,-8000,"Fire",new string[] {}),
            ["85StoneMonster"] = (155,-8000,"Fire",new string[] {}),
            ["310StoneMonster"] = (155,-8000,"Fire",new string[] {}),
            ["83StoneMonster"] = (155,-8000,"Fire",new string[] {}),
            ["734astoneslith"] = (166,-1,"Cold",new string[] {}),
            ["1422StygianDrake"] = (510,-5500,"Cold",new string[] {}),
            ["149asuccubus"] = (353,-24000,"Cold",new string[] {}),
            ["66aswamptentacle"] = (72,-3000,"Fire",new string[] {}),
            ["8atanglingroot"] = (246,-3000,"Fire",new string[] {}),
            ["152aterathanavenger"] = (372,-15000,"Fire",new string[] {}),
            ["71aterathandrone"] = (39,-2000,"Fire",new string[] {}),
            ["72aterathanmatriarch"] = (243,-10000,"Fire",new string[] {}),
            ["70aterathanwarrior"] = (129,-4000,"Fire",new string[] {}),
            ["225atimberwolf"] = (48,-1,"Fire",new string[] {}),
            ["76atitan"] = (351,-11500,"Cold",new string[] {}),
            ["262TormentedMinotaur"] = (4200,-20000,"Cold",new string[] {}),
            ["734atoxicslith"] = (215,-1,"Fire",new string[] {}),
            ["737atrapdoorspider"] = (144,-1,"Physical",new string[] {}),
            ["301atreefellow"] = (132,1500,"Fire",new string[] {}),
            ["301aTreefellowGuardian"] = (900,1500,"Fire",new string[] {}),
            ["1415Triceratops"] = (1200,-1,"Poison",new string[] {}),
            ["267atroglodyte"] = (340,-5000,"Fire",new string[] {}),
            ["53atroll"] = (123,-3500,"Poison",new string[] {"Repond"}),
            ["54atroll"] = (123,-3500,"Poison",new string[] {"Repond"}),
            ["250atsukiwolf"] = (450,-8500,"Physical",new string[] {}),
            ["722anUndeadGargoyle"] = (300,-3500,"Fire",new string[] {"Undead"}),
            ["722anundeadguardian"] = (138,-1,"Fire",new string[] {}),
            ["155anunfrozenmummy"] = (1500,-25000,"Fire",new string[] {}),
            ["112avaloriteelemental"] = (153,-3500,"Energy",new string[] {}),
            ["317avampirebat"] = (66,-1000,"Fire",new string[] {}),
            ["113averiteelemental"] = (153,-3500,"Fire",new string[] {}),
            ["775Viscera"] = (230,-2000,"Fire",new string[] {}),
            ["205avorpalbunny"] = (2000,-1,"Physical",new string[] {}),
            ["310awailingbanshee"] = (90,-1500,"Fire",new string[] {}),
            ["221awalrus"] = (17,0,"Fire",new string[] {}),
            ["316awandererofthevoid"] = (400,-20000,"Fire",new string[] {}),
            ["16awaterelemental"] = (93,-4500,"Energy",new string[] {}),
            ["8awhippingvine"] = (200,-1000,"Fire",new string[] {}),
            ["34awhitewolf"] = (48,0,"Fire",new string[] {}),
            ["37awhitewolf"] = (48,0,"Fire",new string[] {}),
            ["180awhitewyrm"] = (456,-18000,"Fire",new string[] {"Reptile","DragonSlaying"}),
            ["49awhitewyrm"] = (456,-18000,"Fire",new string[] {"Reptile","DragonSlaying"}),
            ["252aWight"] = (250,-1500,"Fire",new string[] {"Undead"}),
            ["58awisp"] = (135,-1,"Poison",new string[] {}),
            ["736aWolfspider"] = (160,-1,"Fire",new string[] {}),
            ["26awraith"] = (60,-4000,"Fire",new string[] {"Undead"}),
            ["62awyvern"] = (141,-4000,"Cold",new string[] {"Reptile","DragonSlaying"}),
            ["249ayamandon"] = (1800,-22000,"Cold",new string[] {}),
            ["255ayomotsuelder"] = (900,-12000,"Energy",new string[] {}),
            ["253ayomotsupriest"] = (530,-9000,"Energy",new string[] {}),
            ["245ayomotsuwarrior"] = (530,-4200,"Energy",new string[] {}),
            ["3azombie"] = (42,-600,"Fire",new string[] {"Undead"}),
            ["400Barracoonthepiper"] = (12000,-22500,"Physical",new string[] {"Repond"}),
            ["173Mephitis"] = (12000,-22500,"Fire",new string[] {"Arachnid"}),
            ["172Rikktor"] = (15000,-22500,"Cold",new string[] {"Reptile"}),
            ["174Semidar"] = (10000,-24000,"Cold",new string[] {"Abyss"}),
            ["401Neirathenecromancer"] = (4800,-22500,"Energy",new string[] {"Undead"}),
            ["175LordOaks"] = (12000,22500,"Fire",new string[] {"Fey"}),
            ["249Seradotheawakened"] = (9000,-22500,"Physical",new string[] {}),
            ["146TheHarrower"] = (550,-22500,"Physical",new string[] {}),
            ["780TheTrueHarrower"] = (550,-22500,"Physical",new string[] {}),
            ["257aDreadHorn"] = (50000,-32000,"Physical",new string[] {"Fey"}),
            ["258LadyMelisande"] = (100000,-25000,"Physical",new string[] {"Fey"}),
            ["256achiefparoxysmus"] = (50000,-25000,"Fire",new string[] {}),
            ["259amonstrousinterredgrizzle"] = (50000,-24000,"Poison",new string[] {}),
            ["264Travesty"] = (35000,-30000,"Physical",new string[] {}),
            ["741TheSlasherofVeils"] = (65000,-35000,"Physical",new string[] {}),
            ["826StygianDragon"] = (30000,-15000,"Cold",new string[] {"Reptile","DragonSlaying"}),
            ["197acrimsondragon"] = (25000,-20000,"Cold",new string[] {"Reptile","DragonSlaying"}),
            ["713AbyssalInfernal"] = (30000,-28000,"Poison",new string[] {}),
            ["735NavreyNight-Eyes"] = (35000,-24000,"Fire",new string[] {"Arachnid","Spider"}),
            ["830PrimevalLich"] = (30000,-28000,"Energy",new string[] {"Undead"}),
            ["76CorgultheSoulbinder"] = (65000,-25000,"Physical",new string[] {}),
        };

        static string SafeName {
            get {
                var name = new string(Player.Name.Select(c => char.IsLetterOrDigit(c) || c=='-' || c=='_' ? c : '_').ToArray()).Trim('_');
                return name.Length==0 ? "character" : name;
            }
        }
        sealed class Settings
        {
            readonly string file, legacy;
            public JObject Data;
            public HashSet<int> Ignore;
            public int this[string key] { get => (int?)Data[key] ?? 0; set => Data[key]=value; }
            public bool On(string key) => this[key]==1;
            public Settings(string dir,int serial)
            {
                file=Path.Combine(dir,"mage_settings_"+SafeName+"_"+serial.ToString("X8")+".json");
                legacy=Path.Combine(dir,"mage_settings.json");
            }
            public void Load()
            {
                var next=Defaults();
                string path=File.Exists(file) ? file : legacy;
                if (File.Exists(path)) next.Merge(JObject.Parse(File.ReadAllText(path)));
                var ids=JArray.Parse(next["mage_ignored_serials"].ToString());
                Ignore=new HashSet<int>(ids.Values<int>());
                Data=next;
                if (!followups.Contains((string)Data["combo_followup"])) Data["combo_followup"]=followups[0];
                foreach (var o in Options.Where(o=>o.Step>0 && o.Key!="combo_followup"))
                    this[o.Key]=Math.Max(o.Min,Math.Min(o.Max,this[o.Key]));
            }
            public void Save()
            {
                Data["mage_ignored_serials"]=new JArray(Ignore.OrderBy(i=>i)).ToString(Formatting.None);
                string temp=file+".tmp";
                File.WriteAllText(temp,Data.ToString(Formatting.Indented));
                if (File.Exists(file)) File.Replace(temp,file,null);
                else File.Move(temp,file);
            }
        }
        void Reload()
        {
            cfg.Load();
            active=cfg.On("activeattack");
            if (!active) CancelHostile();
            Misc.SetSharedValue("activeattack",active ? 1 : 0);
            CheckSkills();
            ui?.SyncProfile();
            until.Remove("scan");
        }
        void CheckSkills()
        {
            unavailable.Clear();
            foreach (var o in Options) if (!o.Available()) unavailable.Add(o.Key);
        }
        void SetActive(bool enabled)
        {
            active=enabled;
            cfg["activeattack"]=active ? 1 : 0;
            Misc.SetSharedValue("activeattack",cfg["activeattack"]);
            if (!active) { ClearTiles(); Publish(0,false); CancelHostile(); }
            cfg.Save();
        }
        Task<int> selection;
        string selecting;
        void Prompt(string kind)
        {
            if (!CursorFree || Busy("cast")) { Say("Cursor busy. Try again.",33); return; }
            selecting=kind;
            Misc.SetSharedValue("attack_gump_targeting",1);
            selection=Task.Run(()=>new Target().PromptTarget(kind=="bag" ? "Select loot bag" : "Select mobile"));
        }
        void PollSelection()
        {
            if (selection==null || !selection.IsCompleted) return;
            var done=selection; selection=null;
            Misc.SetSharedValue("attack_gump_targeting",0);
            int id=done.Result;
            if (id<=0) return;
            if (selecting=="bag")
            {
                var item=Items.FindBySerial(id);
                if (!InPack(item) || !item.IsContainer) { Say("Choose a bag in your backpack.",33); return; }
                cfg["lootbag_serial"]=id; cfg["use_move_artis"]=1;
            }
            else
            {
                if (selecting=="UnignoreTarget") cfg.Ignore.Remove(id);
                else if (Live(Mobiles.FindBySerial(id))) cfg.Ignore.Add(id);
                else return;
                CancelHostile();
            }
            cfg.Save(); ui.Redraw(); Say("Selection saved");
        }
        static readonly string[] followups={"energybolt","flamestrike","mindblast","lightning"};
        static readonly string[] elements={"Air","Earth","Fire","Water"};

        Settings cfg;
        GumpManager ui;
        bool active;
        readonly Stopwatch clock = Stopwatch.StartNew();
        long Now => clock.ElapsedMilliseconds;
        readonly Dictionary<string,long> until = new();
        bool Busy(string key) => until.TryGetValue(key, out long end) && Now < end;
        void Delay(string key, int ms)
        {
            until[key] = Now + ms;
            if (key == "cast") Timer.Create("spells", Math.Max(1,ms));
        }
        bool Due(string key, int ms)
        {
            if (Busy(key)) return false;
            Delay(key, ms);
            return true;
        }
        static double Skill(string name) => Player.GetSkillValue(name);
        HashSet<string> buffs = new(StringComparer.OrdinalIgnoreCase);
        bool Buff(string name) => buffs.Contains(name);
        static void Say(string text, int hue = 68) => Player.HeadMessage(hue, text);
        void Log(string text) { if (cfg.On("use_messages")) Say(text); }
        readonly HashSet<string> unavailable = new();
        bool Use(string key) => cfg.On("use_" + key) && !unavailable.Contains("use_" + key);
        static int Pack => Player.Backpack.Serial;
        static bool Live(Mobile m) => m != null && !m.Deleted && !m.IsGhost;
        static int Dist(Mobile m) => Player.DistanceTo(m);
        bool Oath => Buff("Bload Oath (curse)") || Buff("Blood Oath (curse)");
        static bool InPack(Item item) => item != null && !item.Deleted && item.Serial != Pack &&
            (item.Container == Pack || item.RootContainer == Pack || IsNested(item, Pack));
        static bool IsNested(Item item, int parent)
        {
            for (int i = 0; i < 32 && item != null && item.Container > 0 && item.Container != Player.Serial; i++)
            {
                if (item.Container == parent) return true;
                item = Items.FindBySerial(item.Container);
            }
            return false;
        }
        static Item Find(int id, int hue = -1) => Items.FindByID(id,hue,Pack,-1,false);
        static Item Layer(string name) => Player.GetItemOnLayer(name);

        static string SettingsFolder(int serial, [System.Runtime.CompilerServices.CallerFilePath] string source = "")
        {
            string root = Misc.ScriptDirectory();
            string folder = Path.GetDirectoryName(source);
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) return root;
            string name = "mage_settings_" + SafeName + "_" + serial.ToString("X8") + ".json";
            return File.Exists(Path.Combine(folder,name)) || !File.Exists(Path.Combine(root,name)) ? folder : root;
        }

        public void Run()
        {
            int serial = Player.Serial;
            cfg = new Settings(SettingsFolder(serial),serial);
            Reload();
            buffs.UnionWith(Player.Buffs);
            string instance=Guid.NewGuid().ToString();
            Misc.SetSharedValue("mw_attack_instance_token",instance);
            ui = new GumpManager(this);
            Say("Ultimate Mage " + Version + " by Mike|Walker");
            Misc.SetSharedValue("activeattack", active ? 1 : 0);
            Misc.SetSharedValue("attack_gump_targeting", 0);
            Misc.SetSharedValue("attack_cursor_owner", "");
            journalTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
            try
            {
                ui.Draw();
                int errors = 0;
                while (Player.Serial == serial && Equals(Misc.ReadSharedValue("mw_attack_instance_token"),instance))
                {
                    try
                    {
                        ui.Poll();

                        PollSelection();
                        if (!Player.IsGhost && Player.Backpack != null) Tick();
                        else { ClearTiles(); CancelHostile(); Publish(0, false); }
                        errors = 0;
                    }
                    catch (Exception ex)
                    {
                        if (++errors == 1) Say("Mage: " + ex.Message, 33);
                        if (errors >= 10) throw;
                    }
                    Misc.Pause(100);
                }
            }
            finally
            {
                ClearTiles();
                if (aim!=null && Target.HasTarget() && !Timer.Check("attack_external_target_busy")) Target.Cancel();
                if (Equals(Misc.ReadSharedValue("mw_attack_instance_token"),instance))
                {
                    Publish(0, false);
                    Misc.SetSharedValue("activeattack", 0);
                    Misc.SetSharedValue("attack_gump_targeting", 0);
                    Misc.SetSharedValue("attack_cursor_owner", "");
                    Gumps.CloseGump(GumpManager.Id);
                }
            }
        }

        void Publish(int id, bool combat)
        {
            Timer.Create("attack_combat_busy", combat ? 1500 : 1);
            Misc.SetSharedValue("attack_selected_target", id);
            Timer.Create("attack_selected_target", id != 0 ? 2000 : 1);
        }



        // One reply at a time. Never wait for a GUMP or rebuild it while a user types.
        sealed class GumpManager
        {
            public const uint Id = 947567;
            readonly Mage engine;
            Settings S => engine.cfg;
            sealed class Theme
            {
                public readonly string Name, Detail;
                public readonly int Frame, Accent, Ink, On, Rule, Icon;
                public Theme(string name, string detail, int frame, int accent, int ink, int on, int rule, int icon)
                {
                    Name = name; Detail = detail; Frame = frame; Accent = accent;
                    Ink = ink; On = on; Rule = rule; Icon = icon;
                }
            }
            // Standard UO artwork. No client theme files or custom art required.
            static readonly Theme[] themes = {
                new("Moonforge", "Obsidian, ice and silver", 30546, 88, 1153, 68, 30547, 0x0EFA),
                new("Dragonfire", "Iron, amber and ember", 5054, 53, 1153, 43, 5058, 0x2253),
                new("Verdant Oath", "Stone, jade and gold", 9270, 68, 1153, 53, 9274, 0x2D50),
                new("Astral Veil", "Slate, orchid and frost", 2620, 1165, 1153, 88, 2624, 0x2D9D)
            };
            static readonly string[] tabs = { "Main", "Heal", "Spells", "Summon", "Skills", "Slayer", "Themes" };
            Theme theme;
            string tab = "Main";
            bool compact;
            int page;
            GD gd;
            readonly List<Action> actions = new();
            public GumpManager(Mage d)
            {
                engine = d;
                SyncProfile();
            }
            public void SyncProfile()
            {
                theme = themes.FirstOrDefault(t => t.Name == (string)S.Data["mage_theme"]) ?? themes[0];
                compact = (bool?)S.Data["mage_compact"] ?? false;
            }
            void Label(int x, int y, string text, int hue = -1) =>
                Gumps.AddLabel(ref gd, x, y, hue < 0 ? theme.Ink : hue, text);
            void Button(int x, int y, string text, Action action, int hue = -1, string tip = "")
            {
                actions.Add(action);
                Gumps.AddButton(ref gd, x, y + 2, 9762, 9763, actions.Count, 1, 0);
                if (tip.Length > 0) Gumps.AddTooltip(ref gd, tip);
                Label(x + 18, y, text, hue);
                if (tip.Length > 0) Gumps.AddTooltip(ref gd, tip);
            }
            void Rule(int y) => Gumps.AddImageTiled(ref gd, 13, y, 468, 2, theme.Rule);
            void Resize()
            {
                compact = !compact;
                S.Data["mage_compact"] = compact;
                S.Save();
            }
            public void Redraw() { Gumps.CloseGump(Id); Draw(); }
            public void Poll()
            {
                if (gd == null) { Draw(); return; }
                if (!gd.hasResponse) return;
                int id = gd.buttonid;
                try
                {
                    if (id > 0 && id <= actions.Count) actions[id-1]();
                    else if (!compact) Resize();
                }
                finally { Draw(); }
            }
            public void Draw()
            {
                actions.Clear();
                gd = Gumps.CreateGump(true,true,true,false);
                Gumps.AddPage(ref gd,0);
                int height = tab == "Themes" ? 350 : 494;
                Gumps.AddBackground(ref gd,0,0,compact ? 224 : 494,compact ? 48 : height,theme.Frame);
                Gumps.AddAlphaRegion(ref gd,8,8,compact ? 208 : 478,compact ? 32 : height - 16);
                Label(15,13,compact ? "Mage" : "Mage  /  Mike|Walker",theme.Accent);
                Button(compact ? 76 : 183,13,engine.active ? "Attack ON" : "Attack OFF",
                       () => engine.SetActive(!engine.active),engine.active ? theme.On : 33,"Toggle automatic attacks");
                Button(compact ? 176 : 380,13,compact ? "+" : "Minimize",Resize,theme.Accent,
                       compact ? "Restore full controls" : "Keep combat running in compact mode");
                if (!compact)
                {
                    Rule(38);
                    int x = 13;
                    foreach (string t in tabs)
                    {
                        Button(x,46,t,() => { tab = t; page = 0; },
                            t == tab ? theme.Accent : theme.Ink);
                        x += t == "Summon" ? 84 : t == "Spells" ? 70 : 63;
                    }
                    Rule(71);
                    if (tab == "Themes") Themes();
                    else if (tab == "Slayer") Slayers();
                    else Controls();
                }
                gd.gumpId = Id; gd.serial = (uint)Player.Serial;
                gd.x = 100; gd.y = 100;
                Gumps.SendGump(gd,100,100);
            }
            void Themes()
            {
                Label(16,80,"Choose a theme for this character",theme.Accent);
                int y = 110;
                foreach (var t in themes)
                {
                    Gumps.AddBackground(ref gd,16,y,360,53,t.Frame);
                    Gumps.AddAlphaRegion(ref gd,22,y+6,348,41);
                    Gumps.AddItem(ref gd,28,y+6,t.Icon);
                    Button(78,y+7,t.Name,() => { theme = t; S.Data["mage_theme"] = t.Name; S.Save(); },t.Accent);
                    Label(96,y+25,t.Detail,t.Ink);
                    Label(288,y+16,t == theme ? "Active" : "Select",t.On);
                    y += 55;
                }
            }

            static readonly string[] groups={"012","3","4567","8B","9AC"};
            readonly HashSet<string> folded=new();
            void Click(Option o)
            {
                if (o.Key=="")
                {
                    if (o.Label=="LoadSettings") { engine.Reload(); Say("Profile loaded"); return; }
                    if (o.Label=="SaveSettings") Say("Profile saved");
                    else if (Presets[o.Label.ToLowerInvariant()] is JObject preset) S.Data.Merge(preset);
                    else { engine.Prompt(o.Label); return; }
                }
                else if (o.Key=="use_move_artis" && !S.On(o.Key)) { engine.Prompt("bag"); return; }
                else if (o.Key=="combo_followup")
                    S.Data[o.Key]=followups[(Array.IndexOf(followups,(string)S.Data[o.Key])+1)%followups.Length];
                else S[o.Key]=S.On(o.Key) ? 0 : 1;
                engine.until.Remove("scan");
                S.Save();
            }
            void Control(Option o,int x,int y)
            {
                string k=o.Key;
                if (k=="combo_followup")
                    Button(x,y,"Combo: "+(string)S.Data[k],()=>Click(o),theme.Accent,o.Tip);
                else if (o.Step==0)
                    Button(x,y,o.Label,()=>Click(o),k=="" ? 53 : S.On(k) ? theme.On : theme.Ink,o.Tip);
                else
                {
                    string value=k=="elemental_type" ? elements[S[k]] : k=="pet_heal_option" ?
                        new[]{"","Ext","Mag","Myst","Ext+M"}[S[k]] : S[k].ToString();
                    Label(x,y,o.Label); Gumps.AddTooltip(ref gd,o.Tip);
                    Label(x+223,y,value,theme.Accent);
                    Button(x+325,y,"-",()=>{ S[k]=Math.Max(o.Min,S[k]-o.Step); S.Save(); });
                    Button(x+397,y,"+",()=>{ S[k]=Math.Min(o.Max,S[k]+o.Step); S.Save(); });
                }
            }
            void Footer(int count)
            {
                Rule(449);
                Button(16,458,"Save",()=>{S.Save(); Say("Profile saved");},53);
                Button(100,458,"Load",()=>{engine.Reload(); Say("Profile loaded");},53);
                if (page>0) Button(190,458,"Prev",()=>page--);
                Label(263,458,(page+1)+"/"+count,theme.Accent);
                if (page+1<count) Button(305,458,"Next",()=>page++);
                Label(399,458,Version);
            }
            void Controls()
            {
                var lines=new List<Action<int>>();
                string visible=groups[Array.IndexOf(tabs,tab)];
                foreach (var group in Options.Where(o=>visible.Contains(o.Group[0]) && !engine.unavailable.Contains(o.Key)).GroupBy(o=>o.Group))
                {
                    string title=group.Key;
                    bool closed=folded.Contains(title);
                    lines.Add(y=>Button(16,y,(closed ? "[+] " : "[-] ")+title,()=>{
                        if (!folded.Remove(title)) folded.Add(title);
                    },theme.Accent));
                    if (closed) continue;
                    var row=group.ToArray();
                    for (int i=0;i<row.Length;i++)
                    {
                        Option left=row[i],right=null;
                        if (left.Step==0 && i+1<row.Length && row[i+1].Step==0) right=row[++i];
                        lines.Add(y=>{Control(left,18,y); if (right!=null) Control(right,251,y);});
                    }
                    if (title[0]=='B') lines.Add(y=>Label(18,y,"Ext = external Razor bandage agent",theme.Accent));
                }
                int pages=Math.Max(1,(lines.Count+14)/15);
                page=Math.Min(page,pages-1);
                int top=80;
                foreach (var draw in lines.Skip(page*15).Take(15)) { draw(top); top+=24; }
                Footer(pages);
            }
            void Slayers()
            {
                engine.ScanBooks();
                Button(16,82,"Auto swap",()=>{S["use_slayer_autoswap"]=S.On("use_slayer_autoswap") ? 0 : 1; S.Save();},
                    S.On("use_slayer_autoswap") ? theme.On : theme.Ink);
                Button(206,82,"Refresh books",engine.ScanBooks,theme.Accent);
                int pages=Math.Max(1,(engine.books.Count+11)/12);
                page=Math.Min(page,pages-1);
                int y=116;
                if (engine.books.Count==0) Label(18,y,"No spellbooks found");
                foreach (var book in engine.books.Skip(page*12).Take(12))
                {
                    string name=book.Tags.Count==0 ? "Neutral" : string.Join(", ",book.Tags);
                    Button(18,y,name+"  "+book.Item.Serial.ToString("X8"),()=>engine.Equip(book.Item),
                        book.Item.Container==Player.Serial ? theme.On : theme.Ink,book.Item.Name ?? "");
                    y+=26;
                }
                Footer(pages);
            }
        }

        // Only one outstanding target request. Poll between ticks so the GUMP stays responsive.
        Action aim;
        long deadline;
        bool offensive;
        string lastSpell="", rollback="";
        int lastTarget, follow, combo, guardAt=-1;
        long inventoryUntil;
        void ReserveInventory(int ms)
        {
            inventoryUntil=Now+ms;
            Timer.Create("attack_inventory_busy",ms);
        }
        bool OtherInventory => Now>=inventoryUntil && Timer.Check("attack_inventory_busy");
        bool CursorFree => selection==null && aim==null && !Target.HasTarget() &&
            !Timer.Check("attack_external_target_busy") && !Busy("cursor");
        int Recovery => Math.Max(250,150+(6-Math.Min(Player.FasterCastRecovery,6))*250);
        int CastTime(int ms,bool weaving=false)
        {
            int fc=Math.Min(Player.FasterCasting,weaving ? 4 : 2)-(Buff("Protection") ? 2 : 0);
            return Math.Max(0,ms-fc*250)+400;
        }
        static int Cost(int mana) => mana*(100-Math.Min(40,Player.LowerManaCost))/100;
        void WaitCursor(string name,Action target,int timeout,bool hostile)
        {
            aim=target; deadline=Now+timeout; offensive=hostile;
            Misc.SetSharedValue("attack_cursor_owner","mage:"+name);
        }
        bool Request(string kind,int id,Action send,int timeout)
        {
            if (!CursorFree) return false;
            send();
            WaitCursor(kind,()=>Target.TargetExecute(id),timeout,kind!="bag");
            return true;
        }
        void ClearCursor()
        {
            aim=null;
            Misc.SetSharedValue("attack_cursor_owner","");
        }
        void CancelHostile()
        {
            follow=combo=0;
            if (!offensive || aim==null) return;
            // A paused spell can still open its cursor after the button reply.
            // Keep the original deadline, but never execute the old target.
            if (Target.HasTarget()) { Fail(); return; }
            offensive=false;
            aim=()=>{ Target.Cancel(); Fail(); };
        }
        void Fail()
        {
            if (aim!=null && Target.HasTarget() && !Timer.Check("attack_external_target_busy")) Target.Cancel();
            ClearCursor();
            if (rollback!="") until.Remove(rollback);
            if (lastSpell=="Nether Blast") follow=0;
            if (lastSpell=="Explosion") combo=0;
            if (lastSpell!="") Delay("retry:"+lastSpell,600);
            cascade=0; guardAt=-1; lastSpell=rollback="";
            Delay("cast",300); ReserveInventory(300);
        }
        void ServiceCursor()
        {
            if (aim==null) return;
            if (Now>=deadline || Timer.Check("attack_external_target_busy")) { Fail(); return; }
            if (offensive && (!active || Oath)) { CancelHostile(); return; }
            if (!Target.HasTarget()) return;
            var fire=aim;
            ClearCursor();
            fire();
            Delay("cursor",150);
            if (lastSpell!="") { Delay("cast",Recovery); ReserveInventory(Recovery); }
        }
        void HandleFeedback(string text)
        {
            bool los=text.Contains("cannot be seen") || text.Contains("can't see") ||
                text.Contains("cannot see") || text.Contains("no line of sight");
            if (aim!=null && text.Contains("instrument") && (text.Contains("what") || text.Contains("which"))) chooseInstrument=true;
            if (lastSpell=="" || (aim==null && !Busy("cast"))) return;
            if (los && lastTarget!=0 && Mobiles.FindBySerial(lastTarget) is Mobile m)
                rejected[lastTarget]=PositionKey(m);
            if (los || text.Contains("disturbed") || text.Contains("fizzle") ||
                text.Contains("already casting") || text.Contains("must wait to perform") ||
                text.Contains("too far away") || text.Contains("location is blocked") ||
                text.Contains("not enough mana") || text.Contains("more reagents")) Fail();
        }
        bool Cast(string school,string name,int mana,int ms,int id=0,int cd=0,bool hostile=false,
                  Action target=null,string timer=null)
        {
            if (!CursorFree || Busy("cast") || Busy("retry:"+name) || Player.Mana<Cost(mana) ||
                Player.Paralized || (hostile && (!active || Oath))) return false;
            string key=timer ?? name;
            if (cd>0 && Busy(key)) return false;
            int duration=CastTime(ms,school=="W" || name=="Mana Shield" || name=="Summon Reaper");
            switch (school)
            {
                case "A": Spells.CastMagery(name); break;
                case "N": Spells.CastNecro(name); break;
                case "Y": Spells.CastMysticism(name); break;
                case "W": Spells.CastSpellweaving(name); break;
                case "J": Spells.CastNinjitsu(name); break;
                case "M": Spells.CastMastery(name); break;
                default: throw new ArgumentException(school);
            }
            lastSpell=name; lastTarget=hostile ? id : 0;
            rollback=cd>0 ? key : "";
            if (cd>0) Delay(key,cd);
            Delay("cast",duration+Recovery);
            ReserveInventory(duration+Recovery);
            if (target!=null || id!=0)
            {
                WaitCursor(name,target ?? (()=> {
                    if (id!=Player.Serial && id<0x40000000 && (!Live(Mobiles.FindBySerial(id)) ||
                        (hostile && !visible.Any(m=>m.Serial==id && Dist(m)<=Range))))
                    { Target.Cancel(); Fail(); return; }
                    Target.TargetExecute(id);
                }),duration+1100,hostile);
            }
            Log(name);
            return true;
        }

        int Range => cfg["attackrange"];
        int HonorRange => Math.Min(10,cfg["honordistance"]);
        static (int Hp,int Karma,string Weak,string[] Slayers) Info(Mobile m)
        {
            string key=m.MobileID+string.Concat((m.Name ?? "").Where(c=>!char.IsWhiteSpace(c)));
            return Monsters.TryGetValue(key,out var data) ? data : (0,-1,"",Array.Empty<string>());
        }
        readonly Dictionary<int,string> rejected=new();
        static string PositionKey(Mobile m) => $"{Player.Position.X},{Player.Position.Y},{Player.Position.Z}/{m.Position.X},{m.Position.Y},{m.Position.Z}";
        List<Mobile> nearby=new(), visible=new();
        int Count => visible.Count(m=>Dist(m)<=8);
        bool Within(int range) => nearby.Any(m=>Live(m) && Dist(m)<=range);
        void Scan()
        {
            int radius=Math.Max(6,Math.Max(Range,Use("honor") ? HonorRange : 0));
            var f=new Mobiles.Filter { Enabled=true, IsGhost=0, IgnorePets=true, Friend=0,
                CheckIgnoreObject=true, RangeMax=radius, Notorieties=new List<byte>{3,4,5,6} };
            if (cfg.On("attack_blues") || cfg.On("attack_blue_changelings")) f.Notorieties.Add(1);
            nearby.Clear();
            bool rare=Use("checkforraremobs") && Due("rare",1500);
            foreach (var m in Mobiles.ApplyFilter(f))
            {
                if (!Live(m) || m.Serial==Player.Serial || cfg.Ignore.Contains(m.Serial) || m.MobileID==0xC9) continue;
                if (rare && (Mobiles.GetPropStringByIndex(m,0)=="Rare" || Mobiles.GetPropStringByIndex(m,1)=="Rare"))
                {
                    Say("Rare "+m.Name+" nearby!",33);
                    if (Use("stopwarwhenrare") && active) { SetActive(false); Player.SetWarMode(false); ui.Redraw(); }
                }
                if (m.Notoriety==6 && ((m.IsHuman && !cfg.On("attack_red_humans")) ||
                    IgnoredNames.Contains(m.Name) || m.Properties.Any(p=>p.ToString().ToLowerInvariant().Contains("healer")))) continue;
                if (!cfg.On("attack_blues") && (m.Notoriety==1 || Info(m).Karma>=0) &&
                    !(m.Notoriety==1 && cfg.On("attack_blue_changelings") && m.Name==Player.Name && Dist(m)<=1)) continue;
                nearby.Add(m);
            }
            visible.Clear();
            if (nearby.Count==0) { rejected.Clear(); return; }
            f.CheckLineOfSight=true;
            var seen=new HashSet<int>(Mobiles.ApplyFilter(f).Select(m=>m.Serial));
            foreach (var m in nearby.OrderBy(Dist))
            {
                if (!seen.Contains(m.Serial)) continue;
                if (rejected.TryGetValue(m.Serial,out string pos) && pos==PositionKey(m)) continue;
                rejected.Remove(m.Serial);
                visible.Add(m);
            }
        }
        readonly List<(Item Item,List<string> Tags)> books=new();
        static readonly List<int> bookIds=new(){0xEFA,0x2253,0x2D50,0x2D9D};
        void ScanBooks()
        {
            books.Clear();
            foreach (var item in Items.FindAllByID(bookIds,-1,Pack,2).Concat(new[]{Layer("RightHand"),Layer("LeftHand")}))
            {
                if (item==null || !bookIds.Contains(item.ItemID)) continue;
                string props=string.Join(" ",Items.GetPropStringList(item.Serial).Select(v=>v.ToLowerInvariant())
                    .Where(v=>v.Contains("slayer") || v.Contains("slaying") || v.Trim()=="silver")).Replace("silver","undead");
                books.Add((item,Groups.Keys.Where(k=>props.Contains(k.ToLowerInvariant())).ToList()));
            }
        }
        int bookRequest;
        void Equip(Item item)
        {
            if (InPack(item)) { bookRequest=item.Serial; Delay("slayer",3000); }
        }
        bool EquipPending()
        {
            if (bookRequest==0) return false;
            Item item=Items.FindBySerial(bookRequest);
            if (!InPack(item)) { bookRequest=0; return false; }
            foreach (var layer in new[]{"LeftHand","RightHand"})
            {
                Item old=Layer(layer);
                if (old==null || !bookIds.Contains(old.ItemID)) continue;
                if (Busy("bookRetry")) { bookRequest=0; return false; }
                Player.UnEquipItemByLayer(layer);
                Delay("bookRetry",1250);
                Timer.Create("attack_inventory_busy",600);
                Delay("cast",600);
                return true;
            }
            Player.EquipItem(bookRequest); bookRequest=0;
            Timer.Create("attack_inventory_busy",750);
            Delay("cast",750);
            return true;
        }
        void Slayer(Mobile m)
        {
            if ((!Use("slayer_autoswap") && !Use("slayer_announce")) || !Due("slayer",1500)) return;
            if (Due("scanBooks",10000)) ScanBooks();
            var tags=Info(m).Slayers;
            var match=books.FirstOrDefault(b=>b.Tags.Any(k=>Groups[k].Intersect(tags).Any()));
            if (match.Item!=null && match.Item.Container==Player.Serial)
            {
                if (Use("slayer_announce") && Due("announce",4000)) Mobiles.Message(m,53,"[SLAYER]");
                return;
            }
            if (!Use("slayer_autoswap")) return;
            var pick=match.Item ?? books.FirstOrDefault(b=>b.Tags.Count==0 && b.Item.ItemID==0xEFA).Item;
            if (pick!=null && pick.Container!=Player.Serial) Equip(pick);
        }

        int Hp => 100*Player.Hits/Math.Max(1,Player.HitsMax);
        int Mp => 100*Player.Mana/Math.Max(1,Player.ManaMax);
        bool Danger => Player.Poisoned || Player.HitsMax<=0 || (Player.Hits<Player.HitsMax && Hp<=Math.Max(50,cfg["heal_threshold"]));
        bool Empowered => Buff("Arcane Enpowerment") || Buff("Arcane Enpowerment (new)") || Buff("Arcane Empowerment");
        bool Care()
        {
            bool injured=Hp<=cfg["heal_threshold"] && Player.Hits<Player.HitsMax;
            if (injured && !Player.Poisoned && Use("spirit_speak_heal") && Due("spirit",5000))
            {
                Player.UseSkill("Spirit Speak");
                Delay("spiritPending",1200);
                return true;
            }
            if (Busy("spiritPending") && !Player.Poisoned) return false;
            bool clear=!Within(Math.Max(6,Range));
            bool curse=!Within(6) && new[]{"Curse","Feeblemind","Weaken","Clumsy","Evil Omen","Corpse Skin","Strangle","Mind Rot","Bleed"}.Any(Buff);
            bool winds=Use("cleansingwinds") && !Within(2);
            if (winds && (Player.Poisoned || curse || (injured && (Use("heal") || Use("spirit_speak_heal")) &&
                (Use("spirit_speak_heal") || !clear || Hp<=50 || Skill("Magery")<0.1))) &&
                Cast("Y","Cleansing Winds",20,2250,Player.Serial,3000)) return true;
            if (!clear || Skill("Magery")<0.1) return false;
            bool greater=Skill("Magery")>=24.1 && Player.Mana>=Cost(11);
            if (Player.Poisoned && Hp<=50) return Cast("A","Cure",6,1250,Player.Serial);
            if (Player.Poisoned) return Use("cure") && Cast("A",greater ? "Arch Cure" : "Cure",greater ? 11 : 6,greater ? 1750 : 1250,Player.Serial);
            return injured && Use("heal") && Cast("A",greater ? "Greater Heal" : "Heal",greater ? 11 : 4,greater ? 1750 : 1000,Player.Serial);
        }
        IEnumerable<Mobile> Pets() => Player.Pets.Where(p=>Live(p) && p.Hits>0 && p.HitsMax>0 && Dist(p)<=10)
            .OrderBy(p=>100*p.Hits/p.HitsMax);
        bool PetCare()
        {
            int method=cfg["pet_heal_option"];
            if (method==1) return false;
            foreach (var p in Pets())
            {
                if (p.Poisoned ? !Use("auto_cure_pet") : !Use("auto_heal_pet") || p.Hits*100>p.HitsMax*cfg["pet_hp_threshold"]) continue;
                if (method==3 && !Within(2) && Skill("Mysticism")>=58)
                    return Cast("Y","Cleansing Winds",20,2250,p.Serial,3000);
                if (method!=3 && !Within(Math.Max(6,Range)) && Skill("Magery")>=24.1)
                    return Cast("A",p.Poisoned ? "Arch Cure" : "Greater Heal",11,1750,p.Serial);
            }
            return false;
        }
        bool Maintain(string option,string school,string name,int mana,int ms,int retry=120000,string buff=null)
            => Use(option) && !Buff(buff ?? name) && Cast(school,name,mana,ms,0,retry);
        bool Defense() =>
            (Skill("Magery")>=17 && Maintain("magicreflect","A","Magic Reflection",40,2000)) ||
            Maintain("reactivearmor","A","Reactive Armor",4,1000,CastTime(1000)+3000) ||
            Maintain("protection","A","Protection",11,1250) ||
            Maintain("attuneweapon","W","Attune Weapon",24,1000,30000,"Attunement") ||
            Maintain("mana_shield","M","Mana Shield",20,2250);
        bool Empower() => !Empowered && Maintain("arcaneempowerment","W","Arcane Empowerment",50,3000,5000);
        bool Buffs()
        {
            if (Defense() || (Use("bless") && !Buff("Bless") && Cast("A","Bless",5,1500,Player.Serial,60000)) ||
                (Use("giftoflife") && !Buff("Gift of Life") && Cast("W","Gift of Life",70,4000,Player.Serial,6000)) ||
                (Use("giftofrenewal") && !Buff("Gift of Renewal") && Cast("W","Gift of Renewal",24,3000,Player.Serial,180000)) ||
                Maintain("mystic_weapon","M","Mystic Weapon",20,2250) || Empower()) return true;
            if (!new[]{"Wraith Form","Reaper Form","Vampiric Embrace","Stone Form","Lich Form"}.Any(Buff) &&
                (Maintain("reaperform","W","Reaper Form",34,3000) || Maintain("wraithform","N","Wraith Form",17,2000) ||
                 Maintain("lichform","N","Lich Form",23,2000) || Maintain("vampiricembrace","N","Vampiric Embrace",23,2000) ||
                 Maintain("stoneform","Y","Stone Form",11,1750))) return true;
            foreach (string song in new[]{"Resilience","Perseverance","Inspire","Invigorate"})
                if (Maintain(song.ToLowerInvariant(),"M",song,0,2250)) return true;
            foreach (var p in Pets().OrderBy(Dist))
            {
                if (Use("pet_giftoflife") && Cast("W","Gift of Life",70,3000,p.Serial,90000,false,null,"life"+p.Serial)) return true;
                if (Use("pet_giftofrenewal") && Cast("W","Gift of Renewal",24,3000,p.Serial,180000,false,null,"renewal")) return true;
                if (Use("bless_pets") && Cast("A","Bless",5,1500,p.Serial,90000,false,null,"bless"+p.Serial)) return true;
            }
            return false;
        }

        static readonly (int X,int Y)[] ground={(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(1,-1),(-1,-1),(2,0),(0,2),(-2,0),(0,-2)};
        int tile, followers;
        long guardDeadline;
        void Followers()
        {
            if (followers!=Player.Followers)
            {
                followers=Player.Followers;
                if (Use("summon_counter")) Log("Followers: "+followers+"/"+Player.FollowersMax);
            }
            if (guardAt<0) return;
            if (followers>guardAt && aim==null && !Busy("cast"))
            {
                Player.ChatSay("all guard me"); guardAt=-1;
            }
            else if (Now>=guardDeadline) guardAt=-1;
        }
        bool Summons(Mobile enemy)
        {
            int free=Player.FollowersMax-Player.Followers;
            if (guardAt>=0) return false;
            if (enemy==null && cfg.On("summon_require_empowerment") && !Empowered)
            {
                if (free>0 && (Use("risingcolossus") || Use("animated_weapon") || Use("summonelemental") ||
                    Use("summon_daemon") || Use("energy_vortex") || Use("blade_spirit") || Use("summon_creature") ||
                    Use("summonfey") || Use("summonfiend"))) return Empower();
                return false;
            }
            bool Summon(string school,string name,int mana,int ms,Action target=null,int cd=5000)
            {
                if (!Cast(school,name,mana,ms,0,cd,false,target)) return false;
                guardAt=Player.Followers; guardDeadline=Now+CastTime(ms,school=="W")+3000;
                return true;
            }
            if (Use("risingcolossus") && free>=3)
            {
                var p=Player.Position; var delta=ground[tile%ground.Length];
                if (Summon("Y","Rising Colossus",50,2750,()=>Target.TargetExecute(p.X+delta.X,p.Y+delta.Y,p.Z)))
                { tile++; return true; }
            }
            Action relative=()=>Target.TargetExecuteRelative(Player.Serial,1);
            if (Use("animated_weapon") && free>=(new[]{"Magery","Mysticism","Spellweaving"}.All(k=>Skill(k)>=100) ? 2 : 4)
                && Summon("Y","Animated Weapon",11,1250,relative)) return true;
            if (enemy!=null)
            {
                if (Use("animate_dead") && !Busy("Animate Dead") && Due("corpse",750))
                {
                    var corpse=Items.ApplyFilter(new Items.Filter { Enabled=true, OnGround=1, IsCorpse=1, RangeMax=10 })
                        .Where(i=>i.ItemID==0x2006 && i.Visible && !i.Deleted && !Busy("corpse"+i.Serial)).OrderBy(i=>Player.DistanceTo(i.Serial)).FirstOrDefault();
                    if (corpse!=null && Cast("N","Animate Dead",23,1750,corpse.Serial,10000))
                    { Delay("corpse"+corpse.Serial,60000); return true; }
                }
                if (free>0 && Use("mirror_image") && Player.Mount==null && Cast("J","Mirror Image",10,1500,0,5000)) return true;
                if (free>0 && Use("natures_fury") && Summon("W","Natures Fury",24,1500,relative,3000)) return true;
                if (free>0 && Use("summon_reaper") && Player.Followers<cfg["reaper_threshold"] &&
                    Summon("M","Summon Reaper",38,2250,()=>Target.TargetExecuteRelative(enemy.Serial,-2))) return true;
            }
            if (free<=0) return false;
            bool Need(string key,string threshold) => Use(key) && Player.Followers<cfg[threshold+"_threshold"];
            return (Need("summonelemental","elemental") && Summon("A","Summon "+elements[cfg["elemental_type"]]+" Elemental",50,2750)) ||
                (Need("summon_daemon","daemon") && Summon("A","Summon Daemon",50,2750,relative)) ||
                (Need("energy_vortex","energy_vortex") && Summon("A","Energy Vortex",50,2500,relative)) ||
                (Need("blade_spirit","blade_spirit") && Summon("A","Blade Spirits",40,2250,relative)) ||
                (Need("summon_creature","creature") && Summon("A","Summon Creature",14,2000)) ||
                (Need("summonfey","fey") && Summon("W","Summon Fey",10,1500)) ||
                (Need("summonfiend","fey") && Summon("W","Summon Fiend",10,1500));
        }

        // Nether Blast aligns with rows, columns and diagonals. Markers exist only in the client.
        int markers;
        static bool Aligned(int dx,int dy) => dx==0 || dy==0 || Math.Abs(dx)==Math.Abs(dy);
        void ClearTiles()
        {
            while (markers>0) PacketLogger.SendToClient(new byte[]{0x1D,0x7F,0xEE,0,(byte)--markers});
        }
        bool Blast(Mobile m)
        {
            if (!Use("nether_blast") || Count==0 || Dist(m)>6 || Busy("Nether Blast") ||
                Player.GetRealSkillValue("Mysticism")<90 || Player.Mana<Cost(40)) return false;
            var p=Player.Position; var t=m.Position;
            if (Count==1 && !Aligned(p.X-t.X,p.Y-t.Y)) return false;
            int id=m.Serial;
            if (!Cast("M","Nether Blast",40,2000,id,5100,true,()=>{
                if (Live(Mobiles.FindBySerial(id))) Target.TargetExecute(id);
                else Target.TargetExecute(t.X,t.Y,t.Z);
                follow=id;
            })) return false;
            return true;
        }
        static readonly string[] Directions={"NorthWest","North","NorthEast","West","","East","SouthWest","South","SouthEast"};
        bool Position(Mobile m)
        {
            var p=Player.Position; var t=m.Position;
            if (!Use("nether_blast") || Count!=1 || Dist(m)>8 || Aligned(p.X-t.X,p.Y-t.Y))
            { ClearTiles(); return false; }
            if (Due("align",3000)) Log("Nether Blast: align with "+m.Name);
            bool show=Use("nb_show_tiles") && Due("tiles",900);
            if (!Use("nb_show_tiles") || show) ClearTiles();
            bool walk=Use("nb_auto_move") && !Player.Poisoned && !Player.Paralized && !Buff("Bleed") &&
                Hp>=cfg["nb_move_hp_min"] && Due("step",1500);
            if (!walk && !show) return false;
            var tiles=new List<(int X,int Y)>();
            for (int d=1;d<=6;d++)
                foreach (var dir in ground.Take(8))
                {
                    int x=t.X+dir.X*d,y=t.Y+dir.Y*d;
                    if (Math.Max(Math.Abs(x-p.X),Math.Abs(y-p.Y))>6) continue;
                    tiles.Add((x,y));
                    if (!show || markers>=32) continue;
                    var b=new byte[26];
                    b[0]=0xF3; b[2]=1; b[4]=0x7F; b[5]=0xEE; b[7]=(byte)markers++;
                    b[8]=0x1F; b[9]=0x14; b[12]=b[14]=1;
                    b[15]=(byte)(x>>8); b[16]=(byte)x; b[17]=(byte)(y>>8); b[18]=(byte)y;
                    b[19]=(byte)Statics.GetLandZ(x,y,Player.Map); b[22]=66;
                    PacketLogger.SendToClient(b);
                }
            if (!walk) return false;
            foreach (var point in tiles.OrderBy(v=>Math.Abs(v.X-p.X)+Math.Abs(v.Y-p.Y)).Take(4))
            {
                var path=PathFinding.GetPath(point.X,point.Y,true);
                if (path==null || path.Count==0) continue;
                int dx=path[0].X-p.X,dy=path[0].Y-p.Y;
                if (Math.Max(Math.Abs(dx),Math.Abs(dy))!=1) continue;
                Player.Run(Directions[4+dx+3*dy]); Delay("cast",300); return true;
            }
            return false;
        }
        bool Low => Use("low_mana_mode") && Mp<cfg["low_mana_threshold"];
        bool Trash(Mobile m) => Info(m).Hp>0 && Info(m).Hp<cfg["trash_hp_cap"];
        bool Boss(Mobile m) => Info(m).Hp>=cfg["boss_hp_min"];
        int StrangleTime()
        {
            int ticks=Math.Max(4,(int)(Skill("Spirit Speak")/10)),delay=5,total=5;
            for (int left=ticks-1;left>0;left--)
            {
                if (delay>1) delay=ticks<5 ? delay-1 : Math.Min(5,(5*left+ticks)/ticks);
                total+=delay;
            }
            return (total-2)*1000;
        }
        int cascade;
        bool Debuffs(Mobile m)
        {
            if (Low || (Use("skip_debuffs_on_trash") && Trash(m))) return false;
            bool Try(string key,string school,string name,int mana,int ms,int seconds)
            {
                if (!Use(key) || !Cast(school,name,mana,ms,m.Serial,seconds*1000,true,null,key+":"+m.Serial)) return false;
                if (Use("nuke_cascade") && (key=="evil_omen" || key=="corpse_skin")) cascade=m.Serial;
                return true;
            }
            return Try("command_undead","M","Command Undead",30,3000,30) ||
                (Use("conduit") && Cast("M","Conduit",20,2250,0,30000,true)) ||
                Try("evil_omen","N","Evil Omen",11,1000,6) || Try("curse","A","Curse",20,1750,55) ||
                Try("corpse_skin","N","Corpse Skin",11,1500,25) || Try("strangle","N","Strangle",29,2500,StrangleTime()/1000) ||
                Try("mind_rot","N","Mind Rot",17,1500,25) || (!m.Poisoned && Try("poison","A","Poison",9,1500,20)) ||
                Try("paralyze","A","Paralyze",20,2250,8) || Try("sleep","Y","Sleep",9,1250,10) ||
                (Count>=2 && Try("mass_sleep","Y","Mass Sleep",20,2000,10)) || Try("mana_vampire","A","Mana Vampire",40,2500,20);
        }
        static readonly (string Key,string School,string Name,int Mana,int Ms,string Weak)[] nukes={
            ("flamestrike","A","Flame Strike",40,2500,"Fire"),("energybolt","A","Energy Bolt",20,2250,"Energy"),
            ("eaglestrike","Y","Eagle Strike",9,1500,"Energy"),("bombard","Y","Bombard",20,2250,"Physical"),
            ("mindblast","A","Mind Blast",14,2000,"Cold"),("lightning","A","Lightning",11,1750,"Energy"),
            ("fireball","A","Fireball",9,1500,"Fire"),("harm","A","Harm",6,1250,"Cold"),
            ("nether_bolt","Y","Nether Bolt",4,1000,"Cold"),("magicarrow","A","Magic Arrow",4,1000,"Fire")
        };
        bool Single(int id,Mobile m=null,bool burst=false)
        {
            string weak=m!=null && Use("resist_aware") ? Info(m).Weak : "";
            bool cheap=Low || (m!=null && Mp<70 && Use("mana_aware") && Trash(m) && !Boss(m));
            if (m!=null && !cheap && !burst && Use("explosion_combo") && Player.Mana>=Cost(20+nukes.First(n=>n.Key==(string)cfg.Data["combo_followup"]).Mana)
                && Cast("A","Explosion",20,2250,id,cfg["combo_cooldown_ms"],true))
            { combo=id; return true; }
            if (m!=null && !cheap && !burst && Use("death_ray") && !Buff("Death Ray") && Cast("M","Death Ray",30,2250,id,5000,true)) return true;
            foreach (var n in nukes.OrderBy(n=>burst ? -n.Mana : n.Weak==weak ? 0 : 1))
            {
                if ((Low && n.Mana>14) || (cheap && n.Mana>=40) || !Use(n.Key) || (n.Key=="mindblast" && m==null) || (n.Key=="harm" && Player.DistanceTo(id)>2)) continue;
                if (Cast(n.School,n.Name,n.Mana,n.Ms,id,0,true)) return true;
            }
            return false;
        }
        bool Area(Mobile m)
        {
            bool Try(string key,string school,string name,int mana,int ms,bool target=true)
                => Use(key) && (!Low || mana<40) && Cast(school,name,mana,ms,target ? m.Serial : 0,0,true);
            if (Count>=cfg["mass_threshold"] && (Try("earthquake","A","Earthquake",50,2750,false) ||
                Try("thunderstorm","W","Thunderstorm",32,1500,false) || Try("wildfire","W","Wildfire",50,2500) ||
                Try("spellplague","Y","Spell Plague",40,2500))) return true;
            if (Count<cfg["multi_threshold"]) return false;
            return (Use("ethereal_blast") && Mp<40 && Cast("M","Ethereal Blast",40,2250,0,300000,true)) ||
                Try("chainlightning","A","Chain Lightning",40,2500) || Try("meteorswarm","A","Meteor Swarm",40,2500) ||
                (Dist(m)<=3 && Try("wither","N","Wither",23,1500,false)) || Try("poison_strike","N","Poison Strike",17,1750) ||
                Try("hailstorm","Y","Hail Storm",50,2500,false) || Try("nethercyclone","Y","Nether Cyclone",50,2750) ||
                Try("essenceofwind","W","Essence of Wind",40,3000);
        }

        void SendGold()
        {
            if (!Use("bagofsending") || !Due("bag",3000)) return;
            Item bag = Items.FindByName("a bag of sending",-1,Pack,0,false);
            if (bag == null) { if (Due("bagWarn",10000)) Say("No Bag of Sending!",33); return; }
            if (Player.Weight >= Player.MaxWeight*.95 && CursorFree)
            {
                Item gold = Find(0x0EED,0);
                if (gold != null) Request("bag",gold.Serial,() => Items.UseItem(bag),4000);
            }
            if (Due("bagWarn",10000))
            {
                int charges = (int)Items.GetPropValue(bag,"Charges");
                if (charges < 4) Say("Bag of Sending: " + charges + " charges left",33);
            }
        }
        readonly List<int> inspect = new(), move = new();
        static readonly (int X,int Y)[] offsets = { (0,0),(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1) };
        int chest, offset;
        static bool Heirloom(Item i) => i.ItemID == 0x2811 && i.Hue == 0 &&
            string.Equals(i.Name?.Trim(),"chest of heirlooms",StringComparison.OrdinalIgnoreCase);
        void Inventory()
        {
            if (Timer.Check("attack_inventory_busy")) return;
            SendGold();
            if (Use("dresslist") && Due("dress",2500))
            { Dress.DressFStart(); }
            if (!Use("drop_heirlooms")) chest=0;
            bool sort = Use("move_artis");
            Item bag = sort ? Items.FindBySerial(cfg["lootbag_serial"]) : null;
            if (sort && (!InPack(bag) || !bag.IsContainer))
            {
                if (Due("lootBag",10000)) Say("Loot bag missing. Select it in Main.",33);
                sort = false;
            }
            if (!sort) move.Clear();
            if (inspect.Count == 0 && move.Count == 0 && chest == 0 && Due("inventory",10000))
            {
                var containers = new List<Item> { Player.Backpack };
                var seen = new HashSet<int>();
                for (int index = 0; index < containers.Count; index++)
                {
                    var container = containers[index];
                    foreach (var i in container.Contains.ToArray())
                    {
                        if (i == null || i.Deleted || !seen.Add(i.Serial)) continue;
                        if (i.IsContainer) containers.Add(i);
                        if (sort || (Use("drop_heirlooms") && i.ItemID == 0x2811)) inspect.Add(i.Serial);
                    }
                }
            }
            if (inspect.Count > 0 && chest == 0)
            {
                Item item = Items.FindBySerial(TakeFirst(inspect));
                if (InPack(item))
                {
                    if (string.IsNullOrEmpty(item.Name)) Items.WaitForProps(item.Serial,0);
                    if (Use("drop_heirlooms") && Heirloom(item)) { chest = item.Serial; offset = 0; }
                    else if (sort && item.Serial != bag.Serial && !IsNested(item,bag.Serial) &&
                        Artifacts.Contains(item.Name?.Trim())) move.Add(item.Serial);
                }
            }
            if (Busy("move")) return;
            if (chest != 0)
            {
                var item = Items.FindBySerial(chest);
                if (!InPack(item) || !Heirloom(item)) { chest = 0; return; }
                if (offset >= offsets.Length) { Say("Could not drop Chest of Heirlooms",33); chest = 0; return; }
                var delta = offsets[offset++]; var p = Player.Position;
                Items.MoveOnGround(item,0,p.X+delta.X,p.Y+delta.Y,p.Z);
                Delay("move",600);
            }
            else if (sort && move.Count != 0)
            {
                Item item = Items.FindBySerial(TakeFirst(move));
                if (!InPack(item) || item.Serial == bag.Serial || IsNested(item,bag.Serial) ||
                    IsNested(bag,item.Serial) || !Artifacts.Contains(item.Name?.Trim())) return;
                Items.Move(item,bag.Serial,-1); Delay("move",600);
            }
        }

        static int TakeFirst(List<int> pendingIds)
        {
            int id = pendingIds[0];
            pendingIds.RemoveAt(0);
            return id;
        }

        readonly List<int> images = new();
        void ReleaseImage(bool combat)
        {
            if (!combat || !Use("mage_release_mirror") || Player.Followers != 4) { images.Clear(); return; }
            if (Busy("release") || !Due("context",250)) return;
            if (images.Count == 0)
                foreach (var m in Mobiles.ApplyFilter(new Mobiles.Filter { Enabled=true, RangeMax=Math.Max(12,Range), IgnorePets=false }))
                    if (Live(m) && m.Serial != Player.Serial && m.Name == Player.Name && m.MobileID == Player.MobileID) images.Add(m.Serial);
            if (images.Count == 0) return;
            var image = Mobiles.FindBySerial(TakeFirst(images));
            if (!Live(image) || image.Name != Player.Name || image.MobileID != Player.MobileID) return;
            var menu = Misc.WaitForContext(image.Serial,0);
            if (menu == null) return;
            foreach (var entry in menu)
                if (entry.Entry.Trim().Equals("release",StringComparison.OrdinalIgnoreCase) && Player.Followers == 4)
                {
                    Misc.ContextReply(image.Serial,entry.Response);
                    Delay("release",3000); images.Clear(); break;
                }
        }

        List<Item> lights = new();
        Item Lighthouse()
        {
            if (!active || !Use("attack_lighthouses")) return null;
            if (Due("lights",200))
                lights = Items.ApplyFilter(new Items.Filter { Enabled=true, OnGround=1, Movable=0, RangeMax=Range,
                    Graphics=new List<int>{0x4724,0x9983,0x9984} });
            return lights.Where(i => i != null && !i.Deleted && i.Visible && Player.DistanceTo(i.Serial) >= 0 &&
                    Player.DistanceTo(i.Serial) <= Range).OrderBy(i => Player.DistanceTo(i.Serial)).FirstOrDefault();
        }


        readonly Journal journal = new();
        double journalTime;
        void JournalTick()
        {
            foreach (var e in journal.GetJournalEntry(journalTime))
            {
                journalTime = Math.Max(journalTime,e.Timestamp);
                string text = (e.Text ?? "").ToLowerInvariant();
                HandleFeedback(text);
                if (text.Contains("you have been stunned by a colossal blow!") && Due("binding",3000))
                {
                    var item = Find(0x1086,0x489);
                    if (item != null) { Items.UseItem(item); Say("Binding bracelet activated"); }
                    else Say("Binding bracelet not found",33);
                }
                if (Use("checkforlegendaries") && (text.Contains("you sense a legendary") ||
                    text.Contains("senses a legendary") || text.Contains("a curious creature apparates nearby")))
                {
                    Say(text.Contains("curious") ? "Astral pet nearby!" : "Legendary pet nearby!",33);
                    System.Media.SystemSounds.Exclamation.Play();
                }
            }
        }

        readonly Dictionary<string,(int Id,int Count)> pending = new();
        void Consume(string key, int graphic)
        {
            if (Busy(key) || Busy(key+"Retry") || !Due(key+"Scan",1000) || Busy("drink")) return;
            Item item = Find(graphic);
            if (item == null)
            {
                if (key == "apple" && Due("appleWarn",5000)) Say("Blood Oath: no enchanted apple",33);
                return;
            }
            pending[key] = (item.Serial,item.Amount);
            Delay(key+"Retry",3000); Delay(key+"Confirm",1000); Delay("drink",300);
            Items.UseItem(item);
        }
        void Consumables()
        {
            foreach (string key in pending.Keys.ToArray())
            {
                var old = pending[key];
                Item item = Items.FindBySerial(old.Id);
                if (item == null || item.Deleted || item.Amount < old.Count)
                { Delay(key,key == "apple" ? 60000 : 10500); pending.Remove(key); }
                else if (!Busy(key+"Confirm"))
                {
                    pending.Remove(key);
                    if (key == "apple") Say("Apple not consumed. Retrying.",33);
                }
            }
            if (Use("trappedcrate") && Buff("Paralyze") && Due("crate",1000))
            {
                var crate = Items.FindByID(0x0E7E,-1,Pack,0,false);
                if (crate != null) Items.UseItem(crate); else Say("No trapped crate",33);
            }
            if (Oath)
            {
                if (Due("oathWarn",1500)) Say("Blood Oath!",33);
                if (Use("enchanted_apple")) Consume("apple",0x2FD8);
            }
            if (!Oath && !Busy("drink"))
            {
                if (Use("mage_cure_potion") && Player.Poisoned) Consume("potion",0xF07);
                else if (Use("mage_heal_potion") && !Player.Poisoned && Hp<=cfg["mage_heal_potion_pct"]) Consume("potion",0xF0C);
            }
            if (!Busy("drink") && Use("orange_petals") && !Buff("Orange Petals") && Due("petals",3000))
            {
                var petals=Find(0x1021,0x2B);
                if (petals!=null) Items.UseItem(petals);
            }
        }
        static readonly int[] instruments={0xEB1,0xEB2,0xEB3,0xE9C,0xE9D,0xE9E,0x2B5F};
        Item instrument;
        bool chooseInstrument;
        bool Bard(Mobile m)
        {
            bool Play(string key,string skill,int id,int second=0)
            {
                if (!Use(key) || Busy("bard") || Busy(key) || instrument==null) return false;
                Delay("bard",1500);
                chooseInstrument=false;
                Player.UseSkill(skill);
                void Aim()
                {
                    if (chooseInstrument)
                    {
                        chooseInstrument=false;
                        Target.TargetExecute(instrument.Serial);
                        WaitCursor(key,Aim,1200,true); return;
                    }
                    Target.TargetExecute(id);
                    if (second!=0) WaitCursor(key,()=>{Target.TargetExecute(second); Delay(key,12000);},1200,true);
                    else Delay(key,12000);
                }
                WaitCursor(key,Aim,1500,true);
                return true;
            }
            return Play("area_peace","Peacemaking",Player.Serial) || Play("discordance","Discordance",m.Serial) ||
                (!Busy("discordance") && Play("peace","Peacemaking",m.Serial)) ||
                (visible.Count>1 && Dist(visible[1])<=Range && Play("provocation","Provocation",m.Serial,visible[1].Serial)) ||
                (Use("tribulation") && Cast("M","Tribulation",0,2250,m.Serial,15000,true)) ||
                (Use("despair") && Cast("M","Despair",0,2250,m.Serial,15000,true));
        }
        void Supplies()
        {
            if (Use("townbuff") && !Buff("City Trade Deal Buff")) Say("No town bonus!",33);
            if (Use("arcanefocus") && Items.BackpackCount(0x3155,0)==0) Say("No Arcane Focus!",33);
            if (Math.Max(Skill("Healing"),Skill("Veterinary"))>30 && Items.ContainerCount(Pack,0xE21,-1,true)<50)
                Say("Fewer than 50 bandages left",33);
            if (Use("area_peace") || Use("peace") || Use("discordance") || Use("provocation"))
            {
                instrument=instruments.Select(i=>Find(i)).FirstOrDefault(i=>i!=null);
                if (Use("check_instrument") && instrument==null) Say("No instrument in backpack!",33);
            }
        }
        void Display(Mobile m)
        {
            if (Use("status_overlay") && Due("overlay",cfg["status_overlay_ms"]))
                Say("HP "+Hp+"%  MP "+Mp+"%  Followers "+Player.Followers+"/"+Player.FollowersMax+
                    (m==null ? "" : "  "+m.Name+" ["+Dist(m)+"]"));
            if (m==null) return;
            if (Use("mobinfo") && Due("info",3000))
            {
                var data=Info(m);
                if (data.Hp>0) Say(m.Name+"  HP ~"+(data.Hp*m.Hits/Math.Max(1,m.HitsMax))+"/"+data.Hp+
                    "  "+data.Weak+(Boss(m) ? "  Boss" : ""));
            }
            if (Use("distancemarker") && Due("marker",900))
            {
                int band=Dist(m)<=3 ? 0 : Dist(m)<=8 ? 1 : 2;
                bool blue=Use("bluemarkermode");
                Mobiles.Message(m,blue ? 90+band*10 : new[]{70,45,28}[band],new string('▼',blue ? 1+band : 1));
            }
        }
        int petTarget;
        bool Honor()
        {
            if (!Use("honor") || Buff("Honored") || Busy("honor")) return false;
            var pick=visible.FirstOrDefault(v=>Dist(v)<=HonorRange && v.HitsMax>0 && v.Hits==v.HitsMax && !Busy("honor"+v.Serial));
            if (pick==null) return false;
            Player.InvokeVirtue("Honor");
            Delay("honor",1200); Delay("honor"+pick.Serial,5000);
            WaitCursor("Honor",()=>{
                if (Live(pick) && pick.Hits==pick.HitsMax && Dist(pick)<=HonorRange) Target.TargetExecute(pick.Serial);
                else Target.Cancel();
            },1100,true);
            return true;
        }
        void Tick()
        {
            buffs.Clear(); buffs.UnionWith(Player.Buffs);
            if (Due("prune",30000))
            {
                foreach (var k in until.Where(pair=>pair.Value<=Now).Select(pair=>pair.Key).ToArray()) until.Remove(k);
                CheckSkills();
            }
            JournalTick();
            if (Oath && Player.WarMode) Player.SetWarMode(false);
            if (Due("scan",200)) Scan();
            var m=active && !Oath ? visible.FirstOrDefault(v=>Live(v) && Dist(v)<=Range) : null;
            Item light=m==null && !Oath && !Within(Range) ? Lighthouse() : null;
            if (m==null) { petTarget=follow=combo=cascade=0; ClearTiles(); }
            Publish(m?.Serial ?? light?.Serial ?? 0,(active && Within(Range)) || light!=null);
            Display(m);
            if (Due("supplies",5000)) Supplies();
            ServiceCursor();
            Followers();
            if (!CursorFree || OtherInventory) return;
            if (!Busy("cast")) Consumables();
            if (Busy("drink") || Busy("cast") || Timer.Check("spells") || Player.Paralized) return;
            lastSpell=rollback="";
            if (Care() || Oath) return;
            if (m!=null)
            {
                if (Blast(m)) { ClearTiles(); return; }
                if (Player.Poisoned) return;
                if (combo!=0)
                {
                    int id=combo; combo=0;
                    var n=nukes.First(v=>v.Key==(string)cfg.Data["combo_followup"]);
                    if (id==m.Serial && Cast(n.School,n.Name,n.Mana,n.Ms,id,0,true)) return;
                }
                if (Use("wordofdeath") && !Player.Poisoned && m.Hits>0 && Dist(m)<=10 && m.HitsMax>0 && m.Hits*100<m.HitsMax*30 &&
                    (Info(m).Hp==0 || Info(m).Hp>500) && Cast("W","Word of Death",50,3500,m.Serial,0,true))
                { follow=0; return; }
                if (follow!=0 || cascade!=0)
                {
                    bool burst=cascade==m.Serial;
                    follow=cascade=0;
                    if (Single(m.Serial,m,burst)) return;
                }
            }
            if (EquipPending() || (active && Honor())) return;
            if (!Danger)
            {
                if (PetCare()) return;
                if (Hp<cfg["urgent_buff_threshold"] && Defense()) return;
                ReleaseImage(m!=null);
                if (light==null && (active || !Within(Range)) && Summons(m)) return;
            }
            if (m!=null)
            {
                if (Use("mage_pet_sync") && Player.Followers>0 && petTarget!=m.Serial && Due("pet",1500))
                {
                    Player.ChatSay("all kill");
                    WaitCursor("pets",()=>{Target.TargetExecute(m.Serial); petTarget=m.Serial;},500,true);
                    return;
                }
                Slayer(m);
                if (EquipPending() || Busy("cast") || Position(m) || Bard(m) || Debuffs(m) || Area(m)) return;
                Single(m.Serial,m);
            }
            else if (light!=null && !Player.Poisoned) Single(light.Serial);
            else if (!Within(Range) && !Danger)
            {
                if (Due("buffs",750) && Buffs()) return;
                Inventory();
            }
        }
    }
}
