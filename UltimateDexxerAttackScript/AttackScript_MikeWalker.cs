//#assembly <Newtonsoft.Json.dll>
// Ultimate Dexxer by Mike|Walker | standalone C# edition
// Add this one file to Razor Enhanced's C# scripts. Stop the Python pair first.
// Settings and slayer sets use the same per-character JSON files as the Python edition.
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
    public sealed class Dexxer
    {
        const string Version = "1.47 C#";
        sealed class Weapon
        {
            public readonly string Name, Primary, Secondary;
            public readonly bool Single, Multi, Mortal;
            public Weapon(string name, string primary, string secondary, bool single, bool multi, bool mortal)
            {
                Name = name; Primary = primary; Secondary = secondary;
                Single = single; Multi = multi; Mortal = mortal;
            }
            public string Move(bool secondary) => secondary ? Secondary : Primary;
        }

        sealed class Option
        {
            public readonly string Tab, Label, Key, Tip;
            readonly string skill, other;
            readonly double min, minOther;
            readonly bool real;
            public Option(string tab, string label, string key, string tip, string s, double level, bool raw, string s2, double level2)
            {
                Tab = tab; Label = label; Key = key; Tip = tip;
                skill = s; min = level; real = raw; other = s2; minOther = level2;
            }
            public bool Available() =>
                (min == 0 || (real ? Player.GetRealSkillValue(skill) : Skill(skill)) >= min)
                && (minOther == 0 || Skill(other) >= minOther);
        }

        static readonly Dictionary<int, Weapon> Weapons = new()
        {
            [0x0000] = new Weapon("Default", "Primary Weapon Special", "Secondary Weapon Special", false, true, false),
            [0x26BD] = new Weapon("Bladed Staff", "Armor Ignore", null, false, false, false),
            [0x0F4B] = new Weapon("Double Axe", "Double Strike", "Whirlwind", false, true, false),
            [0x0F45] = new Weapon("Executioner's Axe", "Bleed Attack", "Mortal Strike", false, false, true),
            [0x0F46] = new Weapon("Executioner's Axe", "Bleed Attack", "Mortal Strike", false, false, true),
            [0x26C1] = new Weapon("Crescent Blade", "Double Strike", "Mortal Strike", false, false, true),
            [0x26CB] = new Weapon("Crescent Blade", "Double Strike", "Mortal Strike", false, false, true),
            [0x13FB] = new Weapon("Large Battle Axe", "Whirlwind", null, false, false, false),
            [0x0F61] = new Weapon("Longsword", "Armor Ignore", null, false, false, false),
            [0x0F5E] = new Weapon("Broadsword", null, "Armor Ignore", true, true, false),
            [0x2D33] = new Weapon("Radiant Scimitar", "Whirlwind", null, false, false, false),
            [0xA28B] = new Weapon("Bladed Whip", null, "Whirlwind", true, true, false),
            [0xA289] = new Weapon("Barbed Whip", null, "Whirlwind", true, true, false),
            [0x143D] = new Weapon("Hammer Pick", "Armor Ignore", null, false, false, false),
            [0x13B0] = new Weapon("War Axe", "Armor Ignore", null, false, false, false),
            [0x1439] = new Weapon("War Hammer", "Whirlwind", "Crushing Blow", true, false, false),
            [0x48C0] = new Weapon("Gargish War Hammer", "Whirlwind", "Crushing Blow", true, false, false),
            [0x13F8] = new Weapon("Gnarled Staff", null, "Force of Nature", true, true, false),
            [0x48BC] = new Weapon("Gargish Kryss", "Armor Ignore", null, false, false, false),
            [0x0907] = new Weapon("Shortblade", "Armor Ignore", null, false, false, false),
            [0x08FE] = new Weapon("Bloodblade", null, "Paralyzing Blow", true, true, false),
            [0x2D21] = new Weapon("Assassin Spike", "Infectious Strike", "Shadow Strike", false, false, false),
            [0x0F52] = new Weapon("Dagger", "Shadow Strike", "Infectious Strike", true, true, false),
            [0x1403] = new Weapon("Short Spear", "Shadow Strike", "Mortal Strike", true, true, false),
            [0x0902] = new Weapon("Gargish Dagger", "Shadow Strike", "Infectious Strike", true, true, false),
            [0x0EC4] = new Weapon("Skinning Knife", "Shadow Strike", "Bleed Attack", true, true, false),
            [0x26C2] = new Weapon("Composite Bow", "Armor Ignore", null, false, false, false),
            [0x090A] = new Weapon("Soul Glaive", "Armor Ignore", null, false, false, false),
            [0x26C3] = new Weapon("Repeating Crossbow", "Double Shot", null, false, false, false),
            [0x27A5] = new Weapon("Yumi", null, "Double Shot", true, true, false),
            [0x2D1E] = new Weapon("Elven Composite Bow", "Force Arrow", null, false, false, false),
            [0x27AD] = new Weapon("Kama", "Whirlwind", null, false, false, false),
            [0x143E] = new Weapon("Halberd", "Whirlwind", "Concussion Blow", true, false, false),
            [0x0DF0] = new Weapon("Black Staff", "Whirlwind", "Paralyzing Blow", true, false, false),
            [0x143B] = new Weapon("Maul", "Double Strike", null, false, false, false),
            [0x08FF] = new Weapon("Boomerang", "Mystic Arc", "Concussion Blow", false, false, false),
            [0x0901] = new Weapon("Cyclone", "Moving Shot", "Infused Throw", true, true, false),
            [0x27A9] = new Weapon("Daisho", "Feint", "Double Strike", true, true, false),
            [0x2D2B] = new Weapon("Magical Shortbow", "Lightning Arrow", "Psychic Attack", false, false, false),
            [0x1443] = new Weapon("TwoHanded Axe", "Double Strike", "Shadow Strike", false, false, false),
            [0x0900] = new Weapon("Stone War Sword", "Armor Ignore", "Paralyzing Blow", false, false, false),
            [0x48C2] = new Weapon("Gargish Maul", "Double Strike", "Concussion Blow", false, false, false),
            [0x48B0] = new Weapon("Gargish Battle Axe", "Bleed Attack", "Concussion Blow", true, true, false),
            [0x1441] = new Weapon("Cutlass", "Bleed Attack", "Shadow Strike", true, true, false),
        };
        static readonly HashSet<int> IgnoredBodies = new() { 0x2, 0x6, 0x19, 0x1b, 0x3f, 0x41, 0x45, 0x50, 0x51, 0x97, 0xa7, 0xc8, 0xc9, 0xcb, 0xcc, 0xcd, 0xcf, 0xd0, 0xd1, 0xd2, 0xd3, 0xd4, 0xd6, 0xd8, 0xd9, 0xdc, 0xdd, 0xdf, 0xe0, 0xe1, 0xe2, 0xe4, 0xe7, 0xe8, 0xe9, 0xea, 0xed, 0xf2, 0xf8, 0xfe, 0x116, 0x117, 0x11c, 0x122, 0x123, 0x124, 0x125, 0x211, 0x2d1 };
        static readonly HashSet<string> Artifacts = new(StringComparer.OrdinalIgnoreCase)
        {
            "Flute of Renewal",
            "blighted cotton",
            "gnaw's fang",
            "thorny briar",
            "sabrix's eye",
            "lissith's silk",
            "irk's brain",
            "Raptor Claw",
            "Tome of Enlightenment",
            "Void Infused Kilt",
            "Axe of Abandon",
            "Ancient Farmer's Kasa",
            "Totem of the Void",
            "Bloodwood Spirit",
            "Soul Seeker",
            "Fey Leggings",
            "Boomstick",
            "Talon Bite",
            "Robe of the Equinox",
            "Blade Dance",
            "Flesh Ripper",
            "Aegis of Grace",
            "Righteous Anger",
            "Bonesmasher",
            "Raed's Glory",
            "Brightsight Lenses",
            "Wildfire Bow",
            "Quiver of the Elements",
            "Quiver of Rage",
            "Helm of Swiftness",
            "Robe of the Eclipse",
            "Windsong",
            "Gauntlets of Villainous Epiphany",
            "Breastplate of Virtuous Epiphany",
            "Legs of Virtuous Epiphany",
            "Helm of Villainous Epiphany",
            "Arms of Villainous Epiphany",
            "Kilt of Virtuous Epiphany",
            "Tattered Remnants of an Ancient Scroll",
            "Helm of Virtuous Epiphany",
            "Gorget of Villainous Epiphany",
            "Earrings of Villainous Epiphany",
            "Gorget of Virtuous Epiphany",
            "Demon Bridle Ring",
            "Sword of Shattered Hopes",
            "Blade of Battle",
            "Giant Steps",
            "Demon Forks",
            "Peasant's Bokuto",
            "Pigments of Tokuno",
            "Exiler",
            "Pilfered Dancer Fans",
            "Gloves of the Pugilist",
            "Ancient Samurai Do",
            "Dragon Nunchaku",
            "Staff of Power",
            "Honorable Swords of Nami",
            "Honorable Swords of Ryo",
            "Arms of Tactical Excellence",
            "Hanzo's Bow",
            "Gloves of the Sun",
            "Legs of Stability",
            "Daimyo's Helm",
            "Black Lotus Hood",
            "Leurocian's Mempo of Fortune",
            "The Destroyer",
            "Brightblade",
            "Blight of the Tundra",
            "Storm Caller",
            "Pixie Swatter",
            "Blaze of Death",
            "Cavorting Club",
            "Enchanted Titan Leg Bone",
            "Bow of the Juka King",
            "Burglar's Bandana",
            "Night's Kiss",
            "Phillip's Wooden Steed",
            "Nox Ranger's Heavy Crossbow",
            "Iolo's Lute",
            "Wrath of the Dryad",
            "Alchemist's Bauble",
            "Orcish Visage",
            "Polar Bear Mask",
            "Katrina's Crook",
            "Heart of the Lion",
            "a map of the known world",
            "Sollerets of Sacrifice (Virtue Armor Set)",
            "Sentinel's Guard",
            "Legs of Honor (Virtue Armor Set)",
            "Jaana's Staff",
            "Helm of Spirituality (Virtue Armor Set)",
            "Violet Courage",
            "Lord Blackthorn's Exemplar",
            "Arms of Compassion (Virtue Armor Set)",
            "Gauntlets of Valor (Virtue Armor Set)",
            "Shield of Invulnerability",
            "Dragon's End",
            "Breastplate of Justice (Virtue Armor Set)",
            "Arctic Death Dealer",
            "Luna Lance",
            "Ankh Pendant",
            "Gold Bricks",
            "Gwenno's Harp",
            "Gorget of Honesty (Virtue Armor Set)",
        };
        static readonly Dictionary<string,string[]> SlayerMobs = new()
        {
            ["Undead"] = new[] { "skelet", "zombie", "lich", "wraith", "bone", "mumm", "ghoul", "spectre", "specter", "shade", "vampire", "revenant", "rotting", "undead", "dark father", "dark wisp" },
            ["Repond"] = new[] { "orc", "ratman", "ettin", "troll", "ogre", "cyclops", "titan", "savage", "headless", "meer", "juka", "barracoon" },
            ["Arachnid"] = new[] { "spider", "scorpion", "terathan", "mephitis" },
            ["Reptile"] = new[] { "dragon", "drake", "wyvern", "wyrm", "serpent", "lizardman", "ophidian", "snake", "alligator", "basilisk", "reptalon", "rikktor", "slith", "naga" },
            ["Demon"] = new[] { "daemon", "demon", "imp", "gargoyle", "balron", "succubus", "fiend", "semidar", "moloch" },
            ["Elemental"] = new[] { "elemental", "efreet" },
            ["Fey"] = new[] { "pixie", "wisp", "treefellow", "dryad", "satyr", "changeling", "silvani", "twaulo", "centaur", "fey" },
            ["Eodon"] = new[] { "dimetrosaur", "allosaurus", "tyrannosaur", "triceratops", "dinosaur", "myrmidex", "saurosaurus", "najasaurus", "anchisaur", "gallusaurus", "archaeosaurus", "infernus" },
        };
        static readonly Dictionary<string,string[]> SlayerProps = new()
        {
            ["Undead"] = new[] { "silver", "undead slay" },
            ["Repond"] = new[] { "repond", "orc slay", "troll slay", "ogre slay" },
            ["Arachnid"] = new[] { "arachnid", "spider slay", "scorpion slay", "terathan" },
            ["Reptile"] = new[] { "reptile", "dragon slay", "lizardman slay", "snake slay", "ophidian" },
            ["Demon"] = new[] { "demon", "daemon", "exorcism", "gargoyle", "balron" },
            ["Elemental"] = new[] { "elemental" },
            ["Fey"] = new[] { "fey" },
            ["Eodon"] = new[] { "eodon", "dinosaur", "myrmidex" },
        };
        static readonly Dictionary<string,int> Defaults = new()
        {
            ["attack_blues"] = 0,
            ["attack_red_humans"] = 0,
            ["attack_blue_changelings"] = 0,
            ["use_attack_lighthouses"] = 0,
            ["use_move_closer_message"] = 1,
            ["use_auto_move_closer"] = 0,
            ["use_messages"] = 0,
            ["use_bagofsending"] = 1,
            ["use_move_artis"] = 0,
            ["lootbag_serial"] = 0,
            ["use_trappedcrate"] = 1,
            ["use_townbuff"] = 1,
            ["use_checkforlegendaries"] = 1,
            ["use_checkforraremobs"] = 1,
            ["use_stopwarwhenrare"] = 0,
            ["use_distancemarker"] = 1,
            ["use_bluemarkermode"] = 0,
            ["use_dresslist"] = 0,
            ["use_arcanefocus"] = 0,
            ["use_summonfeys"] = 0,
            ["fey_threshold"] = 3,
            ["use_immolatingweapon"] = 0,
            ["use_attuneweapon"] = 0,
            ["use_thunderstorm"] = 0,
            ["use_giftoflife"] = 0,
            ["use_giftofrenewal"] = 0,
            ["use_mana_shield"] = 0,
            ["use_summon_reaper"] = 0,
            ["use_df_lowstam"] = 0,
            ["df_stam_threshold"] = 180,
            ["use_eoo"] = 0,
            ["use_df"] = 0,
            ["use_cw"] = 0,
            ["use_holylight"] = 0,
            ["use_honor"] = 1,
            ["use_ca"] = 0,
            ["use_removecurse"] = 1,
            ["use_removepoison"] = 1,
            ["use_closewounds"] = 1,
            ["use_confidence"] = 1,
            ["use_evasion"] = 1,
            ["use_momentumstrike"] = 1,
            ["use_lightningstrike"] = 1,
            ["use_onslaught"] = 1,
            ["use_he"] = 0,
            ["use_mirrorimage"] = 0,
            ["use_releasemirrorimage"] = 0,
            ["use_whitetigerform"] = 0,
            ["use_deathstrike"] = 0,
            ["use_focusattack"] = 0,
            ["use_backstab"] = 0,
            ["use_smokebombs"] = 0,
            ["he_killshot_pct"] = 15,
            ["use_curseweapon"] = 0,
            ["use_playingtheodds"] = 0,
            ["use_flaming_shot"] = 0,
            ["use_pot_refresh"] = 1,
            ["use_pot_cure"] = 1,
            ["use_pot_apple"] = 1,
            ["use_pot_heal_emergency"] = 0,
            ["stam_pot_pct"] = 30,
            ["heal_pot_pct"] = 20,
            ["quiver_low_threshold"] = 20,
            ["use_pet_sync"] = 1,
            ["use_smart_target"] = 0,
            ["use_smart_specials"] = 0,
            ["disable_weaponspecials"] = 0,
            ["weapon_special_cooldown_ms"] = 0,
            ["override_single"] = 0,
            ["override_single_primary"] = 0,
            ["override_single_primary_ms"] = 0,
            ["override_single_secondary"] = 0,
            ["override_single_secondary_ms"] = 0,
            ["override_single_primary_reset"] = 0,
            ["override_single_secondary_reset"] = 0,
            ["override_multi"] = 0,
            ["override_multi_primary"] = 0,
            ["override_multi_primary_ms"] = 0,
            ["override_multi_secondary"] = 0,
            ["override_multi_secondary_ms"] = 0,
            ["override_multi_primary_reset"] = 0,
            ["override_multi_secondary_reset"] = 0,
            ["use_slayer_swap"] = 0,
            ["use_slayer_talisman"] = 0,
            ["attackrange"] = 0,
            ["nearbyrange"] = 0,
            ["honordistance"] = 10,
            ["use_arrows"] = 0,
            ["use_bandages"] = 0,
            ["use_vampiricembrace"] = 0,
        };
        static readonly Option[] Options = {
            new Option("Main", "Messages", "use_messages", "if you want to see overhead messages for most actions", "", 0, false, "", 0),
            new Option("Main", "AttackBlue", "attack_blues", "if you want attack blue mobs", "", 0, false, "", 0),
            new Option("Main", "AttackRedHumans", "attack_red_humans", "if you want attack red humans. If there are any red players around and you dont want to attack them disable this feature", "", 0, false, "", 0),
            new Option("Main", "Blue changelings", "attack_blue_changelings", "sometimes changelings will mimic you and get blue. If you hunt them in the Twisted Weald activate this feature", "", 0, false, "", 0),
            new Option("Main", "BagOfSending", "use_bagofsending", "At 95% carry weight, bank the largest gold stack, including during combat. Gold only. Open nested bags so Razor can see their contents.", "", 0, false, "", 0),
            new Option("Main", "Artifacts to bag", "use_move_artis", "Move named artifacts from anywhere in your backpack to a selected loot bag. Enabling asks you to target the bag and saves it to the current profile.", "", 0, false, "", 0),
            new Option("Main", "TrappedCrate", "use_trappedcrate", "if you use a Trapped Crate (really useful when paralyzed)", "", 0, false, "", 0),
            new Option("Main", "TownBuff", "use_townbuff", "if you use the Town Buff (City Trade Deal) it will check if its active", "", 0, false, "", 0),
            new Option("Main", "Legendary alert", "use_checkforlegendaries", "if you have 120 Lore & Tame (real skills not necessary) you have a chance of spawning a legendary pet in certain areas. This feature will make an annoying sound and overhead text when a legendary spawns", "", 0, false, "", 0),
            new Option("Main", "Rare alert", "use_checkforraremobs", "this will show an overhead message if there is an rare mob (with purple Rare tag) nearby)", "", 0, false, "", 0),
            new Option("Main", "StopWhenRare", "use_stopwarwhenrare", "this will stop the attack script if there is an rare mob nearby", "", 0, false, "", 0),
            new Option("Main", "DistanceMarker", "use_distancemarker", "if you want to use Distance Markers. It will show colored triangles over the mobs if you are in attack range or not", "", 0, false, "", 0),
            new Option("Main", "Blue markers", "use_bluemarkermode", "if use Distance Markers and want to use blue triangles (1-3) instead of colored ones. Better vision for visually impaired players.", "", 0, false, "", 0),
            new Option("Main", "Dress List", "use_dresslist", "Maintain the per-character Razor Enhanced Dress List named below. Enter and save its exact name before enabling.", "", 0, false, "", 0),
            new Option("Main", "Ignore Target", "ignoretarget", "Target one specific mobile. Its serial is ignored immediately and saved for this character.", "", 0, false, "", 0),
            new Option("Main", "Attack List", "attacklisttarget", "Select one mobile to add to normal combat even if ignored. Select it again to remove it. Saved per character.", "", 0, false, "", 0),
            new Option("Main", "Unignore Target", "unignoretarget", "Target a previously ignored mobile to remove its permanent per-character ignore.", "", 0, false, "", 0),
            new Option("Magic", "CheckArcaneFocus", "use_arcanefocus", "Even with 0 SW you can use Arcane Focus to get +6 STR for 2 hours. This will check if you have Arcane Focus", "Spellweaving", 0, false, "", 0),
            new Option("Magic", "SummonFeys", "use_summonfeys", "If you use the feys as tanks (really funny) use this feature. It will automatically cast them when they have died", "Spellweaving", 38, false, "", 0),
            new Option("Magic", "Mana Shield", "use_mana_shield", "Keep Mana Shield active. It can absorb incoming damage using mana. Requires 90 base Spellweaving and active Spellweaving Mastery.", "Spellweaving", 90, true, "", 0),
            new Option("Magic", "Summon Reaper", "use_summon_reaper", "Place a stationary Reaper beside the current mob within 10 tiles. Requires four free follower slots, 90 base Spellweaving, and active Spellweaving Mastery.", "Spellweaving", 90, true, "", 0),
            new Option("Magic", "ImmolatingWeapon", "use_immolatingweapon", "this feature will cast Immolating Weapon regularly(adding some fire dmg to your weapon)", "Spellweaving", 0, false, "", 0),
            new Option("Magic", "AttuneWeapon", "use_attuneweapon", "this feature will cast Attunement to have a (depleting) shield against physical damage", "Spellweaving", 0, false, "", 0),
            new Option("Magic", "GiftOfLife", "use_giftoflife", "Keep Gift of Life active on yourself outside combat. Requires 38 Spellweaving.", "Spellweaving", 38, false, "", 0),
            new Option("Magic", "GiftOfRenewal", "use_giftofrenewal", "Cast Gift of Renewal on yourself outside combat for healing over time. 180s between attempts.", "Spellweaving", 0, false, "", 0),
            new Option("Magic", "Thunderstorm", "use_thunderstorm", "this feature will cast Thunderstorm if there are more than 3 mobs in Thunderstorm range, but not in melee range", "Spellweaving", 0, false, "", 0),
            new Option("Fight", "EnemyOfOne", "use_eoo", "Cast Enemy of One for a single mob type. Reset a mismatched buff and turn it off for mixed groups.", "Chivalry", 45, false, "", 0),
            new Option("Fight", "DivineFury", "use_df", "this feature will cast / check for Divine Fury before you attack mobs", "Chivalry", 25, false, "", 0),
            new Option("Fight", "DF Low Stam", "use_df_lowstam", "Opt in to Divine Fury when stamina is below the saved threshold. Independent of DivineFury before attacks.", "Chivalry", 25, false, "", 0),
            new Option("Fight", "ConsWeap", "use_cw", "this feature will cast / check for Consecrated Weapon before you attack mobs", "Chivalry", 15, false, "", 0),
            new Option("Fight", "Holy Light", "use_holylight", "Cast Holy Light when at least 3 mobs are within its 3-tile radius. If Mirror Image is enabled, waits for 3 occupied follower slots. Suppressed during Blood Oath.", "Chivalry", 55, false, "", 0),
            new Option("Fight", "Honor", "use_honor", "if you want to honor your mobs (either for Honor Taming or Bushido Perfection system)", "Bushido", 0, false, "", 0),
            new Option("Fight", "CounterAttack", "use_ca", "if you want to use Counter Attack (needs Bushido & Parry)", "Parry", 10, false, "", 0),
            new Option("Fight", "RemoveCurse", "use_removecurse", "this feature will cast Chiv Remove Curse if there are no mobs in range (6) or if you are cursed with Blood Oath", "Chivalry", 5, false, "", 0),
            new Option("Fight", "RemovePoison", "use_removepoison", "this feature will cast Chiv Remove Poison if there are no mobs in range (6)", "Chivalry", 5, false, "", 0),
            new Option("Fight", "Confidence", "use_confidence", "Cast Confidence at 90% HP or lower, while Confidence and Evasion are inactive.", "Bushido", 25, false, "", 0),
            new Option("Fight", "Evasion", "use_evasion", "this feature will cast Evasion if you are hit", "Bushido", 60, false, "", 0),
            new Option("Fight", "CloseWounds", "use_closewounds", "this feature will cast Chiv Close Wounds if there are no mobs in range (6)", "Chivalry", 0, false, "", 0),
            new Option("Fight", "MomentumStrike", "use_momentumstrike", "Use Momentum Strike against multiple mobs when Specials OFF is active. With weapon specials enabled, use it during their cooldown or as a low-mana fallback. Never replaces an active or pending weapon special.", "Bushido", 70, false, "", 0),
            new Option("Fight", "LightningStrike", "use_lightningstrike", "With one mob, use Lightning Strike whenever it is enabled if Specials OFF is active. With weapon specials enabled, use it during their cooldown or as a low-mana fallback. Never replaces an active or pending combat move.", "Bushido", 50, false, "", 0),
            new Option("Fight", "Specials OFF", "disable_weaponspecials", "Disable automatic primary and secondary weapon abilities, including Feint and Whirlwind. Enabled Lightning Strike becomes the normal single-target attack instead of a low-mana fallback. Focus Attack, Death Strike, Momentum Strike, Onslaught, and other spell-based attacks remain available.", "", 0, false, "", 0),
            new Option("Fight", "Onslaught", "use_onslaught", "this feature will use the Swords Mastery Onslaught on mobs, but only if you not one/two-hit them", "Swordsmanship", 90, false, "", 0),
            new Option("Fight", "HonorableExec", "use_he", "Bushido Honorable Execution as finisher — fires only when nearest is at killshot HP (default <=15% bar). On kill: -resist self-debuff suppressed, +HCI/SSI buff ~20s for next mob.", "Bushido", 25, false, "", 0),
            new Option("Fight", "Mirror Image", "use_mirrorimage", "Cast Mirror Image while a mob is within AttackRange, including adjacent enemies, and fewer than 3 follower slots are occupied. Stops at 3 occupied slots; cannot cast while mounted.", "Ninjitsu", 20, false, "", 0),
            new Option("Fight", "Release Mirror", "use_releasemirrorimage", "At exactly 4 occupied follower slots, release one verified Mirror Image only while an attackable mob is within AttackRange. Never releases without a nearby mob, preventing accidental bleed damage.", "Ninjitsu", 20, false, "", 0),
            new Option("Fight", "White Tiger Form", "use_whitetigerform", "Maintain Ninjitsu Mastery White Tiger Form with 120 Ninjitsu and 120 Stealth. Requires the Ninjitsu mastery path and dismounts you.", "Ninjitsu", 120, false, "Stealth", 120),
            new Option("Fight", "Death Strike", "use_deathstrike", "Use Death Strike instead of weapon abilities and other combat special moves. Enabling it disables Focus Attack and Backstab Loop.", "Ninjitsu", 85, false, "", 0),
            new Option("Fight", "Focus Attack", "use_focusattack", "Use Focus Attack instead of weapon abilities and other combat special moves. Melee weapon only; no shield. Enabling it disables Death Strike and Backstab Loop.", "Ninjitsu", 30, false, "", 0),
            new Option("Fight", "Backstab Loop", "use_backstab", "Cycle Shadow Strike, take one walking Stealth step while staying beside the locked target, Backstab, then five seconds of visible filler combat. With Smoke/Egg Bombs enabled, a backpack bomb can hide you after Shadow Strike is unavailable or misses, and can run the cycle without a Shadow Strike weapon. Requires 30 real Hiding. Enabling this disables Death Strike and Focus Attack.", "Ninjitsu", 40, false, "Stealth", 80),
            new Option("Fight", "Smoke/Egg Bombs", "use_smokebombs", "Use an Egg Bomb or Smoke Bomb (item 0x2808/0x2809) from the backpack as a Backstab hiding fallback. Shadow Strike remains preferred. Bombs are only used with Backstab Loop and a locked nearby target; if no bomb is found, the normal combat loop continues.", "Ninjitsu", 50, false, "", 0),
            new Option("Fight", "CurseWeapon", "use_curseweapon", "this feature will use Necromancy Cursed Weapon to gain addional 50% Life Leech when you are low on HP", "Necromancy", 0, false, "", 0),
            new Option("Fight", "Flaming Shot", "use_flaming_shot", "Cast Flaming Shot at the current mob within 10 tiles. Requires 90 base Archery, active Archery Mastery, and a bow or crossbow. Uses normal cast recovery.", "Archery", 90, true, "", 0),
            new Option("Fight", "PlayingTheOdds", "use_playingtheodds", "this feature will use the Archery Mastery Playing the Odds to buff your allies and pets, but lower the attack range", "Archery", 90, false, "", 0),
            new Option("Fight", "CheckBandages", "use_bandages", "this feature will check if you have enough bandages with you", "", 0, false, "", 0),
            new Option("Fight", "CheckArrows", "use_arrows", "this feature will check if you have enough arrows with you", "Archery", 40, false, "", 0),
            new Option("Fight", "VampiricEmbrace", "use_vampiricembrace", "this feature will check if you have Vampiric Embrace", "Necromancy", 99, false, "", 0),
            new Option("Fight", "Attack Lighthouses", "use_attack_lighthouses", "Attack Plunder Beacons and Blackthorn lighthouses within AttackRange when no hostile mobs are in range. Includes damaged graphics. Requires Attack On; saved per character.", "", 0, false, "", 0),
            new Option("Fight", "Move Closer Msg", "use_move_closer_message", "Melee only: show move closer after the nearest mob stays 2-3 tiles away for one second. Repeats every three seconds; saved per character.", "", 0, false, "", 0),
            new Option("Fight", "Auto Move Closer", "use_auto_move_closer", "Melee only: approach the selected mob from 2-3 tiles away, one pathfinding step at a time. Stops within one tile. Off by default; saved per character.", "", 0, false, "", 0),
            new Option("Pots", "PotRefresh", "use_pot_refresh", "Auto-quaff Greater Refresh when stam below threshold (critical for archer swing speed). 10s pot cooldown respected.", "", 0, false, "", 0),
            new Option("Pots", "PotCure", "use_pot_cure", "Auto-quaff Greater Cure when poisoned AND not enough mana for Chiv Cleanse by Fire. 10s cooldown.", "", 0, false, "", 0),
            new Option("Pots", "PotApple", "use_pot_apple", "Use Enchanted Apple (item 0x2FD8) only for Blood Oath (60s cooldown), then use Remove Curse when clear if the curse persists. Never consumes apples for other curses.", "", 0, false, "", 0),
            new Option("Pots", "Emergency heal", "use_pot_heal_emergency", "Auto-quaff Greater Heal pot at very low HP as VE-leech fallback. Opt-in: VE usually covers. 10s cooldown.", "", 0, false, "", 0),
            new Option("Pots", "PetSync", "use_pet_sync", "Issue 'all kill' to pets/summons whenever the player target changes. Throttled (no spam on same target). For tamers and fey/EV builds.", "", 0, false, "", 0),
            new Option("Pots", "SmartTarget", "use_smart_target", "Prioritize paragons and configured casters or healers. Edit CasterIds and HealerIds to match your shard.", "", 0, false, "", 0),
            new Option("Pots", "SmartSpecials", "use_smart_specials", "Context-aware single-target weapon special slot: Mortal Strike on paragons/healers, Paralyzing/Concussion Blow on casters, Armor Ignore as Onslaught finisher. Falls back to weapon's configured singleenemyspecial. Tune CasterIds and HealerIds in the script.", "", 0, false, "", 0),
            new Option("Pots", "SlayerWeapSwap", "use_slayer_swap", "Auto-equip the matching slayer WEAPON for the current target group (Undead/Repond/Arachnid/Reptile/Demon/Elemental/Fey/Eodon). Register and manually equip weapons on the Slayer tab.", "", 0, false, "", 0),
            new Option("Pots", "SlayerTalisman", "use_slayer_talisman", "Auto-equip the matching slayer TALISMAN for the current target group. Register and manually equip talismans on the Slayer tab.", "", 0, false, "", 0),
        };

        // Preserve unrecognized settings so the same profile can still be opened in Python.
        sealed class Settings
        {
            readonly string file, sets;
            public readonly JObject Data, Slayers;
            public readonly HashSet<int> Ignore, Include;
            public readonly HashSet<string> Names, Summons;
            public readonly Dictionary<string,int> Values = new(Defaults);
            public int this[string key] { get => Values[key]; set => Values[key] = value; }
            public bool On(string key) => Values.TryGetValue(key, out int v) && v == 1;
            public string DressName { get => (string)Data["dresslist_name"] ?? ""; set => Data["dresslist_name"] = value; }
            public JArray List(string kind) => (JArray)Slayers[kind];

            public Settings(string dir, int player, bool ranged)
            {
                string suffix = "_" + player.ToString("X8") + ".json";
                file = Path.Combine(dir, "AttackScript_settings" + suffix);
                sets = Path.Combine(dir, "AttackScript_SlayerSets" + suffix);
                Data = Read(file, Path.Combine(dir, "AttackScript_settings.json"));
                Slayers = Read(sets, Path.Combine(dir, "AttackScript_SlayerSets.json"));
                foreach (string k in new[]{"weapons","talismans"})
                    if (!(Slayers[k] is JArray)) Slayers[k] = new JArray();
                Ignore = new(Data["ignored_mob_serials"]?.Values<int>() ?? Enumerable.Empty<int>());
                Include = new(Data["attack_list_serials"]?.Values<int>() ?? Enumerable.Empty<int>());
                Names = new(Data["ignored_mob_names"]?.Values<string>() ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
                Summons = new(Data["ignored_summon_names"]?.Values<string>() ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
                Summons.UnionWith(new[]{"a reaper","a rising colossus","a nature's fury","a blade spirit"});
                this["attackrange"] = ranged ? 16 : 10;
                this["nearbyrange"] = ranged ? 10 : 1;
                this["use_arrows"] = Skill("Archery") >= 40 ? 1 : 0;
                this["use_vampiricembrace"] = Skill("Necromancy") >= 99 ? 1 : 0;
                this["use_bandages"] = Math.Max(Skill("Healing"),Skill("Veterinary")) > 30 ? 1 : 0;
                if (int.TryParse((string)Data["weapon_special_cooldown_seconds"], out int sec))
                    this["weapon_special_cooldown_ms"] = Math.Max(0, sec * 1000);
                foreach (string key in Defaults.Keys)
                    if (int.TryParse((string)Data[key], out int v)) this[key] = Math.Max(0, v);
            }

            static JObject Read(string file, string legacy)
            {
                if (!File.Exists(file)) file = legacy;
                return File.Exists(file) ? JObject.Parse(File.ReadAllText(file)) : new JObject();
            }
            static void Write(string file, JObject obj)
            {
                string temp = file + ".tmp";
                File.WriteAllText(temp, obj.ToString(Formatting.Indented));
                if (File.Exists(file)) File.Replace(temp, file, null);
                else File.Move(temp, file);
            }
            public void SaveSets() => Write(sets, Slayers);
            public void Save()
            {
                foreach (var kv in Values) Data[kv.Key] = kv.Value;
                Data["ignored_mob_serials"] = new JArray(Ignore.OrderBy(i => i));
                Data["attack_list_serials"] = new JArray(Include.OrderBy(i => i));
                Write(file, Data);
            }
        }

        Settings cfg;
        GumpManager ui;
        bool active = true, ranged;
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
            string name = "AttackScript_settings_" + serial.ToString("X8") + ".json";
            return File.Exists(Path.Combine(folder,name)) || !File.Exists(Path.Combine(root,name)) ? folder : root;
        }

        public void Run()
        {
            int serial = Player.Serial;
            ranged = Skill("Archery") >= 40 || Skill("Throwing") >= 40;
            cfg = new Settings(SettingsFolder(serial), serial, ranged);
            buffs.UnionWith(Player.Buffs);
            foreach (int id in cfg.Ignore) Misc.IgnoreObject(id);
            foreach (var option in Options) if (!option.Available()) unavailable.Add(option.Key);
            SetupSkills();
            ui = new GumpManager(this);
            Say("Ultimate Dexxer " + Version + " by Mike|Walker");
            Misc.SetSharedValue("activeattack", 1);
            Misc.SetSharedValue("attack_gump_targeting", 0);
            Misc.SetSharedValue("attack_cursor_owner", "");
            journalTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
            try
            {
                ui.Draw();
                int errors = 0;
                while (Player.Serial == serial)
                {
                    try
                    {
                        ui.Poll();
                        SyncAttack();
                        PollSelection();
                        if (!Player.IsGhost && Player.Backpack != null) Tick();
                        else Publish(0, false);
                        errors = 0;
                    }
                    catch (Exception ex)
                    {
                        if (++errors == 1) Say("Dexxer: " + ex.Message, 33);
                        if (errors >= 10) throw;
                    }
                    Misc.Pause(100);
                }
            }
            finally
            {
                Publish(0, false);
                Misc.SetSharedValue("activeattack", 0);
                Misc.SetSharedValue("attack_gump_targeting", 0);
                Misc.SetSharedValue("attack_cursor_owner", "");
                Gumps.CloseGump(GumpManager.Id);
            }
        }

        void SyncAttack()
        {
            bool enabled = Convert.ToInt32(Misc.ReadSharedValue("activeattack")) == 1;
            if (enabled == active) return;
            SetActive(enabled);
            ui.Redraw();
        }
        void SetActive(bool enabled)
        {
            active = enabled;
            Misc.SetSharedValue("activeattack", active ? 1 : 0);
            if (!active)
            {
                ClearMove();
                if (Player.WarMode) Player.SetWarMode(false);
                Publish(0, false);
                lastAttack = 0;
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
            public const uint Id = 947566;
            readonly Dexxer engine;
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
                new("Moonforge", "Obsidian, ice and silver", 30546, 88, 1153, 68, 30547, 0x26C1),
                new("Dragonfire", "Iron, amber and ember", 5054, 53, 1153, 43, 5058, 0x0F45),
                new("Verdant Oath", "Stone, jade and gold", 9270, 68, 1153, 53, 9274, 0x13B0),
                new("Astral Veil", "Slate, orchid and frost", 2620, 1165, 1153, 88, 2624, 0x26C3)
            };
            static readonly string[] tabs = { "Main", "Fight", "Magic", "Pots", "Slayer", "Themes" };
            Theme theme;
            string tab = "Main";
            bool compact, deleting;
            int page;
            GD gd;
            readonly List<Action> actions = new();
            public GumpManager(Dexxer d)
            {
                engine = d;
                theme = themes.FirstOrDefault(t => t.Name == (string)S.Data["dexxer_theme"]) ?? themes[0];
                compact = (bool?)S.Data["dexxer_compact"] ?? false;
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
            void Rule(int y) => Gumps.AddImageTiled(ref gd, 13, y, 366, 2, theme.Rule);
            void Field(int x, int y, int width, int id, string value)
            {
                Gumps.AddImageTiled(ref gd, x, y, width, 20, 2624);
                Gumps.AddTextEntry(ref gd, x + 3, y, width - 6, 20, 88, id, value);
            }
            string Text(int id) => (Gumps.GetTextByID(gd,id) ?? "").Trim();
            void Check(int x, int y, int id, string key) =>
                Gumps.AddCheck(ref gd,x,y,210,211,S.On(key),id);
            void Resize()
            {
                compact = !compact;
                S.Data["dexxer_compact"] = compact;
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
                var rows = Options.Where(o => o.Tab == tab && !engine.unavailable.Contains(o.Key))
                                  .OrderBy(o => o.Label).ToArray();
                int top = tab switch { "Main" => 205, "Fight" => 160, "Magic" => 108, "Pots" => 160, _ => 86 };
                int height = tab switch {
                    "Themes" => 346, "Overrides" => 324, "Slayer" => 460,
                    _ => top + ((rows.Length + 1) / 2) * 24 + 44
                };
                Gumps.AddBackground(ref gd,0,0,compact ? 224 : 392,compact ? 48 : height,theme.Frame);
                Gumps.AddAlphaRegion(ref gd,8,8,compact ? 208 : 376,compact ? 32 : height - 16);
                Label(15,13,compact ? "Dexxer" : "Dexxer  /  Mike|Walker",theme.Accent);
                Button(compact ? 76 : 183,13,engine.active ? "Attack ON" : "Attack OFF",
                       () => engine.SetActive(!engine.active),engine.active ? theme.On : 33,"Toggle automatic attacks");
                Button(compact ? 176 : 298,13,compact ? "+" : "Minimize",Resize,theme.Accent,
                       compact ? "Restore full controls" : "Keep combat running in compact mode");
                if (!compact)
                {
                    Rule(38);
                    int x = 13;
                    foreach (string t in tabs)
                    {
                        Button(x,46,t,() => { tab = t; page = 0; deleting = false; },
                            t == tab || (t == "Fight" && tab == "Overrides") ? theme.Accent : theme.Ink);
                        x += t == "Pots" ? 55 : t == "Slayer" ? 66 : 59;
                    }
                    Rule(71);
                    if (tab == "Themes") Themes();
                    else if (tab == "Slayer") Slayers();
                    else if (tab == "Overrides") Overrides();
                    else
                    {
                        Controls();
                        for (int i = 0; i < rows.Length; i++)
                        {
                            Option o = rows[i];
                            Button(15 + i%2*182,top+i/2*24,o.Label,() => {
                                    if (o.Key == "use_dresslist" && !S.On(o.Key) && Text(1) != "") S.DressName = Text(1);
                                    engine.Toggle(o.Key);
                                },
                                S.On(o.Key) ? theme.On : theme.Ink,o.Tip);
                        }
                        Rule(height-42);
                        Button(15,height-35,"Save settings",() => { S.Save(); Say("Character settings saved"); },theme.On);
                        Button(175,height-35,"Refresh",() => { });
                        Label(277,height-35,Version,theme.Accent);
                    }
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
                    Button(78,y+7,t.Name,() => { theme = t; S.Data["dexxer_theme"] = t.Name; S.Save(); },t.Accent);
                    Label(96,y+25,t.Detail,t.Ink);
                    Label(288,y+16,t == theme ? "Active" : "Select",t.On);
                    y += 55;
                }
            }
            void Range(int y, string key, string label, int max)
            {
                Label(16,y,label);
                Label(167,y,S[key].ToString(),theme.Accent);
                Button(223,y,"-",() => { S[key] = Math.Max(1,S[key]-1); S.Save(); });
                Button(289,y,"+",() => { S[key] = Math.Min(max,S[key]+1); S.Save(); });
            }
            void Number(int y, string label, string key, int min, int max = int.MaxValue)
            {
                Label(16,y,label);
                Field(174,y,94,1+y,S[key].ToString());
                Button(285,y,"Save",() => {
                    if (!int.TryParse(Text(1+y),out int n) || n < min || n > max) { Say("Invalid number",33); return; }
                    S[key] = n; S.Save();
                },theme.On);
            }
            void Controls()
            {
                if (tab == "Main")
                {
                    Range(80,"attackrange","Attack range",25);
                    Range(105,"honordistance","Honor range",12);
                    Range(130,"nearbyrange","Nearby range",25);
                    Label(16,158,"Dress list");
                    Field(99,158,168,1,S.DressName);
                    Button(285,158,"Save",() => {
                        if (Gumps.GetTextByID(gd,1) == null) { Say("No dress list text received",33); return; }
                        S.DressName = Text(1);
                        if (S.DressName == "") S["use_dresslist"] = 0;
                        S.Save();
                    },theme.On);
                    Rule(192);
                }
                if (tab == "Fight")
                {
                    Number(80,"Special CD (ms)","weapon_special_cooldown_ms",0);
                    Number(105,"DF Stam <","df_stam_threshold",1);
                    bool one = S.On("override_single"), many = S.On("override_multi");
                    string status = one && many ? "Single + Multi" : one ? "Single" : many ? "Multi" : "Off";
                    Button(15,131,"Special Overrides   /   " + status,() => tab = "Overrides",one || many ? theme.On : theme.Ink);
                }
                if (tab == "Magic") Number(80,"Fey followers","fey_threshold",1,5);
                if (tab == "Pots")
                {
                    Number(80,"Refresh below %","stam_pot_pct",1,100);
                    Number(105,"Heal below %","heal_pot_pct",1,100);
                    Number(130,"Quiver refill below","quiver_low_threshold",0);
                }
            }
            void Overrides()
            {
                Label(15,80,"Special Overrides",theme.Accent);
                Label(208,80,"CD (ms)",theme.Accent);
                Label(306,80,"Reset",theme.Accent);
                var keys = new Dictionary<int,string>();
                int y = 108;
                foreach (string mode in Modes)
                {
                    int id = mode == Modes[0] ? 10 : 13;
                    keys[id] = mode;
                    Check(15,y,id,mode);
                    Label(40,y,mode == Modes[0] ? "Single target" : "Multi target",theme.Accent);
                    foreach (string slot in Slots)
                    {
                        y += 25; id++;
                        string k = mode + "_" + slot;
                        keys[id] = k; keys[id+10] = k + "_reset";
                        Check(35,y,id,k);
                        Label(60,y,slot == "primary" ? "Primary" : "Secondary");
                        Field(205,y,86,id,S[k+"_ms"].ToString());
                        Check(318,y,id+10,k+"_reset");
                        Gumps.AddTooltip(ref gd,"Reset on each new target and open with this move. Primary wins ties.");
                    }
                    y += 34;
                }
                Label(16,273,"0 = no wait. Reset applies on target change.");
                Button(15,294,"Save",() => {
                    var updates = new Dictionary<string,int>();
                    foreach (var kv in keys)
                    {
                        updates[kv.Value] = gd.switches.Contains(kv.Key) ? 1 : 0;
                        if (kv.Key >= 20 || Modes.Contains(kv.Value)) continue;
                        if (!int.TryParse(Text(kv.Key), out int ms) || ms < 0) { Say("Use whole milliseconds",33); return; }
                        updates[kv.Value+"_ms"] = ms;
                    }
                    foreach (var kv in updates) S[kv.Key] = kv.Value;
                    S.Save(); tab = "Fight";
                },theme.On);
                Button(245,294,"Cancel",() => tab = "Fight");
            }
            void Slayers()
            {
                Label(15,81,"Target: " + engine.group,theme.Accent);
                Button(193,81,engine.hold == null ? "Auto" : "Hold / resume",() => engine.hold = null,theme.On);
                Button(15,109,"Weapon swap",() => engine.Toggle("use_slayer_swap"),S.On("use_slayer_swap") ? theme.On : theme.Ink);
                Button(193,109,"Talisman swap",() => engine.Toggle("use_slayer_talisman"),S.On("use_slayer_talisman") ? theme.On : theme.Ink);
                Button(15,136,"Add weapon",() => engine.Prompt("weapons"));
                Button(193,136,"Add talisman",() => engine.Prompt("talismans"));
                Rule(162);
                var entries = S.List("weapons").Concat(S.List("talismans")).ToList();
                page = Math.Min(page,Math.Max(0,(entries.Count-1)/10));
                int y = 172;
                foreach (JToken e in entries.Skip(10*page).Take(10))
                {
                    bool weapon = ReferenceEquals(e.Parent,S.List("weapons"));
                    string name = (weapon ? "W" : "T") + "   [" + (string)e["group"] + "]  " + (string)e["name"];
                    Button(15,y,name.Length > 41 ? name.Substring(0,39)+".." : name,() => {
                        if (deleting) { e.Remove(); S.SaveSets(); deleting = false; }
                        else engine.Equip((int)e["serial"],weapon,true);
                    },deleting ? 33 : (string)e["group"] == engine.group ? theme.On : theme.Ink,name);
                    y += 24;
                }
                Button(15,421,deleting ? "Cancel delete" : "Delete",() => deleting = !deleting,deleting ? 33 : theme.Ink);
                if (page > 0) Button(170,421,"Prev",() => page--);
                if (entries.Count > (page+1)*10) Button(265,421,"Next",() => page++);
            }
        }


        // Manual target prompts run outside the tick. Only the tick mutates settings.
        Task<int> selection;
        string selectionKind;
        void Toggle(string key)
        {
            if (key == "attacklisttarget" || key == "ignoretarget" || key == "unignoretarget" ||
                key == "use_move_artis" && !cfg.On(key))
            {
                Prompt(key);
                return;
            }
            if (key == "use_dresslist" && !cfg.On(key) && cfg.DressName == "")
            {
                Say("Save a dress list name first",33); return;
            }
            cfg[key] = cfg.On(key) ? 0 : 1;
            string[] ninja = { "use_backstab","use_deathstrike","use_focusattack" };
            if (cfg.On(key) && ninja.Contains(key))
            {
                foreach (string other in ninja) if (key != other) cfg[other] = 0;
                ClearMove();
            }
            if (key == "disable_weaponspecials" && cfg.On(key)) ClearMove();
            cfg.Save();
            Delay("scan",0);
        }
        void Prompt(string kind)
        {
            if (!CursorFree) { Say("Target cursor busy. Try again.",33); return; }
            selectionKind = kind;
            Misc.SetSharedValue("attack_gump_targeting",1);
            string prompt = kind switch {
                "weapons" => "Select slayer weapon", "talismans" => "Select slayer talisman",
                "use_move_artis" => "Select loot bag inside backpack",
                "ignoretarget" => "Select mob to ignore", "unignoretarget" => "Select mob to unignore",
                _ => "Select mob to add or remove from attack list"
            };
            selection = Task.Run(() => new Target().PromptTarget(prompt));
        }
        void PollSelection()
        {
            if (selection == null || !selection.IsCompleted) return;
            var task = selection; selection = null;
            Misc.SetSharedValue("attack_gump_targeting",0);
            int id = task.GetAwaiter().GetResult();
            if (id <= 0 || id == Player.Serial) return;
            string k = selectionKind;
            if (k == "weapons" || k == "talismans" || k == "use_move_artis")
            {
                Item item = Items.FindBySerial(id);
                if (item == null || item.Deleted) return;
                if (k == "use_move_artis")
                {
                    if (!item.IsContainer || !InPack(item)) { Say("Choose a bag in your backpack",33); return; }
                    cfg["lootbag_serial"] = id; cfg[k] = 1; cfg.Save();
                }
                else
                {
                    Items.WaitForProps(id,100);
                    string props = string.Join(" ",Items.GetPropStringList(id)).ToLowerInvariant();
                    string type = MatchGroup(props,SlayerProps);
                    JArray list = cfg.List(k);
                    list.FirstOrDefault(e => (int)e["serial"] == id)?.Remove();
                    list.Add(new JObject { ["serial"]=id, ["group"]=type, ["name"]=item.Name ?? id.ToString("X") });
                    cfg.SaveSets();
                    Say("Registered " + item.Name + " [" + type + "]");
                }
                ui.Redraw();
                return;
            }
            Mobile m = Mobiles.FindBySerial(id);
            if (m == null) return;
            if (k == "attacklisttarget")
            {
                if (cfg.Include.Remove(id)) Say("Removed from attack list: " + m.Name);
                else if (Live(m) && !Friend.IsFriend(id) && !Player.Pets.Any(p => p.Serial == id))
                { cfg.Include.Add(id); Say("Attack list: " + m.Name); }
                else { Say("Select a living enemy",33); return; }
            }
            else
            {
                var labels = cfg.Data["ignored_mob_labels"] as JObject ?? new JObject();
                if (k == "ignoretarget")
                {
                    cfg.Include.Remove(id); cfg.Ignore.Add(id); Misc.IgnoreObject(id);
                    labels[id.ToString()] = m.Name; Say("Ignored " + m.Name);
                }
                else { cfg.Ignore.Remove(id); Misc.UnIgnoreObject(id); labels.Remove(id.ToString()); Say("Unignored " + m.Name); }
                cfg.Data["ignored_mob_labels"] = labels;
            }
            cfg.Save(); Delay("scan",0);
        }

        string group = "none", hold;
        int equipId, equipStage, lastWeapon, otherHand;
        bool swappingWeapon, missing;
        string hand = "RightHand";
        Item current;
        Weapon weapon = Weapons[0];
        static string MatchGroup(string name, Dictionary<string,string[]> groups) =>
            groups.FirstOrDefault(pair => pair.Value.Any(name.Contains)).Key ?? "none";
        void Slayers(Mobile m)
        {
            string name = (m.Name ?? "").ToLowerInvariant();
            string type = null;
            if (cfg.Slayers["mob_overrides"] is JObject custom)
                type = (string)custom.Properties().FirstOrDefault(p => name.Contains(p.Name.ToLowerInvariant()))?.Value;
            string next = type ?? MatchGroup(name,SlayerMobs);
            if (next != group) Misc.SetSharedValue("slayer_target_group",next);
            group = next;
            if (hold == group) return;
            hold = null;
            if (equipId != 0 || Busy("swap") || Player.SpellIsEnabled("Onslaught")) return;
            foreach (bool w in new[]{true,false})
            {
                if (!Use(w ? "slayer_swap" : "slayer_talisman")) continue;
                var list = cfg.List(w ? "weapons" : "talismans");
                JToken e = list.FirstOrDefault(x => (string)x["group"] == group)
                        ?? list.FirstOrDefault(x => (string)x["group"] == "none");
                if (e != null && Equip((int)e["serial"],w,false)) { Delay("swap",3000); return; }
            }
        }
        bool Equip(int id, bool w, bool manual)
        {
            if (manual) hold = group;
            if ((w ? current : Layer("Talisman"))?.Serial == id) return false;
            if (!InPack(Items.FindBySerial(id)))
            {
                if (manual || Due("missingSlayer",10000)) Say("Slayer item missing",33);
                return false;
            }
            equipId = id; swappingWeapon = w; equipStage = 0;
            return true;
        }
        void Equipment()
        {
            Item right = Layer("RightHand"), left = Layer("LeftHand");
            current = right ?? left;
            if (current?.Serial == otherHand && current.Serial != lastWeapon) current = null;
            if (current != null)
            {
                hand = current == right ? "RightHand" : "LeftHand";
                otherHand = (current == right ? left : right)?.Serial ?? 0;
                lastWeapon = current.Serial;
                missing = false;
                weapon = Weapons.TryGetValue(current.ItemID,out var known) ? known : Weapons[0];
            }
            else if (!missing) { missing = true; Delay("grace",1200); }
            if (equipId != 0)
            {
                Timer.Create("attack_inventory_busy",1800);
                Item old = swappingWeapon ? current : Layer("Talisman");
                if (old?.Serial == equipId) { equipId = 0; return; }
                if (equipStage == 0)
                {
                    if (old != null) Player.UnEquipItemByLayer(swappingWeapon ? hand : "Talisman");
                    Delay("equip",600); equipStage++;
                }
                else if (!Busy("equip"))
                {
                    if (equipStage == 1 && InPack(Items.FindBySerial(equipId)))
                    { Player.EquipItem(equipId); Delay("equip",1500); equipStage++; }
                    else { Say("Equipment swap failed",33); equipId = 0; Delay("grace",1200); }
                }
            }
            else if (active && missing && lastWeapon != 0 && !Busy("grace") && Due("recover",1000) && InPack(Items.FindBySerial(lastWeapon)))
                Player.EquipItem(lastWeapon);
        }


        // Target scan, range-specific selection, Honor and cursor ownership.
        List<Mobile> cache = new();
        readonly HashSet<int> mimics = new();
        readonly Dictionary<int,int> distances = new();
        int lastAttack, focus, lastHits, lastDistance, stalled, honored, opening, petTarget;
        bool warning;
        int Range => cfg["attackrange"];
        int HonorRange => Math.Min(12,cfg["honordistance"]);
        List<Mobile> Scan()
        {
            if (Due("scan",200))
            {
                int radius = Math.Max(Range,Use("honor") ? HonorRange : 0);
                if (!ranged && (Use("move_closer_message") || Use("auto_move_closer"))) radius = Math.Max(radius,3);
                var filter = new Mobiles.Filter {
                    Enabled = true, RangeMax = radius, IsGhost = 0, IgnorePets = true,
                    Friend = 0, CheckIgnoreObject = true, CheckLineOfSight = true, Notorieties = new List<byte>{3,4,5,6}
                };
                if (cfg.On("attack_blues")) filter.Notorieties.Add(1);
                cache = new List<Mobile>();
                mimics.Clear();
                bool rare = Use("checkforraremobs") && Due("rare",2000);
                foreach (Mobile m in Mobiles.ApplyFilter(filter))
                {
                    if (!Live(m) || m.Serial == Player.Serial) continue;
                    if (rare && (Mobiles.GetPropStringByIndex(m,0) == "Rare" || Mobiles.GetPropStringByIndex(m,1) == "Rare"))
                    {
                        rare = false;
                        Say("Rare " + m.Name + " nearby!",33);
                        Mobiles.Message(m,68,"Rare pet!");
                        if (Use("stopwarwhenrare")) { SetActive(false); Misc.ScriptStopAll(false); return new(); }
                    }
                    string name = (m.Name ?? "").Trim();
                    if (cfg.Ignore.Contains(m.Serial) || IgnoredBodies.Contains(m.MobileID) || cfg.Names.Contains(name)
                        || m.Notoriety == 6 && (cfg.Summons.Contains(name) || m.IsHuman && !cfg.On("attack_red_humans"))) continue;
                    cache.Add(m);
                }
                if (cfg.On("attack_blue_changelings"))
                {
                    filter.Notorieties = new List<byte>{1}; filter.RangeMax = ranged ? 10 : 1;
                    foreach (var m in Mobiles.ApplyFilter(filter))
                        if (Live(m) && m.Name == Player.Name && m.Serial != Player.Serial && !cfg.Ignore.Contains(m.Serial))
                        {
                            mimics.Add(m.Serial);
                            if (cache.All(c => c.Serial != m.Serial)) cache.Add(m);
                        }
                }
                // Explicit targets bypass normal filters, but walls still block them.
                if (cfg.Include.Count > 0)
                {
                    var extra = new Mobiles.Filter { Enabled = true, CheckLineOfSight = true };
                    foreach (int id in cfg.Include)
                    {
                        var m = Mobiles.FindBySerial(id);
                        if (Live(m) && id != Player.Serial && Dist(m) <= radius && !Friend.IsFriend(id)
                            && !Player.Pets.Any(p => p.Serial == id) && !cache.Any(c => c.Serial == id))
                            extra.Serials.Add(id);
                    }
                    if (extra.Serials.Count > 0) cache.AddRange(Mobiles.ApplyFilter(extra).Where(Live));
                }
            }
            distances.Clear();
            foreach (var m in cache.Where(Live)) distances[m.Serial] = Dist(m);
            return cache.Where(m => distances.TryGetValue(m.Serial,out int d) && d >= 0)
                        .OrderBy(m => distances[m.Serial]).ToList();
        }
        int D(Mobile m) => distances[m.Serial];
        // Optional shard-specific mobile IDs, matching the original empty lists.
        static readonly HashSet<int> CasterIds = new(), HealerIds = new();
        static int Priority(Mobile m) => (m.YellowHits ? 100 : 0) +
            (CasterIds.Contains(m.MobileID) ? 500 : 0) + (HealerIds.Contains(m.MobileID) ? 300 : 0);
        Mobile Choose(List<Mobile> targets)
        {
            if (targets.Count == 0) { focus = 0; return null; }
            var pool = targets;
            if (!ranged && D(targets[0]) <= 1) pool = targets.Where(m => D(m) <= 1).ToList();
            var locked = pool.FirstOrDefault(m => m.Serial == ninjaTarget);
            if (locked != null && (!Player.Visible || Busy("stabLock"))) return locked;
            if (pool.Any(m => mimics.Contains(m.Serial))) pool = pool.Where(m => mimics.Contains(m.Serial)).ToList();
            if (ranged && Busy("stall") && pool.Count > 1) pool = pool.Where(m => m.Serial != stalled).ToList();
            var old = pool.FirstOrDefault(m => m.Serial == focus);
            var pick = Use("smart_target") ? pool.OrderBy(m => D(m) - Priority(m)).First() :
                !ranged && D(pool[0]) <= 1 ? pool.OrderBy(m => m.Hits).First() : pool[0];
            if (old != null)
            {
                if (old.Hits != lastHits || D(old) < lastDistance) Delay("progress",8000);
                if ((!ranged || D(old) <= D(pick)) && (!Use("smart_target") || Priority(old) >= Priority(pick))) pick = old;
                if (pick == old && pool.Count > 1 && !Busy("progress"))
                { stalled = old.Serial; Delay("stall",3000); pick = pool.First(m => m != old); }
            }
            if (focus != pick.Serial) Delay("progress",8000);
            focus = pick.Serial; lastHits = pick.Hits; lastDistance = D(pick);
            return pick;
        }

        string cursor, flags;
        int cursorId;
        bool cursorUsed;
        bool CursorFree => selection == null && cursor == null && !cursorUsed && !Busy("cast")
            && !Target.HasTarget() && !Timer.Check("attack_external_target_busy");
        bool Request(string kind, int id, Action send, int timeout)
        {
            if (!CursorFree) return false;
            cursor = kind; cursorId = id; cursorUsed = true;
            Misc.SetSharedValue("attack_cursor_owner",kind);
            Delay("cursor",timeout); Delay("cleanup",timeout + 1000);
            send(); ServiceCursor();
            return true;
        }
        void Release()
        {
            cursor = null; cursorUsed = true;
            Misc.SetSharedValue("attack_cursor_owner","");
        }
        void ServiceCursor()
        {
            bool external = selection != null || Timer.Check("attack_external_target_busy");
            if (cursor == null)
            {
                if (external || !active || !Target.HasTarget()) { flags = null; return; }
                string f = Target.HasTarget("Beneficial") ? "B" : Target.HasTarget("Harmful") ? "H" : "N";
                if (flags != f) { flags = f; Delay("watch",3000); }
                else if (!Busy("watch")) { Target.Cancel(); flags = null; cursorUsed = true; Log("Cleared stuck target cursor"); }
                return;
            }
            flags = null;
            bool self = cursor == "giftoflife" || cursor == "giftofrenewal";
            bool mastery = cursor == "reaper" || cursor == "flaming_shot";
            if (!Busy("cleanup")) { Release(); return; }
            if (!Busy("cursor") && !Target.HasTarget() && cursor == "pet") { Release(); return; }
            if (external || !Target.HasTarget()) return;
            if (self != Target.HasTarget("Beneficial") ||
                ((mastery || cursor == "bag") && !Target.HasTarget("Neutral"))) return;
            Mobile m = self || cursor == "bag" ? null : Mobiles.FindBySerial(cursorId);
            bool valid = self ? !Oath : cursor == "bag" ? Use("bagofsending") && SendableGold(Items.FindBySerial(cursorId)) :
                active && Live(m) && !Oath && Dist(m) >= 0 && (cursor switch {
                    "honor" => Use("honor") && m.HitsMax > 0 && m.Hits == m.HitsMax && Dist(m) <= HonorRange,
                    "pet" => Use("pet_sync") && Dist(m) <= Range,
                    _ => Use(cursor == "reaper" ? "summon_reaper" : "flaming_shot") && Dist(m) <= 10
                });
            if (!Busy("cursor") || !valid) { if (!self) Target.Cancel(); Release(); return; }
            if (cursor == "reaper")
            {
                var t = m.Position; var p = Player.Position;
                int dx = Math.Sign(p.X-t.X), dy = Math.Sign(p.Y-t.Y);
                if (dx == 0 && dy == 0) dx = 1;
                else if (t.X+dx == p.X && t.Y+dy == p.Y) (dx,dy) = (-dy,dx);
                Target.TargetExecute(t.X+dx,t.Y+dy,t.Z);
            }
            else Target.TargetExecute(cursorId);
            if (Target.HasTarget()) return;
            if (cursor == "bag") { sentGold = cursorId; Delay("bag",3000); }
            if (cursor == "honor") { honored = cursorId; Log("Honor target sent: " + m.Name); }
            if (cursor == "pet") petTarget = cursorId;
            if (self || mastery) Delay("cast",Recovery);
            if (cursor == "flaming_shot") Delay("Flaming Shot",0);
            Release();
        }
        bool Honor(Mobile enemy, List<Mobile> all)
        {
            if (!active || !Use("honor") || Oath || all.Count == 0) return false;
            if (opening != 0 && enemy?.Serial != opening) opening = 0;
            if (Buff("Honored") && (honored == 0 || Live(Mobiles.FindBySerial(honored)))) return false;
            var inRange = all.Where(m => D(m) <= HonorRange && (!ranged || m.Serial != lastAttack && m.Serial != honored)).ToList();
            bool wait = ranged && enemy != null && D(all[0]) > 1 && inRange.Contains(enemy)
                && (enemy.HitsMax <= 0 || enemy.Hits == enemy.HitsMax);
            if (wait)
            {
                if (opening != enemy.Serial) { opening = enemy.Serial; Delay("opener",1000); }
                if (!Busy("opener")) { wait = false; inRange.Remove(enemy); }
            }
            Mobile stats = wait ? enemy : inRange.FirstOrDefault(m => m.HitsMax <= 0);
            if (stats != null && stats.HitsMax <= 0 && Due("stats",500)) Mobiles.WaitForStats(stats.Serial,0);
            Mobile pick = wait ? enemy : inRange.FirstOrDefault(m => m.HitsMax > 0 && m.Hits == m.HitsMax);
            if (pick != null && pick.HitsMax > 0 && pick.Hits == pick.HitsMax && CursorFree && Due("honor"+pick.Serial,1000))
                Request("honor",pick.Serial,() => Player.InvokeVirtue("Honor"),1000);
            return wait && honored != enemy.Serial;
        }
        static readonly string[] Directions = { "NorthWest","North","NorthEast","West","","East","SouthWest","South","SouthEast" };
        void Approach(Mobile m)
        {
            if (m == null || ranged || !active || D(m) <= 1 || D(m) > 3) { warning = false; return; }
            if (Use("move_closer_message"))
            {
                if (!warning) { warning = true; Delay("warn",1000); }
                else if (Due("warn",3000)) Say("move closer",33);
            }
            else warning = false;
            if (!Use("auto_move_closer") || !Player.Visible || Player.Paralized || Oath || Busy("cast") || !Due("step",250)) return;
            var p = Player.Position; var t = m.Position;
            var path = PathFinding.GetPath(t.X,t.Y,true);
            if (path == null || path.Count == 0 || path[0].X == t.X && path[0].Y == t.Y) return;
            int dx = path[0].X - p.X, dy = path[0].Y - p.Y;
            if (Math.Max(Math.Abs(dx),Math.Abs(dy)) == 1) Player.Run(Directions[4+dx+3*dy]);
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
        void Engage(int id, bool force = false)
        {
            if (id == lastAttack && Player.WarMode && Busy("keepalive") && !force) return;
            if (!Player.WarMode) Player.SetWarMode(true);
            Player.Attack(id); lastAttack = id;
            Delay("keepalive",1000);
        }


        // Weapon state and cooldowns. A request is not a hit. Record consumption
        // only after Razor clears the readied flag with the same weapon equipped.
        static readonly string[] Modes = { "override_single","override_multi" };
        static readonly string[] Slots = { "primary","secondary" };
        readonly Dictionary<string,long> used = new();
        int reduction, armedWeapon, armedTarget, onslaughtTarget, ninjaTarget;
        long lastSpecial = -10000000000L;
        bool primaryAllowed, secondaryAllowed, armed, secondary, mortal, stealthStep, stabSent;
        string armedKey;
        double lmc;
        bool Specials => !cfg.On("disable_weaponspecials") && current != null && !(equipId != 0 && swappingWeapon);
        bool Onslaught => Player.SpellIsEnabled("Onslaught") || Busy("block");
        void SetupSkills()
        {
            string[] skills = { "Swordsmanship","Mace Fighting","Fencing","Archery","Throwing" };
            double level = skills.Max(Skill);
            primaryAllowed = Skill("Tactics") >= 30 && level >= 70;
            secondaryAllowed = Skill("Tactics") >= 60 && level >= 90;
            double sum = skills.Concat(new[]{"Tactics","Parry","Lumberjacking","Stealth","Poisoning","Bushido","Ninjitsu"}).Sum(Skill);
            reduction = sum >= 300 ? 10 : sum >= 200 ? 5 : 0;
            lmc = Math.Min(40,Player.LowerManaCost)/100.0;
            if (Skill("Spellweaving") < 10) unavailable.UnionWith(new[]{"use_immolatingweapon","use_thunderstorm"});
            if (Player.GetRealSkillValue("Archery") < 90) unavailable.Add("use_playingtheodds");
            if (Skill("Bushido") < 40) unavailable.Add("use_ca");
            if (Player.GetRealSkillValue("Swordsmanship") < 90 || !Buff("Saving Throw")) unavailable.Add("use_onslaught");
        }
        int Cost(int mana) => (int)(mana*(1-lmc));
        int MoveCost(int mana) => (int)((mana-reduction)*((Buff("Mind Rot") ? 1.25 : 1)-lmc)) * (Busy("double") ? 2 : 1);
        void ClearMove()
        {
            armed = false; armedKey = null; mortal = false;
            if (Player.HasSpecial) Player.WeaponClearSA();
        }
        void TrackMove()
        {
            if (!armed) return;
            if (current?.Serial != armedWeapon || !Specials) { ClearMove(); return; }
            if (Player.HasSpecial) return;
            lastSpecial = Now;
            Delay("double",3000);
            if (armedKey != null) used[armedKey] = lastSpecial;
            if (mortal && armedTarget != 0) Delay("mortal"+armedTarget,12000);
            armed = false; armedKey = null; mortal = false;
        }
        void ResetForMob()
        {
            resetEnemy = 0;
            foreach (string mode in Modes)
                foreach (string slot in Slots)
                {
                    string key = mode + "_" + slot;
                    if (cfg.On(key+"_reset")) used.Remove(key);
                }
        }
        long Last(string key) => used.TryGetValue(key,out long ms) ? ms : -1;
        bool Allowed(bool second) => second ? secondaryAllowed : primaryAllowed;
        bool Ready(string key) => cfg.On(key) && (Last(key) < 0 || Now - Last(key) >= cfg[key+"_ms"]);
        IEnumerable<bool> Rotation(string mode, bool changed)
        {
            return new[]{false,true}.Where(s => Allowed(s) && Ready(mode+"_"+Slots[s ? 1 : 0]))
                .OrderByDescending(s => changed && cfg.On(mode+"_"+Slots[s ? 1 : 0]+"_reset"))
                .ThenBy(s => Last(mode+"_"+Slots[s ? 1 : 0]));
        }
        bool Arm(bool second, int id, string key = null, bool opener = false)
        {
            if (!Specials || !Allowed(second) || Onslaught || Player.Paralized) return false;
            string name = weapon.Move(second);
            bool timed = weapon.Mortal && second && key == null;
            if (timed && Busy("mortal"+id)) return false;
            if (Player.HasSpecial && armed && secondary == second && armedWeapon == current.Serial)
            { armedTarget = id; armedKey = key; mortal = timed; return true; }
            if (!opener && (Player.HasSpecial || Busy("arm") ||
                key == null && Now-lastSpecial < cfg["weapon_special_cooldown_ms"])) return false;
            if (Player.Mana < MoveCost(name == "Whirlwind" ? 15 : name == "Shadow Strike" ? 20 : 30)) return false;
            if (second) Player.WeaponSecondarySA(); else Player.WeaponPrimarySA();
            armed = Player.HasSpecial; secondary = second; armedKey = key;
            mortal = timed; armedTarget = id; armedWeapon = current.Serial;
            Delay("arm",800);
            Log(name ?? (second ? "Secondary" : "Primary"));
            return true;
        }
        void WeaponMove(Mobile m, string mode, bool changed)
        {
            if (!Specials) { ClearMove(); return; }
            int id = m.Serial;
            if (cfg.On(mode))
            {
                if (armed && (armedKey == null || !armedKey.StartsWith(mode+"_") || !Ready(armedKey))) ClearMove();
                foreach (bool second in Rotation(mode,changed))
                {
                    string key = mode + "_" + Slots[second ? 1 : 0];
                    if (Arm(second,id,key,changed && cfg.On(key+"_reset"))) return;
                }
                return;
            }
            if (armedKey != null) ClearMove();
            bool multi = mode == Modes[1];
            bool choice = multi ? weapon.Multi : weapon.Single;
            if (weapon.Mortal)
            {
                choice = secondaryAllowed && !Busy("mortal"+id);
                if (changed && !choice && armed && secondary) ClearMove();
            }
            else if (current.ItemID == 0x27A9 && !Busy("feint") && primaryAllowed)
            {
                if (Arm(false,id)) { Delay("feint",6000); Delay("block",1500); }
                return;
            }
            else if (!multi && Use("smart_specials"))
            {
                string preferred = m.YellowHits || HealerIds.Contains(m.MobileID) ? "Mortal Strike" :
                    CasterIds.Contains(m.MobileID) ? (weapon.Primary == "Paralyzing Blow" || weapon.Secondary == "Paralyzing Blow" ? "Paralyzing Blow" : "Concussion Blow") :
                    m.HitsMax > 0 && m.Hits <= m.HitsMax * .25 && onslaughtTarget == id ? "Armor Ignore" : "";
                if (weapon.Primary == preferred || weapon.Secondary == preferred) choice = weapon.Secondary == preferred;
            }
            if (!Allowed(choice)) choice = !choice;
            Arm(choice,id,null,changed && choice && weapon.Mortal);
        }
        void Prearm()
        {
            if (!active || !Specials || Oath || !Player.Visible || Player.HasSpecial || weapon.Mortal ||
                cfg.On(Modes[0]) || cfg.On(Modes[1]) || Use("backstab") || Use("deathstrike") || Use("focusattack")) return;
            Arm(weapon.Single,0);
        }
        void BloodOath(Mobile m, int count, string mode)
        {
            // The only permitted attack while cursed is a readied Whirlwind in a crowd.
            if (m != null && count > 2 && Specials)
            {
                bool second = weapon.Secondary == "Whirlwind";
                string key = cfg.On(mode) ? mode+"_"+Slots[second ? 1 : 0] : null;
                if (weapon.Move(second) == "Whirlwind" && (key == null || Ready(key)))
                {
                    if (Player.HasSpecial && (!armed || secondary != second)) ClearMove();
                    if (Arm(second,m.Serial,key) && Player.HasSpecial) { Engage(m.Serial); return; }
                }
            }
            ClearMove();
            if (Player.WarMode) Player.SetWarMode(false);
        }

        bool Backstab(Mobile m, int nearby)
        {
            if (!Use("backstab") || Skill("Stealth") < 80 || Player.GetRealSkillValue("Hiding") < 30 ||
                Skill("Ninjitsu") < 40 || D(m) > 1) return false;
            bool second = weapon.Secondary == "Shadow Strike";
            bool shadow = Specials && weapon.Move(second) == "Shadow Strike" && Allowed(second);
            bool smoke = Use("smokebombs") && Skill("Ninjitsu") >= 50;
            if (!shadow && !smoke) return false;
            ninjaTarget = m.Serial;
            int reserve = (int)(30*((Buff("Mind Rot") ? 1.25 : 1)-lmc));
            if (!Player.Visible)
            {
                if (!stealthStep)
                {
                    var p = Player.Position; var t = m.Position;
                    for (int i = 0; i < 9; i++)
                    {
                        int dx = i%3-1, dy = i/3-1;
                        if (i == 4 || Math.Max(Math.Abs(p.X+dx-t.X),Math.Abs(p.Y+dy-t.Y)) != 1) continue;
                        if (Player.Walk(Directions[i])) { stealthStep = true; Delay("stealth",600); break; }
                    }
                    return true;
                }
                if (!Busy("stealth") && (!stabSent || !Busy("stabRetry")) &&
                    Cast("N","Backstab",30,0,800))
                {
                    Engage(m.Serial,true); stabSent = true; Delay("stabRetry",1500);
                }
                return true;
            }
            if (stabSent) { Delay("stabLock",5000); Delay("filler",2000); }
            stabSent = stealthStep = false;
            if (Busy("stabLock"))
            {
                if (Busy("filler") && shadow && Player.Mana >= reserve+MoveCost(20)+MoveCost(30)
                    && (nearby > 1 || weapon.Move(!second) != "Whirlwind")) Arm(!second,m.Serial);
            }
            else if (shadow && !Busy("double") && Player.Mana >= reserve + MoveCost(20)) Arm(second,m.Serial);
            else if (smoke && !Busy("smoke") && Player.Mana >= reserve+10 && Due("bombScan",1000))
            {
                Item bomb = Find(0x2808) ?? Find(0x2809);
                if (bomb != null) { Items.UseItem(bomb); Delay("smoke",10000); return true; }
            }
            Engage(m.Serial);
            return true;
        }
        void Fight(Mobile m, int nearby, string mode)
        {
            bool changed = lastAttack != m.Serial;
            if (changed) Delay("first",2000);
            if (Backstab(m,nearby)) return;
            if (!Player.Visible && Use("backstab")) return;
            bool ninja = Use("deathstrike") || Use("focusattack");
            bool multi = nearby >= 2;
            if (current != null && !ninja && !Player.HasSpecial && !Busy("arm"))
            {
                if (!changed && Use("he") && D(m) <= 1 && m.Hits > 0 && m.Hits*100 <= m.HitsMax*cfg["he_killshot_pct"]
                    && !Buff("Honorable Execution") && Cast("B","Honorable Execution",25,250,1500)) Delay("block",1500);
                if (!multi && !changed && D(m) <= 1 && !Busy("first") && Use("onslaught") && !Onslaught &&
                    Player.Hits >= Player.HitsMax*.5 && (onslaughtTarget != m.Serial || !Busy("Onslaught")) &&
                    Cast("M","Onslaught",20,0,1300)) Delay("block",1300);
            }
            if (ninja && Player.HasSpecial) ClearMove();
            if (!ninja && !Onslaught && (nearby > 0 || ranged || changed)) WeaponMove(m,mode,changed);
            Engage(m.Serial);
            if (ninja)
            {
                string name = Use("deathstrike") ? "Death Strike" : "Focus Attack";
                if (!Player.SpellIsEnabled(name)) Cast("N",name,Use("deathstrike") ? 30 : 10,0,800);
            }
            else if (nearby > 0 && !Player.HasSpecial && !Busy("arm") && !Onslaught)
            {
                string name = multi ? "Momentum Strike" : "Lightning Strike";
                if (Use(multi ? "momentumstrike" : "lightningstrike") && !Buff(name) && !Player.SpellIsEnabled(name))
                    Cast("B",name,10,0,800);
            }
        }


        // One cast per tick. Weapon attacks and movement do not wait for cast timers.
        int Recovery => 100 + (6 - Math.Min(6,Player.FasterCastRecovery))*250;
        int CastTime(int ms, bool fast)
        {
            int fc = Buff("Protection") ? Player.FasterCasting - 2 : Math.Min(fast ? 4 : 2, Player.FasterCasting);
            return 350 + Math.Max(0,ms-fc*250);
        }
        bool Cast(string school, string name, int mana, int ms, int retry = 0, bool self = false)
        {
            int required = school == "N" && name != "Mirror Image" ?
                (int)(mana*((Buff("Mind Rot") ? 1.25 : 1)-lmc)) : Cost(mana);
            if (Busy("cast") || Busy(name) || Player.Paralized || Player.Mana < required ||
                cursor != null || selection != null || Timer.Check("attack_external_target_busy") || Target.HasTarget()) return false;
            switch (school)
            {
                case "C":
                    if (self) Spells.CastChivalry(name,(uint)Player.Serial,false);
                    else Spells.CastChivalry(name);
                    break;
                case "B": Spells.CastBushido(name,false); break;
                case "N": Spells.CastNinjitsu(name); break;
                case "M": Spells.CastMastery(name); break;
                case "W": Spells.CastSpellweaving(name); break;
                case "Necro": Spells.CastNecro(name); break;
                default: throw new ArgumentException(school);
            }
            Delay("cast",ms == 0 ? 100 : CastTime(ms,school == "C" || school == "W" || school == "B" || name == "Mana Shield")+Recovery);
            if (retry > 0) Delay(name,retry);
            Log(name);
            return true;
        }
        void Defense()
        {
            if (Busy("cast") || !Player.Visible) return;
            if (Use("evasion") && Player.Hits <= Player.HitsMax*.60 && !Buff("Confidence") && !Buff("Evasion"))
                Cast("B","Evasion",10,250,20000);
            if (Use("confidence") && Player.Hits <= Player.HitsMax*.90 && !Buff("Evasion") && !Buff("Confidence"))
                Cast("B","Confidence",10,250,4000);
            if (Use("df_lowstam") && Player.Stam < cfg["df_stam_threshold"] && !Buff("Divine Fury"))
                Cast("C","Divine Fury",15,1000);
        }
        void Heal()
        {
            if (Use("removepoison") && Player.Poisoned && !Buff("Bleed")) Cast("C","Cleanse by fire",10,1000,0,true);
            if (Use("removecurse") && !Player.Poisoned && !Buff("Bleed") && !Buff("Strangle") &&
                (Buff("Curse") || Buff("Clumsy") || Buff("Weaken") || Buff("Blood Oath") || Oath))
                Cast("C","Remove Curse",0,1500,0,true);
            if (!Oath && Use("closewounds") && Player.Hits <= Player.HitsMax*.70) Cast("C","Close Wounds",10,1500,0,true);
        }
        void Gift(string key, string name, int mana, int duration, int retry)
        {
            if (!Use(key) || Busy(key) || Buff(name) || !CursorFree || Player.Mana < Cost(mana)) return;
            int ms = CastTime(duration,true);
            if (Request(key,Player.Serial,() => Spells.CastSpellweaving(name),ms+1000))
            { Delay("cast",ms+Recovery); Delay(key,retry); Log(name); }
        }
        void Mastery(Mobile m, string key, string spell, int mana)
        {
            if (!Use(key) || !CursorFree || Busy(spell) || Player.Mana < Cost(mana) || D(m) > 10 || Oath) return;
            bool reaper = key == "summon_reaper";
            if (reaper ? Player.FollowersMax-Player.Followers < 4 : current == null) return;
            int ms = CastTime(2250,reaper);
            Delay(spell,8000);
            if (Request(reaper ? "reaper" : "flaming_shot",m.Serial,() => Spells.CastMastery(spell),ms+1250))
            { Delay("cast",ms+Recovery); Log(spell); }
        }
        static string CreatureName(string name)
        {
            string text = (name ?? "").Trim().ToLowerInvariant();
            foreach (string article in new[]{"a ", "an ", "the "})
                if (text.StartsWith(article, StringComparison.Ordinal))
                {
                    text = text.Substring(article.Length);
                    break;
                }
            return new string(text.Where(char.IsLetterOrDigit).ToArray());
        }

        static string EnemyBinding(BuffInfo info)
        {
            // The first hit binds the spell. Some Razor versions expose only
            // the formatted description, with the type after "anything except".
            if (info.DescriptionCliloc == 1075902) return "";
            var match = System.Text.RegularExpressions.Regex.Match(info.Description ?? "",
                @"(?i)\banything\s+except\s+([^.<\r\n]+)");
            if (match.Success && !match.Groups[1].Value.Contains("~")) return CreatureName(match.Groups[1].Value);
            if (info.DescriptionCliloc != 1075654) return "";
            var args = info.DescriptionArgs;
            return args != null && args.Count >= 2 ? CreatureName(args[1]) : "";
        }

        static bool EnemyMatches(string current, string bound)
        {
            // Cora's title may be separate from her mobile name.
            if (current == "cora" && bound == "corathesorceress") return true;
            if (bound == current || bound == current + "s" || bound == current + "es") return true;
            return current.EndsWith("y") && bound == current.Substring(0,current.Length-1)+"ies";
        }

        int resetEnemy;
        string previousBinding;
        long mismatchedBuffStart;
        void EnemyOfOne(Mobile target, List<Mobile> enemies)
        {
            const string spell = "Enemy Of One";
            if (Busy(spell) || Busy("cast")) return;
            bool single = enemies.Count(x => D(x)<=6) == 1 ||
                enemies.Where(x=>D(x)<=10).Select(x=>x.MobileID).Distinct().Count() <= 1;
            if (!Buff(spell))
            {
                if (single && (target.Notoriety != 5 || resetEnemy == target.Serial) && target.Hits > 15)
                    Cast("C",spell,20,500,2500);
                return;
            }
            if (!single)
            {
                resetEnemy = 0;
                Cast("C",spell,20,500,2500);
                return;
            }

            var info = Player.GetBuffInfo(spell, false);
            if (info == null) return;
            string bound = EnemyBinding(info);
            string current = CreatureName(target.Name);
            if (current.Length == 0 || bound.All(char.IsDigit)) return;
            if (EnemyMatches(current,bound)) { resetEnemy = 0; return; }

            // A boss's display name can differ from its server class. If a
            // fresh buff binds the same way, avoid toggling it in a loop.
            if (resetEnemy == target.Serial && previousBinding == bound && mismatchedBuffStart != info.StartTime) return;
            if (Cast("C",spell,20,500,2500))
            {
                resetEnemy = target.Serial;
                previousBinding = bound;
                mismatchedBuffStart = info.StartTime;
            }
        }

        bool guard;
        void SpellsTick(Mobile m, List<Mobile> enemies, bool nearby)
        {
            if (Busy("cast") || Player.Paralized || !Player.Visible || !CursorFree) return;
            if (!nearby) Heal();
            if (Oath) return;
            if (Use("mana_shield") && !Buff("Mana Shield")) Cast("M","Mana Shield",40,2250,8000);
            if (Use("curseweapon") && Player.Hits < Player.HitsMax*.50 && !Buff("Curse Weapon") &&
                (Player.SumAttribute("Lower Reagent Cost") >= 100 || Find(0x0F8A) != null))
                Cast("Necro","Curse Weapon",7,1000);
            if (m != null)
            {
                if (Use("eoo")) EnemyOfOne(m, enemies);
                if (Use("cw") && !Buff("Consecrate Weapon")) Cast("C","Consecrate Weapon",10,500);
                if (Use("df") && !Buff("Divine Fury")) Cast("C","Divine Fury",15,1000);
                if (Use("attuneweapon") && !Buff("Attunement")) Cast("W","Attune Weapon",24,1000,120000);
                if (Use("immolatingweapon")) Cast("W","Immolating Weapon",32,1000,20000);
                if (Use("ca") && !Buff("Confidence") && !Buff("Evasion") && !Buff("Counter Attack") && Player.Hits >= Player.HitsMax*.5)
                    Cast("B","Counter Attack",5,250);
                bool mirror = Use("mirrorimage") && Player.Followers < 3 && Player.Mount == null;
                if (mirror) Cast("N","Mirror Image",10,1500);
                if (!mirror && Use("holylight") && enemies.Count(x => D(x)<=3) >= 3) Cast("C","Holy Light",10,1750);
                if (Use("thunderstorm") && enemies.Count(x => D(x)>1 && D(x)<=9) > 3) Cast("W","Thunderstorm",32,1500);
                Mastery(m,"summon_reaper","Summon Reaper",50);
                if (Use("playingtheodds") && !Buff("Playing The Odds Debuff") && Player.Mount == null)
                    Cast("M","Playing The Odds",25,2250,30000);
                Mastery(m,"flaming_shot","Flaming Shot",30);
            }
            else if (!nearby)
            {
                Gift("giftoflife","Gift Of Life",70,4000,6000);
                Gift("giftofrenewal","Gift Of Renewal",24,3000,180000);
            }
            if (Use("summonfeys"))
            {
                if (Player.Followers >= cfg["fey_threshold"])
                {
                    if (guard) { Player.ChatSay("all guard me"); guard = false; }
                }
                else if (Cast("W","Summon Fey",10,1500)) guard = true;
            }
            if (Use("whitetigerform") && Skill("Stealth") >= 120 && !Buff("White Tiger Form"))
                Cast("M","White Tiger Form",10,2250,5000);
        }

        // Some Razor compiler profiles cannot resolve the generic queue type.
        static int TakeFirst(List<int> pendingIds)
        {
            int id = pendingIds[0];
            pendingIds.RemoveAt(0);
            return id;
        }

        readonly List<int> images = new();
        void ReleaseImage(bool combat)
        {
            if (!combat || !Use("releasemirrorimage") || Player.Followers != 4) { images.Clear(); return; }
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


        readonly Journal journal = new();
        double journalTime;
        void JournalTick()
        {
            foreach (var e in journal.GetJournalEntry(journalTime))
            {
                journalTime = Math.Max(journalTime,e.Timestamp);
                string text = (e.Text ?? "").ToLowerInvariant();
                if (text.Contains("you deliver an onslaught"))
                {
                    onslaughtTarget = lastAttack; Delay("Onslaught",6200); Delay("block",100);
                }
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
                if (Use("pot_apple")) Consume("apple",0x2FD8);
            }
            if (Use("pot_refresh") && Player.Stam*100 < Player.StamMax*cfg["stam_pot_pct"]) Consume("refresh",0x0F0B);
            if (Use("pot_cure") && Player.Poisoned && Player.Mana < Cost(10)) Consume("cure",0x0F07);
            if (Use("pot_heal_emergency") && Player.Hits*100 < Player.HitsMax*cfg["heal_pot_pct"]) Consume("heal",0x0F0C);
        }
        void Supplies()
        {
            if (!Due("supplies",4000)) return;
            if (Use("townbuff") && !Buff("City Trade Deal") && !Buff("City Trade Deal Buff")) Say("No Town Bonus!",33);
            if (Use("vampiricembrace") && !Buff("Vampiric Embrace")) Say("No Vampiric Embrace!",33);
            if (Use("arcanefocus") && Items.BackpackCount(0x3155,0) == 0) Say("No Arcane Focus!",33);
            if (Use("bandages"))
            {
                int count = Items.ContainerCount(Pack,0x0E21,-1,true);
                var belt = Layer("Waist");
                if (belt?.Name == "First Aid Belt") count += Items.ContainerCount(belt,0x0E21,-1,false);
                if (count < 100) Say(count + " bandages left",33);
            }
            if (!Use("arrows")) return;
            var quiver = Layer("Cloak");
            foreach (int id in new[]{0x0F3F,0x1BFB})
            {
                int count = Items.ContainerCount(Pack,id,0,true);
                if (quiver?.ItemID == 0x2B02)
                {
                    int stored = Items.ContainerCount(quiver,id,0,false);
                    if (stored < cfg["quiver_low_threshold"] && count > 0)
                    {
                        var ammo = Find(id);
                        if (ammo != null) Items.Move(ammo,quiver,Math.Min(500,ammo.Amount));
                    }
                    count += stored;
                }
                if (count > 0 && count < 100) Say(count + (id == 0x0F3F ? " arrows left" : " bolts left"),33);
            }
        }
        static IEnumerable<Item> BackpackItems()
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
                    yield return i;
                }
            }
        }

        int sentGold;
        static bool SendableGold(Item item) => item != null && item.ItemID == 0x0EED &&
            item.Hue == 0 && item.Amount > 0 && InPack(item);

        void SendGold(bool combat)
        {
            if (!Use("bagofsending") || Player.MaxWeight <= 0 || equipId != 0 ||
                Busy("move") || Busy("drink") || Timer.Check("attack_inventory_busy") || !CursorFree) return;
            bool heavy = Player.Weight >= Player.MaxWeight*.95;
            // Keep idle supply warnings separate so they never delay a new send.
            if (heavy ? !Due("bag",3000) : combat || !Due("bagCheck",10000)) return;

            if (heavy && sentGold != 0 && SendableGold(Items.FindBySerial(sentGold)) && Due("sendWarn",10000))
                Say("Gold still in backpack. Check bag charges and bank space.",33);
            sentGold = 0;
            Item bag = null, gold = null;
            int charges = -1;
            bool empty = false;
            foreach (var item in BackpackItems())
            {
                if (heavy && SendableGold(item) && (gold == null || item.Amount > gold.Amount)) gold = item;
                if (item.ItemID != 0x0E76) continue;
                var props = item.Properties;
                // The localized name and charge count have stable property IDs.
                if (!props.Any(p => p.Number == 1054104) && !item.IsBagOfSending &&
                    (item.Name ?? "").IndexOf("bag of sending",StringComparison.OrdinalIgnoreCase) < 0) continue;
                var count = props.FirstOrDefault(p => p.Number == 1060741);
                if (!int.TryParse(count?.Args, out int left)) left = -1;
                if (left == 0) { empty = true; continue; }
                if (bag == null || left > charges) { bag = item; charges = left; }
            }
            if (bag == null || (heavy && gold == null))
            {
                if (Due("bagWarn",10000))
                    Say(bag == null ? (empty ? "Bag of Sending: no charges left!" : "No Bag of Sending found!") :
                        "Bag of Sending: no gold found. Open nested bags.",33);
                return;
            }
            if (charges > 0 && charges < 4 && Due("bagWarn",10000))
                Say("Bag of Sending: " + charges + " charges left",33);
            if (heavy) Request("bag",gold.Serial,() => Items.UseItem(bag),4000);
        }
        readonly List<int> inspect = new(), move = new();
        static readonly (int X,int Y)[] offsets = { (0,0),(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1) };
        int chest, offset;
        static bool Heirloom(Item i) => i.ItemID == 0x2811 && i.Hue == 0 &&
            string.Equals(i.Name?.Trim(),"chest of heirlooms",StringComparison.OrdinalIgnoreCase);
        void Inventory()
        {
            if (equipId != 0 || cursor == "bag" || cursorUsed || Timer.Check("attack_inventory_busy")) return;
            if (Use("dresslist") && cfg.DressName != "" && Due("dress",2500))
            { Dress.ChangeList(cfg.DressName); Dress.DressFStart(); }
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
                foreach (var i in BackpackItems())
                    if (sort || i.ItemID == 0x2811) inspect.Add(i.Serial);
            }
            if (inspect.Count > 0 && chest == 0)
            {
                Item item = Items.FindBySerial(TakeFirst(inspect));
                if (InPack(item))
                {
                    if (string.IsNullOrEmpty(item.Name)) Items.WaitForProps(item.Serial,0);
                    if (Heirloom(item)) { chest = item.Serial; offset = 0; }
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

        void Tick()
        {
            buffs.Clear();
            buffs.UnionWith(Player.Buffs);
            cursorUsed = false;
            JournalTick();
            Equipment();
            TrackMove();
            ServiceCursor();
            Consumables();
            var all = Scan();
            var targets = all.Where(m => D(m) <= Range).ToList();
            Mobile enemy = active ? Choose(targets) : null;
            Item light = enemy == null ? Lighthouse() : null;
            bool combat = enemy != null || light != null;
            Publish(enemy?.Serial ?? 0, combat);
            int nearby = targets.Count(m => D(m) <= cfg["nearbyrange"]);
            string mode = Modes[nearby >= 2 ? 1 : 0];
            if (enemy != null && enemy.Serial != lastAttack) ResetForMob();
            if (Oath)
            {
                if (cursor != null && !Target.HasTarget()) Release();
                BloodOath(enemy,targets.Count,mode);
                if (light == null && !all.Any(m => D(m) <= 6)) Heal();
                return;
            }
            if (active && !Player.Visible && ninjaTarget != 0 && Use("backstab"))
            {
                var hiddenTarget = targets.FirstOrDefault(m => m.Serial == ninjaTarget);
                if (hiddenTarget != null && Backstab(hiddenTarget,nearby)) return;
            }
            if (Honor(enemy,all)) return;
            Defense();
            if (enemy != null)
            {
                Slayers(enemy);
                if (Use("distancemarker") && Due("marker",300))
                {
                    int band = D(enemy) <= cfg["nearbyrange"] ? 1 : D(enemy) <= cfg["nearbyrange"]+3 ? 2 : 3;
                    bool blue = Use("bluemarkermode");
                    Mobiles.Message(enemy,blue ? 80+10*band : band == 1 ? 70 : band == 2 ? 45 : 28,new string('▼',blue ? band : 1));
                }
                Fight(enemy,nearby,mode);
            }
            else if (light != null) Engage(light.Serial);
            else { Prearm(); Supplies(); }
            Approach(light == null ? all.FirstOrDefault() : null);
            SpellsTick(enemy,targets,light != null || all.Any(m => D(m) <= 6));
            if (enemy != null && Use("pet_sync") && Player.Followers > 0 && petTarget != enemy.Serial &&
                !Busy("pet") && Request("pet",enemy.Serial,() => Player.ChatSay("all kill"),300)) Delay("pet",2000);
            ReleaseImage(combat);
            SendGold(combat);
            if (!combat) Inventory();
            if (until.Count > 256 && Due("prune",10000))
                foreach (string key in until.Where(p => p.Value <= Now).Select(p => p.Key).ToList()) until.Remove(key);
        }

    }
}
