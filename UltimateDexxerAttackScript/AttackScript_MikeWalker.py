### UO Ultimate Dexxer Attack Script by Mike|Walker ##########
### https://github.com/mike-walker-uo/uoscripts/tree/main/UltimateDexxerAttackScript
### Version 1.45 last edit 22.11.2026 ###
### Try to run at least Razor Enhanced Version 0.8.2.215 with fixed Skill Names ###
### SAVE THE SCRIPT AS .py file and add to the Python Script Section in Razor Enhanced ####

### START THE ATTACK SCRIPT FIRST

import winsound
import math
import json, os
import time
from System.Collections.Generic import List
from System import Byte, Int32

# ── Save / Load settings ────────────────────────────────────────────────────
try:
    _script_dir = os.path.dirname(os.path.abspath(__file__)) or os.path.expanduser('~')
except:
    _script_dir = os.path.expanduser('~')
LEGACY_SETTINGS_FILE = os.path.join(_script_dir, "AttackScript_settings.json")
SETTINGS_FILE = os.path.join(
    _script_dir,
    "AttackScript_settings_%08X.json" % (int(Player.Serial) & 0xFFFFFFFF)
)
DEFAULT_LOOTBAG_SERIAL = 0

ignored_mob_names = set()
ignored_mob_serials = set()
attack_list_serials = set()
ignored_summon_names = set()

SETTINGS_KEYS = [
    "attack_blues", "attack_red_humans", "attack_blue_changelings", "use_attack_lighthouses",
    "use_move_closer_message", "use_auto_move_closer",
    "use_messages",
    "use_bagofsending", "use_move_artis", "lootbag_serial",
    "use_trappedcrate", "use_townbuff",
    "use_checkforlegendaries", "use_checkforraremobs", "use_stopwarwhenrare",
    "use_distancemarker", "use_bluemarkermode",
    "use_dresslist", "dresslist_name",
    "use_arcanefocus", "use_summonfeys", "fey_threshold",
    "use_immolatingweapon", "use_attuneweapon", "use_thunderstorm",
    "use_giftoflife", "use_giftofrenewal",
    "use_mana_shield", "use_summon_reaper",
    "use_df_lowstam", "df_stam_threshold",
    "use_eoo", "use_df", "use_cw", "use_holylight", "use_honor", "use_ca",
    "use_removecurse", "use_removepoison", "use_closewounds",
    "use_confidence", "use_evasion",
    "use_momentumstrike", "use_lightningstrike", "use_onslaught", "use_he",
    "use_mirrorimage", "use_releasemirrorimage", "use_whitetigerform", "use_deathstrike", "use_focusattack", "use_backstab", "use_smokebombs",
    "he_killshot_pct",
    "use_curseweapon", "use_playingtheodds", "use_flaming_shot",
    "use_pot_refresh", "use_pot_cure", "use_pot_apple", "use_pot_heal_emergency",
    "stam_pot_pct", "heal_pot_pct", "quiver_low_threshold",
    "use_pet_sync", "use_smart_target", "use_smart_specials", "disable_weaponspecials",
    "weapon_special_cooldown_ms",
    "override_single", "override_single_primary", "override_single_primary_ms",
    "override_single_secondary", "override_single_secondary_ms",
    "override_single_primary_reset", "override_single_secondary_reset",
    "override_multi", "override_multi_primary", "override_multi_primary_ms",
    "override_multi_secondary", "override_multi_secondary_ms",
    "override_multi_primary_reset", "override_multi_secondary_reset",
    "use_slayer_swap", "use_slayer_talisman",
    "attackrange", "nearbyrange", "honordistance",
]

miscartis = [
    "Flute of Renewal", "blighted cotton", "gnaw's fang", "thorny briar",
    "sabrix's eye", "lissith's silk", "irk's brain", "Raptor Claw",
    "Tome of Enlightenment", "Void Infused Kilt", "Axe of Abandon",
    "Ancient Farmer's Kasa", "Totem of the Void", "Bloodwood Spirit",
    "Soul Seeker", "Fey Leggings", "Boomstick", "Talon Bite",
    "Robe of the Equinox", "Blade Dance", "Flesh Ripper", "Aegis of Grace",
    "Righteous Anger", "Bonesmasher", "Raed's Glory", "Brightsight Lenses",
    "Wildfire Bow", "Quiver of the Elements", "Quiver of Rage",
    "Helm of Swiftness", "Robe of the Eclipse", "Windsong",
    "Gauntlets of Villainous Epiphany", "Breastplate of Virtuous Epiphany",
    "Legs of Virtuous Epiphany", "Helm of Villainous Epiphany",
    "Arms of Villainous Epiphany", "Kilt of Virtuous Epiphany",
    "Tattered Remnants of an Ancient Scroll", "Helm of Virtuous Epiphany",
    "Gorget of Villainous Epiphany", "Earrings of Villainous Epiphany",
    "Gorget of Virtuous Epiphany", "Demon Bridle Ring",
    "Sword of Shattered Hopes", "Blade of Battle", "Giant Steps",
    "Demon Forks", "Peasant's Bokuto", "Pigments of Tokuno", "Exiler",
    "Pilfered Dancer Fans", "Gloves of the Pugilist", "Ancient Samurai Do",
    "Dragon Nunchaku", "Staff of Power", "Honorable Swords of Nami",
    "Honorable Swords of Ryo", "Arms of Tactical Excellence", "Hanzo's Bow",
    "Gloves of the Sun", "Legs of Stability", "Daimyo's Helm",
    "Black Lotus Hood", "Leurocian's Mempo of Fortune", "The Destroyer",
    "Brightblade", "Blight of the Tundra", "Storm Caller", "Pixie Swatter",
    "Blaze of Death", "Cavorting Club", "Enchanted Titan Leg Bone",
    "Bow of the Juka King", "Burglar's Bandana", "Night's Kiss",
    "Phillip's Wooden Steed", "Nox Ranger's Heavy Crossbow", "Iolo's Lute",
    "Wrath of the Dryad", "Alchemist's Bauble", "Orcish Visage",
    "Polar Bear Mask",
]

destardartis = [
    "Katrina's Crook", "Heart of the Lion", "a map of the known world",
    "Sollerets of Sacrifice (Virtue Armor Set)", "Sentinel's Guard",
    "Legs of Honor (Virtue Armor Set)", "Jaana's Staff",
    "Helm of Spirituality (Virtue Armor Set)", "Violet Courage",
    "Lord Blackthorn's Exemplar", "Arms of Compassion (Virtue Armor Set)",
    "Gauntlets of Valor (Virtue Armor Set)", "Shield of Invulnerability",
    "Dragon's End", "Breastplate of Justice (Virtue Armor Set)",
    "Arctic Death Dealer", "Luna Lance", "Ankh Pendant", "Gold Bricks",
    "Gwenno's Harp", "Gorget of Honesty (Virtue Armor Set)",
]

ARTIFACT_NAMES = set(name.lower() for name in miscartis + destardartis)

LIGHTHOUSE_ITEM_IDS = (0x4724, 0x9983, 0x9984)

HEIRLOOM_CHEST_ID = 0x2811
HEIRLOOM_CHEST_HUE = 0x0000
HEIRLOOM_CHEST_NAME = "chest of heirlooms"
ENCHANTED_APPLE_ID = 0x2FD8
HEIRLOOM_DROP_OFFSETS = (
    (0, 0), (1, 0), (0, 1), (-1, 0), (0, -1),
    (1, 1), (-1, -1), (1, -1), (-1, 1),
)

def save_settings():
    try:
        data = {}
        if os.path.exists(SETTINGS_FILE):
            with open(SETTINGS_FILE, 'r') as f:
                loaded = json.load(f)
            if isinstance(loaded, dict):
                data.update(loaded)
        data.update({k: Misc.ReadSharedValue(k) for k in SETTINGS_KEYS})
        data.setdefault("ignored_mob_names", sorted(ignored_mob_names))
        data.setdefault("ignored_mob_serials", sorted(ignored_mob_serials))
        data.setdefault("ignored_summon_names", sorted(ignored_summon_names))
        with open(SETTINGS_FILE, 'w') as f:
            json.dump(data, f, indent=2)
        Player.HeadMessage(68, "Character settings saved!")
    except Exception as e:
        Player.HeadMessage(30, "Save failed: %s" % str(e))

def saved_mobile_serials(data, key):
    serials = set()
    for serial in data.get(key) or []:
        try:
            serials.add(int(serial))
        except (TypeError, ValueError):
            pass
    return serials


def load_settings():
    global attack_list_serials
    try:
        source_file = SETTINGS_FILE
        imported_legacy = False
        if not os.path.exists(source_file) and os.path.exists(LEGACY_SETTINGS_FILE):
            source_file = LEGACY_SETTINGS_FILE
            imported_legacy = True

        if os.path.exists(source_file):
            with open(source_file, 'r') as f:
                data = json.load(f)
            old_cooldown = data.get("weapon_special_cooldown_seconds")
            if "weapon_special_cooldown_ms" not in data and old_cooldown is not None:
                try:
                    data["weapon_special_cooldown_ms"] = max(0, int(old_cooldown)) * 1000
                except (TypeError, ValueError, OverflowError):
                    pass
            for k, v in data.items():
                if k in SETTINGS_KEYS:
                    Misc.SetSharedValue(k, v)

            ignored_mob_names.clear()
            ignored_mob_names.update(
                str(name).strip().lower()
                for name in data.get("ignored_mob_names", [])
                if str(name).strip()
            )
            ignored_mob_serials.clear()
            ignored_mob_serials.update(saved_mobile_serials(data, "ignored_mob_serials"))
            attack_list_serials = saved_mobile_serials(data, "attack_list_serials")
            ignored_summon_names.clear()
            ignored_summon_names.update(
                str(name).strip().lower()
                for name in data.get("ignored_summon_names", [])
                if str(name).strip()
            )

            if imported_legacy:
                character_data = dict(data)
                character_data.update(
                    {k: Misc.ReadSharedValue(k) for k in SETTINGS_KEYS})
                character_data["ignored_mob_names"] = sorted(ignored_mob_names)
                character_data["ignored_mob_serials"] = sorted(ignored_mob_serials)
                character_data["ignored_summon_names"] = sorted(ignored_summon_names)
                with open(SETTINGS_FILE, 'w') as f:
                    json.dump(character_data, f, indent=2)
                Player.HeadMessage(68, "Legacy settings imported for this character")
            else:
                Player.HeadMessage(68, "Character settings loaded!")
            return True
    except Exception as e:
        Player.HeadMessage(30, "Load failed: %s" % str(e))
    return False
# ────────────────────────────────────────────────────────────────────────────

##################################################################
###  MAKE ALL YOUR SETTINGS HERE ################################# 
##################################################################

# attack blue mobs (notoriety 1) use with care!
Misc.SetSharedValue("attack_blues",0)

# attack red humans (to avoid attacking red players)
Misc.SetSharedValue("attack_red_humans",0)
# check and attack blue changelings that imitate you
Misc.SetSharedValue("attack_blue_changelings",0)
 
# show overhead messages yes=1, no=0 (silent mode)
Misc.SetSharedValue("use_messages",0)

# Use Bag of Sending (will send gold to the bank, when almost full)
Misc.SetSharedValue("use_bagofsending",1)

# Move named artifacts from the backpack into the selected loot bag.
Misc.SetSharedValue("use_move_artis",0)
Misc.SetSharedValue("lootbag_serial",DEFAULT_LOOTBAG_SERIAL)

# Use a trapped crate (red one) to get out of Paralyze
Misc.SetSharedValue("use_trappedcrate",1)
 
# Use Town Buff. It will check if the town buff is active
Misc.SetSharedValue("use_townbuff",1)

# Checks the journal for legendary messages & astral spawns and show overhead message and annoying beep lol
Misc.SetSharedValue("use_checkforlegendaries",1)

#check for rare mobs. It will show a message and mark the rare mob.
Misc.SetSharedValue("use_checkforraremobs",1)
#stop the fight, go to peace mode and stop the script when a rare is near (can be dangerous, esp at the bears!)
Misc.SetSharedValue("use_stopwarwhenrare",0)

#shows an arrow above the mob. The color indicates the distance
# melee: 0-1 = green, 2 - 3 = orange, >3 = red
# ranged: 0-10: green, 11-12 orange, >12 = red
Misc.SetSharedValue("use_distancemarker",1)
Misc.SetSharedValue("use_bluemarkermode",0) #if you want blue arrows (3 arrows = out of range, 2 arrows = almost in range, 1 arrow = in range)

# if you use Spellweaving as dexxer! (hint: its good)
# check if you have arcane focus. Even with 0 SW you can get +6 STR for 2 hours
Misc.SetSharedValue("use_arcanefocus",0)
# if you use the SW Summon Feys
Misc.SetSharedValue("use_summonfeys",0)
#if you are below that amount of follower slots you will auto cast the feys
Misc.SetSharedValue("fey_threshold",3)
#if you use SW Immolating weapon (melee only)
Misc.SetSharedValue("use_immolatingweapon",0)
#if you use attune weapon (absorb phys dmg)
Misc.SetSharedValue("use_attuneweapon",0)
Misc.SetSharedValue("use_giftoflife",0)
Misc.SetSharedValue("use_giftofrenewal",0)
Misc.SetSharedValue("use_mana_shield",0)
Misc.SetSharedValue("use_summon_reaper",0)
Misc.SetSharedValue("use_flaming_shot",0)
#if you use thunderstorm spellweaving spell
Misc.SetSharedValue("use_thunderstorm",0)
#if you want to adjust the delay/lag of some cast time calculation, delay in ms
serverdelay = 100 #Adjustable correction delay for lag or things going too fast and misbehaving in ms

# Dress set: if you want to make sure that you keep your clothes on, use_dresslist = 1 
# Write down the name of the dresslist 
# Go to Razor Enhanced > Agents > Dress/Arm and pick the name of the dresslist you want to use
# One hint: if you want to change the weapon, shield or talisman during the fight, remove them from the dress list
# do not set use_dresslist = 1 if you switch your different dress lists via hotkey!
 
Misc.SetSharedValue("use_dresslist",0)
Misc.SetSharedValue("dresslist_name","")

##################################################################
# Set the spells you want to use to 1 ############################
    
Misc.SetSharedValue("use_eoo",0) # Use Chiv Enemy of One - dangerous!
Misc.SetSharedValue("use_df",0) # Use Chiv Divine Fury
Misc.SetSharedValue("use_df_lowstam",0) # Opt in to Divine Fury below stamina threshold
Misc.SetSharedValue("df_stam_threshold",180) # Absolute stamina threshold
Misc.SetSharedValue("use_cw",0) # Use Chiv Consecrate Weapon
Misc.SetSharedValue("use_holylight",0) # Use Chiv Holy Light with 2+ mobs within 3 tiles
Misc.SetSharedValue("use_move_closer_message",1) # Warn after one second at 2-3 tiles
Misc.SetSharedValue("use_auto_move_closer",0) # Opt in to melee approach at 2-3 tiles
Misc.SetSharedValue("use_honor",1) # Use Honor.. can be used without Bushido
Misc.SetSharedValue("use_ca",0) # Use Bushido Counter Attack
Misc.SetSharedValue("use_removecurse",1) #If you want to remove curses with chiv
Misc.SetSharedValue("use_confidence",1) #Use confidence to heal
Misc.SetSharedValue("use_evasion",1) #Use evasion to defend
Misc.SetSharedValue("use_closewounds",1) #Use Close Wounds to heal (when mob is not near!)
Misc.SetSharedValue("use_removepoison",1) #Use Remove Poison (when mob is not near!)
Misc.SetSharedValue("use_momentumstrike",1) # Use Bushido Momentum Strike
Misc.SetSharedValue("use_lightningstrike",1) # Use Bushido Lightning Strike
Misc.SetSharedValue("use_onslaught",1) # Use Swordsmanship Onslaught
Misc.SetSharedValue("use_he",0) # Use Bushido Honorable Execution as finisher (violates no-Bushido build — opt-in only)
Misc.SetSharedValue("use_mirrorimage",0) # With mobs in AttackRange, cast while 3 or fewer follower slots are occupied
Misc.SetSharedValue("use_releasemirrorimage",0) # With mobs in AttackRange and exactly 4 followers, release one Mirror Image
Misc.SetSharedValue("use_whitetigerform",0) # Maintain White Tiger Form with 120 Ninjitsu and 120 Stealth
Misc.SetSharedValue("use_deathstrike",0) # Use Ninjitsu Death Strike instead of weapon/special moves
Misc.SetSharedValue("use_focusattack",0) # Use Ninjitsu Focus Attack instead of weapon/special moves
Misc.SetSharedValue("use_backstab",0) # Alternate a weapon's Shadow Strike with Ninjitsu Backstab
Misc.SetSharedValue("use_smokebombs",0) # Use Egg/Smoke Bombs as a Backstab hiding fallback
Misc.SetSharedValue("he_killshot_pct",15) # HE fires when nearest HP bar <= this % of max (e.g. 15 = 15%)
Misc.SetSharedValue("use_curseweapon",0) #Use curse weapon when 50% or lower health    
Misc.SetSharedValue("use_playingtheodds",0) #Use Archery Mastery Spell Playing the Odds

# Potion auto-quaff — non-spell so does not break swing/VE leech
Misc.SetSharedValue("use_pot_refresh",1) # Greater Refresh when low stam (archer must-have)
Misc.SetSharedValue("use_pot_cure",1) # Greater Cure when poisoned and Chiv mana low
Misc.SetSharedValue("use_pot_apple",1) # Enchanted Apple only for Blood Oath
Misc.SetSharedValue("use_pot_heal_emergency",0) # Greater Heal pot at very low HP (VE leech usually covers — opt-in)
Misc.SetSharedValue("stam_pot_pct",30) # Stam % threshold for Greater Refresh
Misc.SetSharedValue("heal_pot_pct",20) # HP % threshold for emergency Heal pot
Misc.SetSharedValue("quiver_low_threshold",20) # quiver auto-refill when count drops below this

Misc.SetSharedValue("use_attack_lighthouses",0) # Opt in to attacking damageable lighthouse items

# Pet/summon attack sync — issue "all kill" when target changes
Misc.SetSharedValue("use_pet_sync",1) # enabled for tamer / fey-summoner builds

# Smart target priority — replace 'nearest' with score-based picker
Misc.SetSharedValue("use_smart_target",0) # opt-in; locks Onslaught primary + boosts paragons / known casters / healers
Misc.SetSharedValue("use_smart_specials",0) # opt-in; context-aware weapon-special slot picker (Mortal Strike on healers/paragons, ParaBlow on casters)
Misc.SetSharedValue("disable_weaponspecials",0) # Disable primary/secondary weapon abilities only
Misc.SetSharedValue("weapon_special_cooldown_ms", 0)
for key in SETTINGS_KEYS:
    if key.startswith("override_"):
        Misc.SetSharedValue(key, 0)
# MobileID sets — tune per shard
SMART_TARGET_HEALER_IDS = ()    # e.g. (0x0190, 0x0191) — healer/buffer mob IDs
SMART_TARGET_CASTER_IDS = ()    # e.g. (0x0009, 0x000A) — caster mob IDs

# Slayer auto-swap — equip the matching slayer weapon/talisman for the current
# target's group. Register slayer items on the Slayer Sets tab in
# AttackScript_MikeWalker_GUMP.py. It writes a per-character SlayerSets file,
# which this script reads. Manual picks set a HOLD that suppresses auto-swap
# until the target group changes.
Misc.SetSharedValue("use_slayer_swap",0)     # auto-swap weapons
Misc.SetSharedValue("use_slayer_talisman",0) # auto-swap talismans

# Range defaults must be set before loading settings so saved GUMP values win.
_is_ranged_build = (Player.GetSkillValue('Archery') >= 40 or
                    Player.GetSkillValue('Throwing') >= 40)
Misc.SetSharedValue("attackrange", 16 if _is_ranged_build else 10)
Misc.SetSharedValue("nearbyrange", 10 if _is_ranged_build else 1)
Misc.SetSharedValue("honordistance", 10)

# Load saved settings — overrides all defaults above with last saved values
load_settings()

# Dress list initialisation (runs after load so saved use_dresslist value is respected)
if Misc.ReadSharedValue("use_dresslist") == 1:
    dresslistname = str(Misc.ReadSharedValue("dresslist_name") or "").strip()
    if dresslistname:
        Dress.ChangeList(dresslistname)
        Dress.DressFStart()
        Timer.Create('dress', 2500)
    else:
        Misc.SetSharedValue("use_dresslist", 0)
        Player.HeadMessage(30, "Dress List disabled: no list name saved")

# Built-in summon/animal safety ignores stay in code. Character-specific mob
# names, summon names, and targeted serials load from the character settings.
DEFAULT_SUMMONS_TO_IGNORE = {"a reaper", "a rising colossus", "a nature's fury", "a blade spirit"}
summonsToIgnore = DEFAULT_SUMMONS_TO_IGNORE | ignored_summon_names #only red summons (notoriety 6) will be ignored
mobsToIgnore = ignored_mob_names
serialsToIgnore = ignored_mob_serials
for ignored_serial in serialsToIgnore:
    Misc.IgnoreObject(ignored_serial)
_ignore_revision = Misc.ReadSharedValue("attack_ignore_revision")

def refresh_persistent_ignores():
    global _ignore_revision, attack_list_serials
    revision = Misc.ReadSharedValue("attack_ignore_revision")
    if revision == _ignore_revision:
        return

    try:
        with open(SETTINGS_FILE, 'r') as f:
            data = json.load(f)
        updated = saved_mobile_serials(data, "ignored_mob_serials")
        attack_list_serials = saved_mobile_serials(data, "attack_list_serials")
    except:
        return

    for serial in serialsToIgnore - updated:
        Misc.UnIgnoreObject(serial)
    for serial in updated - serialsToIgnore:
        Misc.IgnoreObject(serial)
    serialsToIgnore.clear()
    serialsToIgnore.update(updated)
    _ignore_revision = revision
# List provided by BigDa
mobileIDsToIgnore = {
    0x00F8,  # gaman
    0x00C9,  # cat
    0x00D0,  # chicken
    0x00D8,  # cow
    0x00E8,  # bull
    0x00E9,  # another bull
    0x0122,  # boar
    0x00CB,  # pig
    0x00CF,  # sheep
    0x00D1,  # goat

    0x00C8,  # horse
    0x00CC,  # another horse
    0x00E2,  # another horse
    0x0123,  # pack horse
    0x00DC,  # llama
    0x0124,  # pack llama

    0x00D9,  # dog
    0x00CD,  # rabbit
    0x0116,  # squirrel
    0x0117,  # ferret
  

    0x00ED,  # hind (deer)
    0x00EA,  # great hart

    0x00D2,  # desert ostard
    0x00E4,  # forest ostard
    0x00E7,  # frenzied ostard

    0x0006,  # bird
    0x0045,  # crane
    0x00FE,  # crane (ServUO)

    0x0097,  # dolphin
    0x00DF,  # walrus
    0x00E0,  # white wolf / seal
    
    0x00E1,  # grey wolf / timber wolf
    0x00D6,  # cougar / snow leopard
    0x003F,  # panther
    0x0041,   #another bloody leopard
    0x00D3,  # black bear
    0x00D4,  # brown bear

    # --- New Additions Below ---
    0x0019,  # grey wolf (variant)
    0x001B,  # white wolf (variant)
    
    0x00DD,  # walrus (alt variant)
    0x0050,  # toad (giant)
    0x0051,  # bullfrog
    
    
    
    0x0002,  # brown bear (variant)
    0x00A7,  # polar bear
    0x0125,  # ridge ostard
    
   
    0x0123,  # rideable pack horse
    0x02D1,  # boura (ruddy/neutral)
    #0x02D0,  # boura (highland); shared with lava elementals
    0x011C,  # turkey (seasonal/neutral)
    0x0211,  # beetle (giant)
    
    0x00F2,  #a deathwatch beetle (hatchling )
    
}
   
##################################################################
# Dont touch anything below! ####################################
##################################################################

use_honor_fix = 0 #clear Honor if its still exiting without mobs around
_flow = {
    'weapon': 'EQUIPPED', 'equipment': None, 'cursor': None, 'cursor_watch': None,
    'target': 0, 'target_hits': None, 'target_distance': None, 'honor_target': 0,
    'honor_opening_target': 0, 'ranged_stalled_target': 0,
    'move_closer': False,
    'spell_used': False, 'ability_used': False, 'cursor_used': False,
    'combat': False, 'melee': False, 'blood_oath_whirlwind': False,
    'special_slot': None, 'special_weapon': 0, 'last_attack': 0, 'lighthouses': [],
    'special_was_armed': False, 'special_clear_requested': False, 'last_weapon_special_at': None,
    'mortal_strike_cooldown_ms': 0,
}
Misc.SetSharedValue("attack_equip_request", "")
Misc.SetSharedValue("attack_cursor_owner", "")
Misc.SetSharedValue("use_bandages",0) #will be automatically actived when you have healing or vet
Misc.SetSharedValue("use_vampiricembrace",0) #will be automatically actived when you have 99+ Necro
Misc.SetSharedValue("use_arrows",0) #will be automatically activated when you have archery
Misc.SetSharedValue("use_weaponspecialprimary",1) #needed for Tactics check
Misc.SetSharedValue("use_weaponspecialsecondary",1) #needed for Tactics check
changelingrange = 1 #range of the blue changelings that will be attacked
Misc.SetSharedValue("activeattack",1)
requiredmana = 0 #used for weapon specials mana calculation
nearestonslaught = 0 #used for onslaught
_onslaught_journal_timestamp = time.time()
_legendary_journal_timestamp = time.time()
_last_pet_target_serial = 0 #throttle for "all kill" pet target sync
_victims_cache = [] #cached mobs_list result, refreshed on 'mobscan' timer (perf)
_changelings_cache = [] #cached blue changelings, refreshed with the main mob scan
_binding_journal_timestamp = time.time()
_flow['special_was_armed'] = Player.HasSpecial
_backstab_target_serial = 0
_backstab_state = "SHADOW_STRIKE"
_backstab_was_armed = False
_backstab_attack_sent = False
_backstab_stealth_requested = False
_smoke_bomb_cache_serial = 0
_enchanted_apple_cache_serial = 0
_bag_of_sending_cache_serial = 0
_artifact_name_cache = {}
_artifact_scan_queue = []
_artifact_move_queue = []
_heirloom_candidate_queue = []
_heirloom_drop_queue = []
_heirloom_drop_state = None
_pending_potions = {}
_pending_apple = None
_mirror_release_candidates = []
firsthitmob = 0 #used for onslaught
guardme = 0 #used for summon feys
weapon_set = 'default' #used for weapon check

COLOSSAL_STUN_MESSAGE = "You have been stunned by a colossal blow!"
BINDING_BRACELET_ID = 0x1086
BINDING_BRACELET_HUE = 0x0489
BINDING_BRACELET_TIMER = "binding_bracelet_use"
MIRROR_IMAGE_FOLLOWER_THRESHOLD = 3
WEAPON_SPECIAL_ARM_DEBOUNCE_MS = 800
WEAPON_SPECIAL_REPEAT_WINDOW_MS = 3000
BACKSTAB_LOCK_MS = 5000
BACKSTAB_FINAL_NORMAL_MS = 3000
BACKSTAB_SWING_MS = 1250
BACKSTAB_STEALTH_ACK_MS = 600
BACKSTAB_STATE_SHADOW = "SHADOW_STRIKE"
BACKSTAB_STATE_STEALTH = "ENTER_STEALTH"
BACKSTAB_STATE_BACKSTAB = "BACKSTAB"
BACKSTAB_STATE_FILLER = "FILLER_SPECIALS"
BACKSTAB_STATE_FINAL = "FINAL_NORMAL_SWINGS"
BACKSTAB_STEP_DIRECTIONS = (
    ("North", 0, -1), ("South", 0, 1),
    ("East", 1, 0), ("West", -1, 0),
    ("NorthEast", 1, -1), ("NorthWest", -1, -1),
    ("SouthEast", 1, 1), ("SouthWest", -1, 1),
)

sv = {}  # shared value cache, refreshed every loop tick

def refresh_sv():
    sv['activeattack']           = Misc.ReadSharedValue("activeattack")
    sv['attackrange']            = Misc.ReadSharedValue("attackrange")
    sv['nearbyrange']            = Misc.ReadSharedValue("nearbyrange")
    sv['honordistance']          = Misc.ReadSharedValue("honordistance")
    sv['use_messages']           = Misc.ReadSharedValue("use_messages")
    sv['use_df']                 = Misc.ReadSharedValue("use_df")
    sv['use_attack_lighthouses'] = Misc.ReadSharedValue("use_attack_lighthouses")
    sv['use_move_closer_message'] = Misc.ReadSharedValue("use_move_closer_message")
    sv['use_auto_move_closer'] = Misc.ReadSharedValue("use_auto_move_closer")
    sv['use_df_lowstam']         = Misc.ReadSharedValue("use_df_lowstam")
    sv['df_stam_threshold']      = Misc.ReadSharedValue("df_stam_threshold")
    sv['use_cw']                 = Misc.ReadSharedValue("use_cw")
    sv['use_holylight']          = Misc.ReadSharedValue("use_holylight")
    sv['use_eoo']                = Misc.ReadSharedValue("use_eoo")
    sv['use_honor']              = Misc.ReadSharedValue("use_honor")
    sv['use_ca']                 = Misc.ReadSharedValue("use_ca")
    sv['use_confidence']         = Misc.ReadSharedValue("use_confidence")
    sv['use_evasion']            = Misc.ReadSharedValue("use_evasion")
    sv['use_closewounds']        = Misc.ReadSharedValue("use_closewounds")
    sv['use_removepoison']       = Misc.ReadSharedValue("use_removepoison")
    sv['use_removecurse']        = Misc.ReadSharedValue("use_removecurse")
    sv['use_momentumstrike']     = Misc.ReadSharedValue("use_momentumstrike")
    sv['use_lightningstrike']    = Misc.ReadSharedValue("use_lightningstrike")
    sv['use_onslaught']          = Misc.ReadSharedValue("use_onslaught")
    sv['use_he']                 = Misc.ReadSharedValue("use_he")
    sv['use_mirrorimage']        = Misc.ReadSharedValue("use_mirrorimage")
    sv['use_releasemirrorimage'] = Misc.ReadSharedValue("use_releasemirrorimage")
    sv['use_whitetigerform']     = Misc.ReadSharedValue("use_whitetigerform")
    sv['use_deathstrike']        = Misc.ReadSharedValue("use_deathstrike")
    sv['use_focusattack']        = Misc.ReadSharedValue("use_focusattack")
    sv['use_backstab']           = Misc.ReadSharedValue("use_backstab")
    sv['use_smokebombs']         = Misc.ReadSharedValue("use_smokebombs")
    sv['he_killshot_pct']        = Misc.ReadSharedValue("he_killshot_pct")
    sv['use_pot_refresh']        = Misc.ReadSharedValue("use_pot_refresh")
    sv['use_pot_cure']           = Misc.ReadSharedValue("use_pot_cure")
    sv['use_pot_apple']          = Misc.ReadSharedValue("use_pot_apple")
    sv['use_pot_heal_emergency'] = Misc.ReadSharedValue("use_pot_heal_emergency")
    sv['stam_pot_pct']           = Misc.ReadSharedValue("stam_pot_pct")
    sv['heal_pot_pct']           = Misc.ReadSharedValue("heal_pot_pct")
    sv['quiver_low_threshold']   = Misc.ReadSharedValue("quiver_low_threshold")
    sv['use_pet_sync']           = Misc.ReadSharedValue("use_pet_sync")
    sv['use_smart_target']       = Misc.ReadSharedValue("use_smart_target")
    sv['use_smart_specials']     = Misc.ReadSharedValue("use_smart_specials")
    sv['disable_weaponspecials'] = Misc.ReadSharedValue("disable_weaponspecials")
    try:
        milliseconds = int(Misc.ReadSharedValue("weapon_special_cooldown_ms") or 0)
    except (TypeError, ValueError, OverflowError):
        milliseconds = 0
    sv['weapon_special_cooldown_ms'] = max(0, milliseconds)
    for key in SETTINGS_KEYS:
        if key.startswith("override_"):
            sv[key] = int(Misc.ReadSharedValue(key) or 0)
    sv['use_slayer_swap']        = Misc.ReadSharedValue("use_slayer_swap")
    sv['use_slayer_talisman']    = Misc.ReadSharedValue("use_slayer_talisman")
    sv['use_curseweapon']        = Misc.ReadSharedValue("use_curseweapon")
    sv['use_playingtheodds']     = Misc.ReadSharedValue("use_playingtheodds")
    sv['use_bagofsending']       = Misc.ReadSharedValue("use_bagofsending")
    sv['use_move_artis']         = Misc.ReadSharedValue("use_move_artis")
    sv['lootbag_serial']         = Misc.ReadSharedValue("lootbag_serial")
    sv['use_trappedcrate']       = Misc.ReadSharedValue("use_trappedcrate")
    sv['use_townbuff']           = Misc.ReadSharedValue("use_townbuff")
    sv['use_checkforlegendaries']= Misc.ReadSharedValue("use_checkforlegendaries")
    sv['use_checkforraremobs']   = Misc.ReadSharedValue("use_checkforraremobs")
    sv['use_stopwarwhenrare']    = Misc.ReadSharedValue("use_stopwarwhenrare")
    sv['use_distancemarker']     = Misc.ReadSharedValue("use_distancemarker")
    sv['use_bluemarkermode']     = Misc.ReadSharedValue("use_bluemarkermode")
    sv['use_arcanefocus']        = Misc.ReadSharedValue("use_arcanefocus")
    sv['use_summonfeys']         = Misc.ReadSharedValue("use_summonfeys")
    sv['fey_threshold']          = Misc.ReadSharedValue("fey_threshold")
    sv['use_immolatingweapon']   = Misc.ReadSharedValue("use_immolatingweapon")
    sv['use_attuneweapon']       = Misc.ReadSharedValue("use_attuneweapon")
    sv['use_giftoflife']         = Misc.ReadSharedValue("use_giftoflife")
    sv['use_giftofrenewal']      = Misc.ReadSharedValue("use_giftofrenewal")
    sv['use_mana_shield']        = Misc.ReadSharedValue("use_mana_shield")
    sv['use_summon_reaper']      = Misc.ReadSharedValue("use_summon_reaper")
    sv['use_flaming_shot']       = Misc.ReadSharedValue("use_flaming_shot")
    sv['use_thunderstorm']       = Misc.ReadSharedValue("use_thunderstorm")
    sv['use_dresslist']          = Misc.ReadSharedValue("use_dresslist")
    sv['dresslist_name']         = Misc.ReadSharedValue("dresslist_name")
    sv['attack_blues']           = Misc.ReadSharedValue("attack_blues")
    sv['attack_red_humans']      = Misc.ReadSharedValue("attack_red_humans")
    sv['attack_blue_changelings']= Misc.ReadSharedValue("attack_blue_changelings")
    sv['use_bandages']           = Misc.ReadSharedValue("use_bandages")
    sv['use_vampiricembrace']    = Misc.ReadSharedValue("use_vampiricembrace")
    sv['use_arrows']             = Misc.ReadSharedValue("use_arrows")
    sv['use_weaponspecialprimary']  = Misc.ReadSharedValue("use_weaponspecialprimary")
    sv['use_weaponspecialsecondary']= Misc.ReadSharedValue("use_weaponspecialsecondary")

refresh_sv()
Timer.Create("sv_refresh", 2500)

class Weapon:
    name = ''
    itemID = 0
    weaponspecial_primary = ''
    weaponspecial_secondary = ''
    singleenemyspecial = ''
    multienemyspecial = ''
    # prefer_range: ideal player-to-target distance for this weapon.
    # 1 = melee (default), 6-10 = ranged (bows / crossbows).
    # HOOK ONLY -- consumed by future kite-step logic (item #7 deferred).
    prefer_range = 1

    def __init__ ( self, name, ItemID, weaponspecial_primary, weaponspecial_secondary, singleenemyspecial, multienemyspecial, prefer_range=1, mortal_strike_cooldown_ms=0):
        self.name = name
        self.ItemID = ItemID
        self.weaponspecial_primary = weaponspecial_primary
        self.weaponspecial_secondary = weaponspecial_secondary
        self.singleenemyspecial = singleenemyspecial
        self.multienemyspecial = multienemyspecial
        self.prefer_range = prefer_range
        self.mortal_strike_cooldown_ms = mortal_strike_cooldown_ms
        
weapons = {
    'default': Weapon( 'Default', None, "Primary Weapon Special", "Secondary Weapon Special", "primary", "secondary"),
    'bladedstaff': Weapon( 'Bladed Staff', 0x26BD, "Armor Ignore", None, "primary", "primary"),
    'doubleaxe': Weapon( 'Double Axe', 0x0F4B, "Double Strike", "Whirlwind", "primary", "secondary"), 
    'executionersaxe': Weapon("Executioner's Axe", 0x0F45, "Bleed Attack", "Mortal Strike",
                              "primary", "primary", mortal_strike_cooldown_ms=12000),
    'crescentblade': Weapon("Crescent Blade", 0x26C1, "Double Strike", "Mortal Strike",
                            "primary", "primary", mortal_strike_cooldown_ms=12000),
    'largebattleaxe': Weapon( 'Large Battle Axe', 0x13FB, "Whirlwind", None, "primary", "primary"),
    'longsword': Weapon( 'Longsword', 0x0F61, "Armor Ignore", None, "primary", "primary"),
    'broadsword': Weapon( 'Broadsword', 0x0F5E, None, "Armor Ignore",  "secondary", "secondary"),
    'radiantscimitar': Weapon( 'Radiant Scimitar', 0x2D33, "Whirlwind", None, "primary", "primary"),
    'bladedwhip': Weapon( 'Bladed Whip', 0xA28B, None, "Whirlwind", "secondary", "secondary"),
    'barbedwhip': Weapon( 'Barbed Whip', 0xA289, None, "Whirlwind", "secondary", "secondary"),
    'hammerpick': Weapon( 'Hammer Pick', 0x143D, "Armor Ignore", None, "primary", "primary"),
    'waraxe': Weapon( 'War Axe', 0x13B0, "Armor Ignore", None, "primary", "primary"),   
    'warhammer': Weapon( 'War Hammer', 0x1439, "Whirlwind", "Crushing Blow", "secondary", "primary"), 
    'gargishwarhammer': Weapon( 'Gargish War Hammer', 0x48C0, "Whirlwind", "Crushing Blow", "secondary", "primary"),
    'gnarledstaff': Weapon( 'Gnarled Staff', 0x13F8, None, "Force of Nature", "secondary", "secondary"),
    'gargishkryss': Weapon( 'Gargish Kryss', 0x48BC, "Armor Ignore", None, "primary", "primary"),
    'shortblade': Weapon( 'Shortblade', 0x0907, "Armor Ignore", None, "primary", "primary"),  
    'bloodblade': Weapon( 'Bloodblade', 0x08FE, None, "Paralyzing Blow", "secondary", "secondary"),
    'assassinspike': Weapon('Assassin Spike', 0x2D21, "Infectious Strike", "Shadow Strike", "primary", "primary"),
    'dagger': Weapon('Dagger', 0x0F52, "Shadow Strike", "Infectious Strike", "secondary", "secondary"),
    'shortspear': Weapon('Short Spear', 0x1403, "Shadow Strike", "Mortal Strike", "secondary", "secondary"),
    'gargishdagger': Weapon('Gargish Dagger', 0x0902, "Shadow Strike", "Infectious Strike", "secondary", "secondary"),
    'skinningknife': Weapon('Skinning Knife', 0x0EC4, "Shadow Strike", "Bleed Attack", "secondary", "secondary"),
    'compositebow': Weapon( 'Composite Bow', 0x26C2, "Armor Ignore", None, "primary", "primary", 8),
    'soulglaive': Weapon( 'Soul Glaive', 0x090A, "Armor Ignore", None, "primary", "primary", 6),
    'repeatingcrossbow': Weapon( 'Repeating Crossbow', 0x26C3, "Double Shot", None, "primary", "primary", 8),
    'yumi': Weapon( 'Yumi', 0x27A5, None, "Double Shot", "secondary", "secondary", 10),
    'elvencompositebow': Weapon( 'Elven Composite Bow', 0x2D1E, "Force Arrow", None, "primary", "primary", 8),
    'kama': Weapon('Kama', 0x27AD, "Whirlwind", None, "primary", "primary"),
    'halberd': Weapon('Halberd', 0x143E, "Whirlwind", "Concussion Blow", "secondary", "primary"),
    'blackstaff': Weapon('Black Staff', 0x0DF0, "Whirlwind", "Paralyzing Blow", "secondary", "primary"),
    'maul': Weapon('Maul', 0x143B, "Double Strike", None, "primary", "primary"),
    'boomerang': Weapon('Boomerang', 0x08FF, "Mystic Arc", "Concussion Blow", "primary", "primary"),
    'cyclone': Weapon('Cyclone', 0x0901, "Moving Shot", "Infused Throw", "secondary", "secondary"),
    'daisho': Weapon('Daisho', 0x27A9, "Feint", "Double Strike", "secondary", "secondary"),
    'magicalshortbow': Weapon('Magical Shortbow', 0x2D2B, "Lightning Arrow", "Psychic Attack", "primary", "primary"),
    'twhohandedaxe': Weapon('TwoHanded Axe', 0x1443, "Double Strike", "Shadow Strike", "primary", "primary"),
    'stonewarsword': Weapon('Stone War Sword', 0x0900, "Armor Ignore", "Paralyzing Blow", "primary", "primary"),   
    'gargishmaul': Weapon('Gargish Maul', 0x48C2, "Double Strike", "Concussion Blow", "primary", "primary"),
    'gargishbattleaxe': Weapon('Gargish Battle Axe', 0x48B0, "Bleed Attack", "Concussion Blow", "secondary", "secondary"),   
    'cutlass': Weapon('Cutlass', 0x1441, "Bleed Attack", "Shadow Strike", "secondary", "secondary") 
        
}

_weapon_key_by_item_id = {}
for _weapon_key, _weapon in weapons.items():
    if _weapon_key != 'default' and _weapon.ItemID not in _weapon_key_by_item_id:
        _weapon_key_by_item_id[_weapon.ItemID] = _weapon_key
_weapon_key_by_item_id.update({0x0F46: 'executionersaxe', 0x26CB: 'crescentblade'})
  

    
def mobs_list (range):
    refresh_persistent_ignores()
    fil = Mobiles.Filter()
    fil.Enabled = True
    fil.RangeMax = range
    if sv['attack_blues'] == 0:
        fil.Notorieties = List[Byte](bytes([3,4,5,6]))
    elif sv['attack_blues'] == 1:
        fil.Notorieties = List[Byte](bytes([1,3,4,5,6]))
    fil.IsGhost = False
    fil.CheckIgnoreObject = True
    fil.IgnorePets = True
    #fil.CheckLineOfSight = True
    fil.Friend = False
    mobs = Mobiles.ApplyFilter(fil)
    if attack_list_serials:
        mobs = list(mobs)
        # Look up only the explicitly selected mobiles the normal filter skipped.
        excluded = {mob.Serial for mob in mobs}
        excluded.update(pet.Serial for pet in Player.Pets)
        excluded.add(Player.Serial)
        for serial in sorted(attack_list_serials - excluded):
            mob = Mobiles.FindBySerial(serial)
            if (mob and not mob.Deleted and not mob.IsGhost and
                    0 <= Player.DistanceTo(mob) <= range and not Friend.IsFriend(serial)):
                mobs.append(mob)
    accepted = []
    run_rare_check = (sv['use_checkforraremobs'] == 1 and
                      Timer.Check("rarecheck") == False)
    rare_reported = False
    for mob in mobs:
        mob_name = str(mob.Name or "").strip().lower()
        if run_rare_check and not rare_reported:
            if Mobiles.GetPropStringByIndex(mob,0) == "Rare" or Mobiles.GetPropStringByIndex(mob,1) == "Rare":
                Player.HeadMessage(20,"Rare {} around!".format(mob.Name))
                Mobiles.Message(mob, 20, 'Rare PET!' )
                Mobiles.Message(mob,15,"♥")
                Mobiles.Message(mob, 20, 'Rare PET!' )
                Mobiles.Message(mob,15,"♥")
                Mobiles.Message(mob, 20, 'Rare PET!' )
                Mobiles.Message(mob,15,"♥")
                if sv['use_stopwarwhenrare'] == 1:
                    if Player.WarMode:
                        Player.SetWarMode(False)
                    clear_weapon_special()
                    Misc.ScriptStopAll(False)
                rare_reported = True
        
        if mob.Serial in attack_list_serials:
            accepted.append(mob)
        elif mob.IsHuman and mob.Notoriety == 6 and sv['attack_red_humans'] == 0:
            if sv['use_messages'] == 1 and Timer.Check("reds") == False:
                Player.HeadMessage(40,"Ignore red: %s" % mob.Name)
                Timer.Create("reds",3000)
        elif mob_name in mobsToIgnore:
            continue
        elif mob_name in summonsToIgnore and mob.Notoriety == 6:
            continue
        elif mob.MobileID in mobileIDsToIgnore:
            continue
        elif mob.Serial in serialsToIgnore:
            continue
        else:
            accepted.append(mob)
            
    if run_rare_check:
        Timer.Create("rarecheck", 2000)
    return accepted

def changelings(range):
    fil = Mobiles.Filter()
    fil.Enabled = True
    fil.RangeMax = range
    fil.Notorieties = List[Byte](bytes([1]))
    fil.IsGhost = False
    fil.CheckIgnoreObject = False
    fil.IgnorePets = True
    fil.Friend = False    
    mobs = Mobiles.ApplyFilter(fil)
    return [mob for mob in mobs if mob.Name == Player.Name]


Player.HeadMessage(90,"Start Ultimate Attack Script v1.45 by Mike|Walker") 
Player.HeadMessage(40,"Dont forget to start the GUMP script") 
equippedweapon = Player.GetItemOnLayer('FirstValid')
if not equippedweapon:
    equippedweapon = Player.GetItemOnLayer('LeftHand')
_last_equipped_weapon_serial = equippedweapon.Serial if equippedweapon else 0
_right_hand = Player.GetItemOnLayer('RightHand')
_last_equipped_weapon_layer = ('RightHand' if equippedweapon and _right_hand
                               and _right_hand.Serial == equippedweapon.Serial else 'LeftHand')
_other_hand = Player.GetItemOnLayer('LeftHand' if _last_equipped_weapon_layer == 'RightHand' else 'RightHand')
_last_other_hand_serial = _other_hand.Serial if _other_hand else 0

if equippedweapon:
    weapon_set = _weapon_key_by_item_id.get(equippedweapon.ItemID, 'default')
    if weapon_set != 'default':
        weapon = weapons[weapon_set]
        Player.HeadMessage(60,"%s" % weapon.name)
        if weapon.singleenemyspecial == "primary":
            Player.HeadMessage(70,"Single Target: %s" % weapon.weaponspecial_primary)
        elif weapon.singleenemyspecial == "secondary":
            Player.HeadMessage(70,"Single Target: %s" % weapon.weaponspecial_secondary)
        if weapon.multienemyspecial == "primary":
            Player.HeadMessage(70,"Muli Target: %s" % weapon.weaponspecial_primary)
        elif weapon.multienemyspecial == "secondary":
            Player.HeadMessage(70,"Multi Target: %s" % weapon.weaponspecial_secondary)
else:
    Player.HeadMessage(20,"No weapon!")
    
if equippedweapon and weapon_set == 'default':
    Player.HeadMessage(20,"Unknown Weapon, using Default!")
    weapons[ 'default' ].ItemID = equippedweapon.ItemID 
    Misc.Pause(1000)
    Player.HeadMessage(50,"Single Target: %s"% weapons[ weapon_set ].weaponspecial_primary)
    Player.HeadMessage(50,"Multi Target: %s"% weapons[ weapon_set ].weaponspecial_secondary)
    Misc.Pause(1000)
    
def checkweapon():
    # equippedweapon is global: after a slayer/manual swap the feint check in
    # fighting() must see the NEW weapon, not the one from script start.
    global weapon_set, _cached_fcr, _cached_fc, _cached_castpause, lmc, lrc, equippedweapon

    # An empty hand during a swap must not select the unarmed default.
    equippedweapon = _current_weapon()

    if equippedweapon:
        weapon_set = _weapon_key_by_item_id.get(equippedweapon.ItemID, 'default')
        if weapon_set == 'default':
            weapons['default'].ItemID = equippedweapon.ItemID

    # Refresh stats after weapon/gear swap
    lmc              = (min(40, Player.LowerManaCost)) / 100
    lrc              = Player.SumAttribute("Lower Reagent Cost")
    _cached_fc       = Player.FasterCasting
    _cached_fcr      = min(6, Player.FasterCastRecovery)
    _cached_castpause = max(((6 - _cached_fcr) * 250) + serverdelay, serverdelay)

def weapon_ready():
    if ((_flow['equipment'] and _flow['equipment']['is_weapon']) or
            Misc.ReadSharedValue("attack_equip_request")):
        return False
    current = _current_weapon()
    if not current:
        if Player.HasSpecial:
            clear_weapon_special()
        return False
    if not equippedweapon or current.Serial != equippedweapon.Serial:
        checkweapon()
    return equippedweapon is not None

# ── Slayer auto-swap (weapon + talisman) ─────────────────────────────────────
# Registry lives in a per-character AttackScript_SlayerSets_<serial>.json file
# managed by the main GUMP's Slayer Sets tab. Target group is resolved by name
# table below (JSON "mob_overrides" win). Swap fires on group change, gated by
# a cooldown so mixed spawns don't thrash the weapon.
LEGACY_SLAYER_FILE = os.path.join(_script_dir, "AttackScript_SlayerSets.json")
SLAYER_FILE = os.path.join(
    _script_dir,
    "AttackScript_SlayerSets_%08X.json" % (int(Player.Serial) & 0xFFFFFFFF)
)

# First match wins — order matters: "skeletal dragon" must hit Undead before
# Reptile, "bone daemon" is covered by a seeded mob_override instead.
SLAYER_MOB_KEYWORDS = (
    ('Undead',    ("skelet","zombie","lich","wraith","bone","mumm","ghoul",
                   "spectre","specter","shade","vampire","revenant","rotting",
                   "undead","dark father","dark wisp")),
    ('Repond',    ("orc","ratman","ettin","troll","ogre","cyclops","titan",
                   "savage","headless","meer","juka","barracoon")),
    ('Arachnid',  ("spider","scorpion","terathan","mephitis")),
    ('Reptile',   ("dragon","drake","wyvern","wyrm","serpent","lizardman",
                   "ophidian","snake","alligator","basilisk","reptalon",
                   "rikktor","slith","naga")),
    ('Demon',     ("daemon","demon","imp","gargoyle","balron","succubus",
                   "fiend","semidar","moloch")),
    ('Elemental', ("elemental","efreet")),
    ('Fey',       ("pixie","wisp","treefellow","dryad","satyr","changeling",
                   "silvani","twaulo","centaur","fey")),
    ('Eodon',     ("dimetrosaur","allosaurus","tyrannosaur","triceratops",
                   "dinosaur","myrmidex","saurosaurus","najasaurus",
                   "anchisaur","gallusaurus","archaeosaurus","infernus")),
)

_slayer_weapons   = []
_slayer_talismans = []
_slayer_overrides = {}
_slayer_overrides_normalized = ()
_slayer_weapon_by_group = {}
_slayer_talisman_by_group = {}
_slayer_group_by_name = {}
_slayer_file_signature = ()
_last_slayer_target_group = None

def _index_slayer_entries(entries):
    indexed = {}
    for entry in entries:
        group = entry.get('group')
        if group not in indexed:
            indexed[group] = entry
    return indexed

def load_slayer_sets(force=False):
    global _slayer_weapons, _slayer_talismans, _slayer_overrides
    global _slayer_overrides_normalized, _slayer_weapon_by_group
    global _slayer_talisman_by_group, _slayer_group_by_name
    global _slayer_file_signature
    try:
        if (not os.path.exists(SLAYER_FILE) and
                os.path.exists(LEGACY_SLAYER_FILE)):
            with open(LEGACY_SLAYER_FILE, 'r') as f:
                legacy_data = json.load(f)
            with open(SLAYER_FILE, 'w') as f:
                json.dump(legacy_data, f, indent=2)
            Player.HeadMessage(68, "Legacy Slayer sets imported for this character")

        exists = os.path.exists(SLAYER_FILE)
        signature = ((os.path.getmtime(SLAYER_FILE), os.path.getsize(SLAYER_FILE))
                     if exists else None)
        if not force and signature == _slayer_file_signature:
            return False

        if exists:
            with open(SLAYER_FILE, 'r') as f:
                data = json.load(f)
            _slayer_weapons   = data.get('weapons', [])
            _slayer_talismans = data.get('talismans', [])
            _slayer_overrides = data.get('mob_overrides', {})
        else:
            _slayer_weapons = []
            _slayer_talismans = []
            _slayer_overrides = {}
        _slayer_overrides_normalized = tuple(
            (pattern.lower(), group)
            for pattern, group in _slayer_overrides.items()
        )
        _slayer_weapon_by_group = _index_slayer_entries(_slayer_weapons)
        _slayer_talisman_by_group = _index_slayer_entries(_slayer_talismans)
        _slayer_group_by_name.clear()
        _slayer_file_signature = signature
        return True
    except Exception as e:
        Player.HeadMessage(30, "Slayer sets load failed: %s" % str(e))
        return False

load_slayer_sets(True)

def slayer_group_for_mob(mob):
    try:
        name = (mob.Name or "").lower()
    except:
        return 'none'
    cached = _slayer_group_by_name.get(name)
    if cached is not None:
        return cached
    for pattern, group in _slayer_overrides_normalized:
        if pattern in name:
            _slayer_group_by_name[name] = group
            return group
    for group, kws in SLAYER_MOB_KEYWORDS:
        for kw in kws:
            if kw in name:
                _slayer_group_by_name[name] = group
                return group
    _slayer_group_by_name[name] = 'none'
    return 'none'

def _slayer_pick(indexed_entries, group):
    # exact group first; otherwise fall back to a registered neutral
    # ("none") item so leaving a slayer zone re-equips your default weapon.
    entry = indexed_entries.get(group)
    if entry is not None or group == 'none':
        return entry
    return indexed_entries.get('none')

def _current_weapon():
    w = Player.GetItemOnLayer('FirstValid')
    if not w:
        w = Player.GetItemOnLayer('LeftHand')
    if (w and w.Serial == _last_other_hand_serial and
            w.Serial != _last_equipped_weapon_serial):
        return None
    return w

def reequip_last_weapon():
    global _last_equipped_weapon_serial, _last_equipped_weapon_layer, _last_other_hand_serial
    if _flow['equipment'] or Misc.ReadSharedValue("attack_equip_request"):
        return
    other_layer = 'LeftHand' if _last_equipped_weapon_layer == 'RightHand' else 'RightHand'
    other = Player.GetItemOnLayer(other_layer)
    hand = Player.GetItemOnLayer(_last_equipped_weapon_layer)
    if hand or (other and other.Serial != _last_other_hand_serial):
        current = hand or other
        if not hand:
            _last_equipped_weapon_layer = other_layer
            other = None
        _last_equipped_weapon_serial = current.Serial
        _last_other_hand_serial = other.Serial if other else 0
        _flow['weapon'] = 'EQUIPPED'
        return
    if _flow['weapon'] == 'EQUIPPED':
        _flow['weapon'] = 'SWAPPING'
        Timer.Create('weapon_swap_grace', 1200)
        return
    if Timer.Check('weapon_swap_grace'):
        return
    _flow['weapon'] = 'RECOVERING'
    if not _last_equipped_weapon_serial or Timer.Check('disarm_reequip'):
        return
    item = Items.FindBySerial(_last_equipped_weapon_serial)
    if item and item_is_in_backpack(item):
        Timer.Create('disarm_reequip', 1000)
        Player.EquipItem(item.Serial)

def _slayer_equip(entry, is_weapon):
    if _flow['equipment'] or Misc.ReadSharedValue("attack_equip_request"):
        return False
    cur = _current_weapon() if is_weapon else Player.GetItemOnLayer('Talisman')
    if cur and cur.Serial == entry.get('serial', 0):
        return False
    item = Items.FindBySerial(entry.get('serial', 0))
    if not item or not item_is_in_backpack(item):
        if Timer.Check('slayermissing') == False:
            Player.HeadMessage(30, "Slayer item missing: %s" % entry.get('name', '?'))
            Timer.Create('slayermissing', 10000)
        return False
    layer = 'Talisman'
    if is_weapon:
        right = Player.GetItemOnLayer('RightHand')
        layer = 'RightHand' if right and cur and right.Serial == cur.Serial else 'LeftHand'
        _flow['weapon'] = 'SWAPPING'
    _flow['equipment'] = {'serial': item.Serial, 'layer': layer,
                          'is_weapon': is_weapon, 'name': entry.get('name', '?'),
                          'stage': 'UNEQUIP'}
    return True


def advance_equipment():
    request = Misc.ReadSharedValue("attack_equip_request")
    if request:
        # A manual request supersedes an automatic swap still awaiting confirmation.
        Misc.SetSharedValue("attack_equip_request", "")
        _flow['equipment'] = None
        data = json.loads(str(request))
        _slayer_equip(data, data['is_weapon'])
    job = _flow['equipment']
    if not job:
        return
    Timer.Create('attack_inventory_busy', 1800)
    item = Items.FindBySerial(job['serial'])
    current = _current_weapon() if job['is_weapon'] else Player.GetItemOnLayer('Talisman')
    if current and current.Serial == job['serial']:
        _flow['equipment'] = None
        if job['is_weapon']:
            _flow['weapon'] = 'EQUIPPED'
            checkweapon()
        if sv['use_messages'] == 1:
            Player.HeadMessage(60, "Equipped: %s" % job['name'])
        return
    if not item or not item_is_in_backpack(item):
        _flow['equipment'] = None
        return
    if job['stage'] == 'UNEQUIP':
        if current:
            Player.UnEquipItemByLayer(job['layer'])
        Timer.Create('equipment_step', 600)
        job['stage'] = 'EQUIP'
    elif job['stage'] == 'EQUIP' and not Timer.Check('equipment_step'):
        Player.EquipItem(job['serial'])
        Timer.Create('equipment_step', 1500)
        job['stage'] = 'CONFIRM'
    elif job['stage'] == 'CONFIRM' and not Timer.Check('equipment_step'):
        Player.HeadMessage(30, "Equip failed: %s" % job['name'])
        _flow['equipment'] = None
        _flow['weapon'] = 'SWAPPING'
        Timer.Create('weapon_swap_grace', 1200)

def slayer_swap_tick(nearest):
    global _last_slayer_target_group
    if sv['use_slayer_swap'] != 1 and sv['use_slayer_talisman'] != 1:
        return
    # pick up registrations the main GUMP saved while we run
    if Timer.Check('slayerreload') == False:
        load_slayer_sets()
        Timer.Create('slayerreload', 5000)
    group = slayer_group_for_mob(nearest)
    if group != _last_slayer_target_group:
        Misc.SetSharedValue("slayer_target_group", group)
        _last_slayer_target_group = group
    # manual HOLD from the slayer gump: respect the player's pick until the
    # target group actually changes, then hand control back to auto.
    if Misc.ReadSharedValue("slayer_hold") == 1:
        if group == Misc.ReadSharedValue("slayer_hold_group"):
            return
        Misc.SetSharedValue("slayer_hold", 0)
    if Timer.Check('slayerswap') != False:
        return
    if Player.SpellIsEnabled("Onslaught"):
        return   # don't drop a readied Onslaught for a swap
    swapped = False
    if sv['use_slayer_swap'] == 1:
        e = _slayer_pick(_slayer_weapon_by_group, group)
        if e and _slayer_equip(e, True):
            swapped = True
    if sv['use_slayer_talisman'] == 1:
        e = _slayer_pick(_slayer_talisman_by_group, group)
        if e and _slayer_equip(e, False):
            swapped = True
    if swapped:
        Timer.Create('slayerswap', 3000)
# ─────────────────────────────────────────────────────────────────────────────

### Set the options if you dont have the skills
if not Player.BuffsExist("Saving Throw") or not Player.GetRealSkillValue('Swordsmanship') >= 90:
    Misc.SetSharedValue("use_onslaught",0)

# Chivalry    
if Player.GetSkillValue('Chivalry') < 5:
    Misc.SetSharedValue("use_removecurse",0)
    Misc.SetSharedValue("use_removepoison",0)
if Player.GetSkillValue('Chivalry') < 15:
    Misc.SetSharedValue("use_cw",0)
if Player.GetSkillValue('Chivalry') < 25:
    Misc.SetSharedValue("use_df",0)
if Player.GetSkillValue('Chivalry') < 45:
    Misc.SetSharedValue("use_eoo",0)
    
# Bushido    
if Player.GetSkillValue('Bushido') < 25:
    Misc.SetSharedValue("use_confidence",0)
if Player.GetSkillValue('Bushido') < 40:
    Misc.SetSharedValue("use_ca",0)
if Player.GetSkillValue('Bushido') < 50:
    Misc.SetSharedValue("use_lightningstrike",0)
if Player.GetSkillValue('Bushido') < 60:
    Misc.SetSharedValue("use_evasion",0)
if Player.GetSkillValue('Bushido') < 70:
    Misc.SetSharedValue("use_momentumstrike",0)

#Spellweaving 
if Player.GetSkillValue('Spellweaving') < 10:
    Misc.SetSharedValue("use_immolatingweapon",0)
    Misc.SetSharedValue("use_thunderstorm",0)
if Player.GetSkillValue('Spellweaving') < 38:
    Misc.SetSharedValue("use_summonfeys",0)

# Misc    
if Player.GetSkillValue('Parry') < 10:
    Misc.SetSharedValue("use_ca",0)
    
if _is_ranged_build:
    changelingrange = 10 
    
if Player.GetSkillValue('Healing') > 30 or Player.GetSkillValue('Veterinary') > 30:
    Misc.SetSharedValue("use_bandages",1)

if Player.GetSkillValue('Necromancy') >= 99:    
    Misc.SetSharedValue("use_vampiricembrace",1)
    
if Player.GetSkillValue('Archery') >= 40:   
    Misc.SetSharedValue("use_arrows",1)
    
if Player.GetRealSkillValue('Archery') < 90:    
    Misc.SetSharedValue("use_playingtheodds",0)
    
# Check for Tactics and weapon skill to execute the weapon specials
if Player.GetSkillValue('Tactics') < 30:
    Player.HeadMessage(20,"Tactics skill is too low. Disable All Weapon Specials!")
    Misc.SetSharedValue("use_weaponspecialprimary",0)
    Misc.SetSharedValue("use_weaponspecialsecondary",0)
    Misc.Pause(1000)
    
elif Player.GetSkillValue('Tactics') < 60:
    Player.HeadMessage(20,"Tactics skill is too low. Disable Secondary Weapon Special!")
    Misc.SetSharedValue("use_weaponspecialsecondary",0)
    Misc.Pause(1000)
    
if Player.GetSkillValue('Mace Fighting') < 70 and Player.GetSkillValue('Fencing') < 70 and Player.GetSkillValue('Swordsmanship') < 70 and \
    Player.GetSkillValue('Archery') < 70 and Player.GetSkillValue('Throwing') < 70:
        Player.HeadMessage(20,"Weapon skill is too low. Disable Weapon Specials!")
        Misc.SetSharedValue("use_weaponspecialprimary",0)
        Misc.Pause(1000)
        
elif Player.GetSkillValue('Mace Fighting') < 90 and Player.GetSkillValue('Fencing') < 90 and Player.GetSkillValue('Swordsmanship') < 90 and \
    Player.GetSkillValue('Archery') < 90 and Player.GetSkillValue('Throwing') < 90:
        Player.HeadMessage(20,"Weapon skill is too low. Disable Secondary Weapon Special!")
        Misc.SetSharedValue("use_weaponspecialsecondary",0)   
        Misc.Pause(1000)

####################################
    
lmc = (min(40,Player.LowerManaCost))/100
lrc = Player.SumAttribute("Lower Reagent Cost")

# Cached gear stats
_cached_fcr       = min(6, Player.FasterCastRecovery)
_cached_fc        = Player.FasterCasting          # raw, caps applied in calc functions
_cached_castpause = ((6 - _cached_fcr) * 250) + serverdelay

# Cached mana reduction from combat skills
_cached_totalskills = (
    Player.GetSkillValue('Swordsmanship') + Player.GetSkillValue('Tactics') +
    Player.GetSkillValue('Mace Fighting') + Player.GetSkillValue('Fencing') +
    Player.GetSkillValue('Archery')       + Player.GetSkillValue('Parry') +
    Player.GetSkillValue('Lumberjacking') + Player.GetSkillValue('Stealth') +
    Player.GetSkillValue('Throwing')      + Player.GetSkillValue('Poisoning') +
    Player.GetSkillValue('Bushido')       + Player.GetSkillValue('Ninjitsu')
)

if _cached_totalskills >= 300:   _cached_manareduction = 10
elif _cached_totalskills >= 200: _cached_manareduction = 5
else:                            _cached_manareduction = 0

def get_weaponabilitiesmanacost(basemana):
    manacostscalar = 1
    if Player.BuffsExist("Mind Rot"): 
        manacostscalar += .25
    manacostscalar -= lmc
    requiredmana = int((basemana - _cached_manareduction) * manacostscalar)
    # Repeated weapon specials cost double mana for three seconds after use.
    # The optional GUMP cooldown is tracked separately.
    if Timer.Check("weaponspecial_mana") == True:
        requiredmana *= 2
    return requiredmana

def longalarm():
    for i in range(0,5):
        winsound.Beep(1000,300)
        winsound.Beep(1000,300)
        winsound.Beep(1000,300)
        winsound.Beep(1000,800)
        
def legendarycheck():
    global _legendary_journal_timestamp
    entries = Journal.GetJournalEntry(_legendary_journal_timestamp)
    for entry in entries:
        if entry.Timestamp > _legendary_journal_timestamp:
            _legendary_journal_timestamp = entry.Timestamp
    if sv['use_checkforlegendaries'] != 1:
        return

    texts = [(entry.Text or "").lower() for entry in entries]
    if any("you sense a legendary" in text or
           "senses a legendary" in text for text in texts):
        Player.HeadMessage(20,"Legendary pet around!")
        Player.HeadMessage(20,"Legendary pet around!")
        Player.HeadMessage(20,"Legendary pet around!")
        longalarm()
    elif any("a curious creature apparates nearby" in text
             for text in texts):
        Player.HeadMessage(40,"Astral Pet around!")
        Player.HeadMessage(40,"Astral Pet around!")
        Player.HeadMessage(40,"Astral Pet around!")
        longalarm()

def calc_castspeed(spellcasttime):
    fcmin = 250
    fc = min(2, _cached_fc)
    if Player.BuffsExist('Protection'): 
        fc = _cached_fc - 2
    castspeed = spellcasttime - (fc * 250) + serverdelay + fcmin
    if castspeed < (serverdelay + fcmin): castspeed = serverdelay + fcmin
    return castspeed

def calc_castspeed_chiv_sw(spellcasttime):
    fcmin = 250
    fc = min(4, _cached_fc)
    if Player.BuffsExist('Protection'):
        fc = _cached_fc - 2
    castspeed = spellcasttime - (fc * 250) + serverdelay + fcmin
    if castspeed < (serverdelay + fcmin): castspeed = serverdelay + fcmin
    return castspeed

def trappedcrate():
    if sv['use_trappedcrate'] == 1 and Player.BuffsExist("Paralyze"):
        crate = Items.FindByID(0x0E7E, -1, Player.Backpack.Serial, 0, False)
        if not crate:
            Player.HeadMessage(20, "No trapped crate!")
        else:
            Player.HeadMessage(50, "Use trapped crate!")
            Items.UseItem(crate)

def binding_bracelet():
    global _binding_journal_timestamp
    entries = Journal.GetJournalEntry(_binding_journal_timestamp)
    for entry in entries:
        if (entry.Text and COLOSSAL_STUN_MESSAGE in entry.Text and
                Timer.Check(BINDING_BRACELET_TIMER) == False):
            bracelet = Items.FindByID(
                BINDING_BRACELET_ID,
                BINDING_BRACELET_HUE,
                Player.Backpack.Serial,
                -1,
                True)
            if bracelet:
                Items.UseItem(bracelet)
                Timer.Create(BINDING_BRACELET_TIMER, 3000)
                Player.HeadMessage(68, "Binding bracelet activated")
            else:
                Player.HeadMessage(30, "Binding bracelet not found")
        if entry.Timestamp > _binding_journal_timestamp:
            _binding_journal_timestamp = entry.Timestamp



def clear_stuck_cursor():
    if (sv['activeattack'] != 1 or not Target.HasTarget() or
            Misc.ReadSharedValue("attack_gump_targeting") == 1 or
            Timer.Check('attack_external_target_busy')):
        _flow['cursor_watch'] = None
        return
    flags = (Target.HasTarget('Beneficial'), Target.HasTarget('Harmful'))
    if _flow['cursor_watch'] != flags:
        _flow['cursor_watch'] = flags
        Timer.Create('stuck_target_cursor', 3000)
    elif not Timer.Check('stuck_target_cursor'):
        Target.Cancel()
        _flow['cursor_watch'] = None
        if _flow['cursor']:
            release_cursor()
        _flow['cursor_used'] = True
        if sv['use_messages'] == 1:
            Player.HeadMessage(30, "Cleared stuck target cursor")


def release_cursor(cancel=False):
    job = _flow['cursor']
    if (job and cancel and Target.HasTarget() and not Target.HasTarget('Beneficial') and
            Misc.ReadSharedValue("attack_gump_targeting") != 1):
        if (job['kind'] not in ('reaper', 'flaming_shot') or
                (Target.HasTarget('Neutral') and not Timer.Check('attack_external_target_busy'))):
            Target.Cancel()
    _flow['cursor'] = None
    _flow['cursor_watch'] = None
    _flow['cursor_used'] = True
    Misc.SetSharedValue("attack_cursor_owner", "")


def cursor_available():
    return (not _flow['cursor'] and not _flow['cursor_used'] and
            Misc.ReadSharedValue("attack_gump_targeting") != 1 and
            not Target.HasTarget() and not Timer.Check('spells') and
            not Timer.Check('attack_external_target_busy'))


def start_cursor(kind, target, request, timeout=1000):
    if not cursor_available():
        return False
    _flow['cursor'] = {'kind': kind, 'target': target}
    _flow['cursor_used'] = True
    Misc.SetSharedValue("attack_cursor_owner", kind)
    Timer.Create('owned_cursor', timeout)
    cleanup_ms = 1000 if kind in ('honor', 'reaper', 'flaming_shot') else 4000
    Timer.Create('owned_cursor_cleanup', timeout + cleanup_ms)
    try:
        request()
    except:
        release_cursor(cancel=True)
        raise
    return True


def service_cursor():
    global _last_pet_target_serial, use_honor_fix
    job = _flow['cursor']
    if not job:
        return
    kind = job['kind']
    if kind in ('giftoflife', 'giftofrenewal'):
        if not Timer.Check('owned_cursor'):
            release_cursor()
        elif (not Timer.Check('attack_external_target_busy') and
              Misc.ReadSharedValue("attack_gump_targeting") != 1 and
              Target.HasTarget('Beneficial')):
            Target.TargetExecute(job['target'])
            if not Target.HasTarget():
                Timer.Create('spells', max(1, _cached_castpause))
                release_cursor()
        return
    mastery_cursor = kind in ('reaper', 'flaming_shot')
    if (Target.HasTarget('Beneficial') or
            Misc.ReadSharedValue("attack_gump_targeting") == 1 or
            (mastery_cursor and (Target.HasTarget('Harmful') or
                                Timer.Check('attack_external_target_busy')))):
        job['cancel'] = True
        if not Timer.Check('owned_cursor_cleanup'):
            release_cursor()
        return
    target = job['target']
    valid = not target.Deleted
    if kind in ('honor', 'pet'):
        valid = (valid and sv['activeattack'] == 1 and
                 not Player.BuffsExist('Bload Oath (curse)'))
        if kind == 'honor':
            valid = (valid and sv['use_honor'] == 1 and target.HitsMax > 0 and
                     target.Hits == target.HitsMax and
                     Player.DistanceTo(target) <= min(sv['honordistance'], 12))
        else:
            valid = (valid and sv['use_pet_sync'] == 1 and
                     Player.DistanceTo(target) <= sv['attackrange'])
    elif mastery_cursor:
        setting = 'use_summon_reaper' if kind == 'reaper' else 'use_flaming_shot'
        valid = (valid and sv['activeattack'] == 1 and sv.get(setting) == 1 and
                 not getattr(target, 'IsGhost', False) and not Player.BuffsExist('Bload Oath (curse)') and
                 0 <= Player.DistanceTo(target) <= 10)
    else:
        valid = valid and item_is_in_backpack(target)
    if not valid or not Timer.Check('owned_cursor'):
        job['cancel'] = True
    if job.get('cancel'):
        # A cancelled request can still produce a delayed server cursor.
        if Target.HasTarget():
            release_cursor(cancel=True)
        elif not Timer.Check('owned_cursor_cleanup'):
            release_cursor()
        return
    if not Target.HasTarget() or (mastery_cursor and not Target.HasTarget('Neutral')):
        return
    if kind == 'reaper':
        # Place on the caster's side of the enemy, clear of both mobiles.
        position, player_position = target.Position, Player.Position
        dx = (player_position.X > position.X) - (player_position.X < position.X)
        dy = (player_position.Y > position.Y) - (player_position.Y < position.Y)
        if dx == 0 and dy == 0:
            dx = 1
        elif (position.X + dx, position.Y + dy) == (player_position.X, player_position.Y):
            dx, dy = -dy, dx
        Target.TargetExecute(position.X + dx, position.Y + dy, position.Z)
    else:
        Target.TargetExecute(target.Serial)
    # Razor can reject targeting without consuming the cursor; keep ownership.
    if Target.HasTarget():
        return
    if kind == 'pet':
        _last_pet_target_serial = target.Serial
    elif kind == 'honor':
        _flow['honor_target'] = target.Serial
        use_honor_fix = 0
        if not Timer.Check('spamhonor') and sv['use_messages'] == 1:
            Player.HeadMessage(55, "Honor target sent: %s" % target.Name)
            Timer.Create('spamhonor', 1500)
    elif mastery_cursor:
        Timer.Create('spells', max(1, _cached_castpause))
        if kind == 'flaming_shot':
            Timer.Create('flaming_shot_retry', 1)
    release_cursor()


def cast_action(cast, spell, *args):
    if (_flow['spell_used'] or _flow['cursor'] or Target.HasTarget() or
            Misc.ReadSharedValue("attack_gump_targeting") == 1 or
            Timer.Check('spells') or Timer.Check('attack_external_target_busy') or Player.Paralized):
        return False
    if _flow['melee']:
        safe_move = spell in ('Counter Attack', 'Confidence', 'Evasion', 'Onslaught',
                              'Honorable Execution', 'Death Strike', 'Focus Attack',
                              'Backstab', 'Lightning Strike', 'Momentum Strike', 'Mirror Image',
                              'White Tiger Form', 'Enemy Of One', 'Consecrate Weapon',
                              'Divine Fury', 'Curse Weapon', 'Attune Weapon',
                              'Immolating Weapon', 'Playing The Odds', 'Holy Light',
                              'Thunderstorm', 'Summon Fey', 'Mana Shield')
        curse_rescue = spell == 'Remove Curse' and Player.BuffsExist('Bload Oath (curse)')
        if not (safe_move or curse_rescue):
            return False
    attack_move = spell in ('Onslaught', 'Honorable Execution', 'Death Strike',
                            'Focus Attack', 'Backstab', 'Lightning Strike', 'Momentum Strike')
    if attack_move and (_flow['ability_used'] or Player.HasSpecial or
                        Timer.Check('weaponspecial_arm')):
        return False
    cast(spell, *args)
    _flow['spell_used'] = True
    if attack_move:
        _flow['ability_used'] = True
    Timer.Create('spells', 250)
    return True


def mortal_strike_timer(serial):
    return 'dexxer_mortal_strike_%X' % serial


def arm_weapon_special(slot, opening_target=None, override_key=None):
    if _flow['ability_used']:
        return False
    if opening_target is None and (Player.HasSpecial or Timer.Check('weaponspecial_arm') or
                                   (not override_key and weapon_special_on_cooldown())):
        return False
    if not weapon_ready():
        return False
    if Player.SpellIsEnabled('Onslaught') or Timer.Check('blockspecials'):
        return False
    mortal_cooldown = 0
    if slot == 'secondary' and not override_key:
        mortal_cooldown = getattr(weapons.get(weapon_set), 'mortal_strike_cooldown_ms', 0)
        target = _flow['last_attack'] if opening_target is None else opening_target
        if mortal_cooldown and Timer.Check(mortal_strike_timer(target)):
            return False
    if slot == 'primary':
        Player.WeaponPrimarySA()
    else:
        Player.WeaponSecondarySA()
    _flow['special_was_armed'] = Player.HasSpecial
    _flow['special_clear_requested'] = False
    _flow['ability_used'] = True
    _flow['special_slot'] = slot
    _flow['override_key'] = override_key
    _flow['special_weapon'] = equippedweapon.Serial
    _flow['mortal_strike_cooldown_ms'] = mortal_cooldown
    Timer.Create('weaponspecial_arm', WEAPON_SPECIAL_ARM_DEBOUNCE_MS)
    return True



def dresslist(): 
    if Timer.Check('attack_combat_busy') or Timer.Check('attack_inventory_busy'):
        return
    if sv['use_dresslist'] == 1:
        name = str(sv['dresslist_name'] or "").strip()
        if name:
            Dress.ChangeList(name)
            Dress.DressFStart()
        
def check_townbuff():
    if sv['use_townbuff'] ==1:
        if not Player.BuffsExist ("City Trade Deal Buff"):
            Player.HeadMessage(20,"NO Town Bonus!")

def counterattack():
    if sv['use_ca'] == 1:
        if not Player.BuffsExist('Confidence') and not Player.BuffsExist('Evasion') and Timer.Check('spells') == False:
            if not Player.BuffsExist('Counter Attack') and Player.Hits >= Player.HitsMax * 0.50 and Player.Mana >= (5 - (5 * lmc)) and not Player.Paralized:
                if sv['use_messages'] == 1:
                    Player.HeadMessage(80,"Counter Attack!") 
                if not cast_action(Spells.CastBushido, "Counter Attack"):
                    return
                Timer.Create('spells',calc_castspeed_chiv_sw(250) + _cached_castpause)

def onslaught(nearest):
    # Single-target only: Onslaught on the mob currently being attacked.
    # CastMastery with no target -> server applies it to the current combatant.
    # Recast is timed to Onslaught's ~6.2s active duration, which naturally
    # yields ~4 weapon-special swings in between. blockspecials keeps a weapon
    # special from arming and cancelling the readied Onslaught.
    global nearestonslaught, _onslaught_journal_timestamp
    entries = Journal.GetJournalEntry(_onslaught_journal_timestamp)
    for entry in entries:
        if entry.Timestamp > _onslaught_journal_timestamp:
            _onslaught_journal_timestamp = entry.Timestamp
    if sv['use_onslaught'] != 1:
        return

    if any(entry.Text and "you deliver an onslaught" in entry.Text.lower()
           for entry in entries):
        nearestonslaught = nearest.Serial
        Timer.Create('onslaught',6200)
        Timer.Create('blockspecials',100)

    if Player.Hits < Player.HitsMax * 0.50 or Player.Mana < (20 - (20 * lmc)):
        return

    # Recast on target switch while the timer is still running...
    if not Player.SpellIsEnabled("Onslaught") and Timer.Check('onslaught') == True:
        if nearest.Serial != nearestonslaught:
            if not cast_action(Spells.CastMastery, 'Onslaught'):
                return
            Timer.Create('onslaught',1300)
            Timer.Create('blockspecials',1300)

    # ...or when the ~6.2s Onslaught duration has lapsed.
    if not Player.SpellIsEnabled("Onslaught") and Timer.Check('onslaught') == False:
        if not cast_action(Spells.CastMastery, 'Onslaught'):
            return
        Timer.Create('onslaught',1300)
        Timer.Create('blockspecials',1300)

def use_potion(pot, cooldown):
    _pending_potions[cooldown] = (pot.Serial, pot.Amount)
    Timer.Create(cooldown + '_confirm', 1000)
    Timer.Create(cooldown + '_retry', 3000)
    Items.UseItem(pot)


def auto_potion():
    # Non-spell quaff — pots do NOT break swing rhythm or VE leech.
    # Each branch is gated on its own cooldown timer.
    # One pot per tick: first match returns to avoid stacking pauses.

    # Confirm consumption on later ticks without blocking combat.
    for cooldown, (serial, amount) in list(_pending_potions.items()):
        remaining = Items.FindBySerial(serial)
        if remaining is None or remaining.Deleted or remaining.Amount < amount:
            Timer.Create(cooldown, 10500)
            del _pending_potions[cooldown]
        elif Timer.Check(cooldown + '_retry') == False:
            del _pending_potions[cooldown]

    # 1) Greater Refresh — stam recovery (archer swing-speed lifeline)
    if (sv['use_pot_refresh'] == 1 and Timer.Check('pot_refresh') == False
            and Timer.Check('pot_refresh_retry') == False):
        pct = float(sv['stam_pot_pct']) / 100.0
        if Player.StamMax > 0 and Player.Stam < Player.StamMax * pct:
            pot = None
            if Timer.Check('pot_refresh_missing') == False:
                pot = Items.FindByID(0x0F0B, -1, Player.Backpack.Serial, -1, True)
            if pot:
                use_potion(pot, 'pot_refresh')
                return
            if Timer.Check('pot_refresh_missing') == False:
                Timer.Create('pot_refresh_missing', 1000)

    # 2) Greater Cure — poisoned with no Chiv mana for Cleanse by Fire
    if (sv['use_pot_cure'] == 1 and Timer.Check('pot_cure') == False
            and Timer.Check('pot_cure_retry') == False):
        if Player.Poisoned and Player.Mana < (10 - (10 * lmc)):
            pot = None
            if Timer.Check('pot_cure_missing') == False:
                pot = Items.FindByID(0x0F07, -1, Player.Backpack.Serial, -1, True)
            if pot:
                use_potion(pot, 'pot_cure')
                return
            if Timer.Check('pot_cure_missing') == False:
                Timer.Create('pot_cure_missing', 1000)

    # 3) Emergency Heal pot — last-resort fallback at very low HP
    # Pots are NOT spells -> doesn't violate VE rule (no spell-heal in combat).
    if (sv['use_pot_heal_emergency'] == 1 and Timer.Check('pot_heal') == False
            and Timer.Check('pot_heal_retry') == False):
        pct = float(sv['heal_pot_pct']) / 100.0
        if Player.HitsMax > 0 and Player.Hits < Player.HitsMax * pct:
            pot = None
            if Timer.Check('pot_heal_missing') == False:
                pot = Items.FindByID(0x0F0C, -1, Player.Backpack.Serial, -1, True)
            if pot:
                use_potion(pot, 'pot_heal')
                return
            if Timer.Check('pot_heal_missing') == False:
                Timer.Create('pot_heal_missing', 1000)

def sync_pet_target(nearest):
    if (sv['use_pet_sync'] != 1 or Player.Followers <= 0 or nearest is None or
            Player.BuffsExist('Bload Oath (curse)') or
            _last_pet_target_serial == nearest.Serial or Timer.Check('pet_sync')):
        return
    if start_cursor('pet', nearest, lambda: Player.ChatSay("all kill")):
        Timer.Create('pet_sync', 2000)

def pick_target(victims_dist):
    # Score-based target picker. Higher score wins.
    # Up-rank casters/healers/paragons; closer is better otherwise.
    if not victims_dist:
        return None
    best = None
    best_score = None
    for m, d in victims_dist:
        s = -float(d)  # closer is better, by default
        try:
            if m.YellowHits:
                s += 100.0
            mid = m.MobileID
            if mid in SMART_TARGET_CASTER_IDS:
                s += 500.0
            if mid in SMART_TARGET_HEALER_IDS:
                s += 300.0
        except:
            pass
        if best_score is None or s > best_score:
            best = m
            best_score = s
    return best

def pick_weapon_special(nearest, weapon):
    # Context-aware weapon-special slot picker for single-target fights.
    # Returns "primary", "secondary", or None.
    # Priority (highest first):
    #   1) Mortal Strike on paragons (YellowHits) or known healer IDs
    #      -> lock out enemy self-heals while you grind them down.
    #   2) Paralyzing / Concussion Blow on known caster IDs
    #      -> interrupt mid-cast for a free swing window.
    #   3) Armor Ignore as finisher when nearest is the current Onslaught
    #      target AND HP bar <= 25%.
    #   4) Fall back to the weapon's configured singleenemyspecial.

    def slot_for(*names):
        for n in names:
            if weapon.weaponspecial_primary == n:
                return "primary"
            if weapon.weaponspecial_secondary == n:
                return "secondary"
        return None

    try:
        mid = nearest.MobileID
        is_paragon = nearest.YellowHits
        low_hp = (nearest.HitsMax > 0 and (nearest.Hits / float(nearest.HitsMax)) <= 0.25)
    except:
        mid = 0
        is_paragon = False
        low_hp = False

    if is_paragon or mid in SMART_TARGET_HEALER_IDS:
        slot = slot_for("Mortal Strike")
        if slot:
            return slot

    if mid in SMART_TARGET_CASTER_IDS:
        slot = slot_for("Paralyzing Blow", "Concussion Blow")
        if slot:
            return slot

    if low_hp and nearestonslaught != 0 and nearest.Serial == nearestonslaught:
        slot = slot_for("Armor Ignore")
        if slot:
            return slot

    return weapon.singleenemyspecial


def preferred_weapon_special(weapon, nearest=None, multiple=False):
    if getattr(weapon, 'mortal_strike_cooldown_ms', 0):
        target = _flow['last_attack'] if nearest is None else nearest.Serial
        if sv['use_weaponspecialsecondary'] != 0 and not Timer.Check(mortal_strike_timer(target)):
            return 'secondary'
        return 'primary'
    if multiple:
        return weapon.multienemyspecial
    if nearest is not None and sv['use_smart_specials'] == 1:
        return pick_weapon_special(nearest, weapon)
    return weapon.singleenemyspecial


def ready_override_slots(mode):
    # Least recently consumed first. Equal timestamps favor primary.
    now = time.time()
    ready = []
    for slot in ('primary', 'secondary'):
        key = mode + '_' + slot
        if sv.get(key) != 1 or not sv['use_weaponspecial' + slot]:
            continue
        last = _flow.get(key)
        if last is None or now >= last + sv.get(key + '_ms', 0) / 1000.0:
            ready.append(slot)
    return sorted(ready, key=lambda slot: _flow.get(mode + '_' + slot, -1))


def prepare_override_special(mode, opening_target):
    if sv['disable_weaponspecials'] == 1:
        return
    slots = ready_override_slots(mode)
    if opening_target is not None:
        slots.sort(key=lambda slot: not sv.get(mode + '_' + slot + '_reset'))
        if not slots or not sv.get(mode + '_' + slots[0] + '_reset'):
            opening_target = None
    if Player.HasSpecial and opening_target is None:
        if (_flow.get('special_slot') and not _flow['special_clear_requested'] and
                (_flow['special_slot'] not in slots or
                 _flow.get('override_key') != mode + '_' + _flow['special_slot'])):
            clear_weapon_special()
        return
    for slot in slots:
        key = mode + '_' + slot
        # Selecting the same queued ability again would toggle it off.
        if (Player.HasSpecial and _flow['special_slot'] == slot and
                _flow['special_weapon'] == equippedweapon.Serial):
            _flow['override_key'] = key
            _flow['mortal_strike_cooldown_ms'] = 0
            return
        name = getattr(weapons[weapon_set], 'weaponspecial_' + slot)
        if Player.Mana >= get_weaponabilitiesmanacost(weapon_special_base_mana(name)):
            target = opening_target if sv.get(key + '_reset') else None
            if arm_weapon_special(slot, target, key) and sv['use_messages'] == 1:
                Player.HeadMessage(70, name)
            return


def prepare_mortal_strike_opener(nearest):
    weapon = weapons.get(weapon_set)
    if (not getattr(weapon, 'mortal_strike_cooldown_ms', 0) or
            nearest.Serial == _flow['last_attack'] or sv['disable_weaponspecials'] == 1 or
            sv['use_weaponspecialsecondary'] == 0):
        return
    if Timer.Check(mortal_strike_timer(nearest.Serial)):
        if (Player.HasSpecial and _flow['special_slot'] == 'secondary' and
                _flow['special_weapon'] == equippedweapon.Serial and
                not _flow['special_clear_requested']):
            clear_weapon_special()
        return
    if Player.Mana >= get_weaponabilitiesmanacost(30):
        if arm_weapon_special('secondary', opening_target=nearest.Serial) and sv['use_messages'] == 1:
            Player.HeadMessage(70, weapon.weaponspecial_secondary)

def honorable_execution(nearest):
    # Bushido finisher — fire only when killshot likely.
    # On kill: -resist self-debuff suppressed, +HCI/+SSI ~20s reward buff.
    # NOTE: nearest.Hits is HP-bar value (0..HitsMax bar), not absolute HP -> use ratio.
    if sv['use_he'] != 1:
        return
    if nearest is None or nearest.HitsMax <= 0:
        return
    if Player.BuffsExist('Honorable Execution'):
        return
    if Player.HasSpecial:
        return
    if Player.Paralized:
        return
    if Timer.Check('he_cd') != False:
        return
    if Player.DistanceTo(nearest) > 1 or nearest.Hits <= 0:
        return
    # mana check — HE base cost ~25 mana, lmc-scaled
    if Player.Mana < (25 - (25 * lmc)):
        return
    # killshot window — nearest at/below configured % of max HP bar
    pct = float(sv['he_killshot_pct']) / 100.0
    if (nearest.Hits / float(nearest.HitsMax)) > pct:
        return
    if sv['use_messages'] == 1:
        Player.HeadMessage(80, "Honorable Execution!")
    if not cast_action(Spells.CastBushido, 'Honorable Execution'):
        return
    Timer.Create('he_cd', 1500)
    Timer.Create('blockspecials', 1500)

def cast_flaming_shot(target):
    if (sv.get('use_flaming_shot') != 1 or Timer.Check('flaming_shot_retry') or
            Player.Paralized or not Player.Visible or Player.BuffsExist('Bload Oath (curse)') or
            Player.Mana < int(30 * (1 - lmc)) or Player.GetRealSkillValue('Archery') < 90 or
            target.Deleted or getattr(target, 'IsGhost', False) or
            not 0 <= Player.DistanceTo(target) <= 10 or not weapon_ready()):
        return
    cast_time = calc_castspeed(2250)
    if start_cursor('flaming_shot', target, lambda: Spells.CastMastery('Flaming Shot'), cast_time + 1250):
        _flow['spell_used'] = True
        Timer.Create('spells', cast_time + _cached_castpause)
        # Throttle rejected attempts. A consumed cursor leaves only cast recovery.
        Timer.Create('flaming_shot_retry', 8000)
        if sv['use_messages'] == 1:
            Player.HeadMessage(68, "Flaming Shot!")
        service_cursor()


def playingtheodds():
    if sv['use_playingtheodds'] == 1:
        if not Player.BuffsExist("Playing The Odds Debuff") and Player.Mana >= (25 - (25 * lmc)):        
            if Timer.Check('spells') == False and Timer.Check('odds') == False and not Player.Mount:
                Player.HeadMessage(80,"Playing The Odds") 
                if not cast_action(Spells.CastMastery, "Playing The Odds"):
                    return
                Timer.Create('spells',calc_castspeed(2250) + _cached_castpause)
                Timer.Create('odds',30000)           
            
            
def curseweapon(): 
    if sv['use_curseweapon'] == 1 and Player.Hits < Player.HitsMax * 0.50 and Player.Mana >= (7 - (7 * lmc)) and Timer.Check('spells') == False and not Player.Paralized:
        has_reagent = lrc > 90
        if not has_reagent:
            pigiron = Items.FindByID(0x0F8A,0x0000,Player.Backpack.Serial,-1,True)
            has_reagent = pigiron is not None and pigiron.Amount > 0
        if has_reagent and not Player.BuffsExist("Curse Weapon"):
            if sv['use_messages'] == 1:
                Player.HeadMessage(90,"Curse Weapon")
            if not cast_action(Spells.CastNecro, "Curse Weapon"):
                return
            Timer.Create('spells',calc_castspeed(1000) + _cached_castpause)

def checkbloodoath():
    global _pending_apple

    if _pending_apple is not None:
        serial, amount = _pending_apple
        remaining = Items.FindBySerial(serial)
        consumed = ((remaining is None or remaining.Deleted) and amount == 1)
        if remaining is not None and not remaining.Deleted:
            consumed = remaining.Amount < amount
        if consumed:
            Timer.Create('pot_apple', 60000)
            _pending_apple = None
        elif Timer.Check('pot_apple_confirm') == False:
            _pending_apple = None
            blood_oath_apple_warning("Enchanted Apple not consumed; retrying")

    if Player.BuffsExist('Bload Oath (curse)'):
        if _flow['cursor']:
            release_cursor(cancel=True)
        if not Timer.Check('blood_oath_warning'):
            Player.HeadMessage(40, "Blood Oath!")
            Timer.Create('blood_oath_warning', 1500)
        if Player.WarMode and not _flow['blood_oath_whirlwind']:
            Player.SetWarMode(False)

        if sv['use_pot_apple'] != 1:
            blood_oath_apple_warning("Enchanted Apples disabled")
        elif Timer.Check('pot_apple') != False:
            blood_oath_apple_warning("Enchanted Apple cooldown")
        elif _pending_apple is None and Timer.Check('pot_apple_retry') == False:
            apple = find_enchanted_apple()
            if apple:
                if sv['use_messages'] == 1:
                    Player.HeadMessage(80,"Enchanted Apple!")
                # Throttle rejected requests without assuming the apple was eaten.
                Timer.Create('pot_apple_retry', 3000)
                Timer.Create('pot_apple_confirm', 1000)
                _pending_apple = (apple.Serial, apple.Amount)
                Items.UseItem(apple)
                if not Player.BuffsExist('Bload Oath (curse)'):
                    return
            else:
                blood_oath_apple_warning("No Enchanted Apples")

        # Missing, disabled, cooling down, or attempted without clearing Blood
        # Oath: immediately fall back to Remove Curse.
        if sv['use_removecurse'] == 1 and Timer.Check('spells') == False and not Player.Paralized:
            if sv['use_messages'] == 1:
                Player.HeadMessage(80,"Remove Curse!")
            if not cast_action(Spells.CastChivalry, 'Remove Curse',Player.Serial,False):
                return
            Timer.Create('spells',calc_castspeed_chiv_sw(1500) + _cached_castpause)


def blood_oath_apple_warning(message):
    if Timer.Check('blood_oath_apple_warning') != False:
        return
    Player.HeadMessage(30, message)
    Timer.Create('blood_oath_apple_warning', 5000)
            
def checkweight():
    if sv['use_bagofsending'] == 1 and Timer.Check("bagcheck") == False:
        bagofsending = find_bag_of_sending()
        Timer.Create("bagcheck", 3000)
        if not bagofsending:
            if Timer.Check("bagofsending") == False:
                Player.HeadMessage(20, "NO Bag of Sending!")
                Timer.Create("bagofsending", 10000)
        else:
            if Player.Weight >= Player.MaxWeight * 0.95:
                gold = Items.FindByID(0x0EED, 0, Player.Backpack.Serial, 1, False)
                if gold:
                    start_cursor('bag', gold, lambda: Items.UseItem(bagofsending), 4000)
                    
            if Timer.Check("bagofsending") == False:
                charges = Items.GetPropValue(bagofsending, "Charges")
                if charges < 4:
                    Player.HeadMessage(30, "Bag of Sending %i charges left!" % charges)
                Timer.Create("bagofsending", 10000)


def find_bag_of_sending():
    global _bag_of_sending_cache_serial

    if _bag_of_sending_cache_serial != 0:
        cached = Items.FindBySerial(_bag_of_sending_cache_serial)
        if cached and not cached.Deleted:
            container = cached.Container
            try:
                container = container.Serial
            except:
                pass
            if container == Player.Backpack.Serial:
                return cached
        _bag_of_sending_cache_serial = 0

    bag = Items.FindByName("a bag of sending", -1, Player.Backpack.Serial, 0, False)
    if bag:
        _bag_of_sending_cache_serial = bag.Serial
    return bag


def item_is_in_backpack(item):
    if not item or item.Deleted:
        return False
    backpack_serial = Player.Backpack.Serial
    seen = set()
    current = item
    while current and current.Serial not in seen:
        seen.add(current.Serial)
        container = current.Container
        try:
            container_serial = container.Serial
        except:
            container_serial = container
        if container_serial == backpack_serial:
            return True
        if not container_serial:
            return False
        current = Items.FindBySerial(container_serial)
    return False


def item_container_serial(item):
    if not item:
        return 0
    container = item.Container
    try:
        return container.Serial
    except:
        return container




def backpack_items_except(container, excluded_serial, seen=None):
    if seen is None:
        seen = set()
    if not container or container.Serial in seen:
        return []
    seen.add(container.Serial)
    try:
        contents = list(container.Contains)
    except:
        return []

    found = []
    for item in contents:
        if item is None or item.Deleted or item.Serial == excluded_serial:
            continue
        found.append(item)
        found.extend(backpack_items_except(item, excluded_serial, seen))
    return found


def cached_item_name(item, cache):
    cached = cache.get(item.Serial)
    if cached is not None:
        return cached

    name = item.Name
    if not name:
        key = 'item_props_%X' % item.Serial
        if not Timer.Check(key):
            Items.WaitForProps(item.Serial, 0)
            Timer.Create(key, 1000)
        refreshed = Items.FindBySerial(item.Serial)
        name = refreshed.Name if refreshed else None
    if not name:
        return None

    normalized = str(name).strip().lower()
    cache[item.Serial] = normalized
    return normalized


def find_enchanted_apple():
    global _enchanted_apple_cache_serial

    if Timer.Check('enchanted_apple_scan') != False:
        if _enchanted_apple_cache_serial == 0:
            return None
        cached = Items.FindBySerial(_enchanted_apple_cache_serial)
        if (cached and not cached.Deleted and
                cached.ItemID == ENCHANTED_APPLE_ID and cached.Amount > 0):
            return cached
        _enchanted_apple_cache_serial = 0

    apple = Items.FindByID(
        ENCHANTED_APPLE_ID,
        -1,
        Player.Backpack.Serial,
        True,
        False
    )
    if apple:
        _enchanted_apple_cache_serial = apple.Serial
        Timer.Create('enchanted_apple_scan', 1000)
        return apple
    Timer.Create('enchanted_apple_scan', 1000)
    return None


def drop_heirloom_chests():
    global _heirloom_drop_state

    if Timer.Check("heirloomdrop") == False:
        Timer.Create("heirloomdrop", 10000)
        items = backpack_items_except(Player.Backpack, 0)
        _heirloom_candidate_queue[:] = [
            item.Serial for item in items
            if item.ItemID == HEIRLOOM_CHEST_ID and item.Hue == HEIRLOOM_CHEST_HUE
        ]

    # Resolve at most one candidate name per tick. A same-ID decoy must not
    # prevent a later real Chest of Heirlooms from being considered.
    if _heirloom_candidate_queue:
        serial = _heirloom_candidate_queue.pop(0)
        item = Items.FindBySerial(serial)
        if (item and not item.Deleted and item_is_in_backpack(item) and
                cached_item_name(item, _artifact_name_cache) == HEIRLOOM_CHEST_NAME):
            _heirloom_drop_queue.append(serial)

    if Timer.Check('heirloom_drop_action') != False:
        return

    if _heirloom_drop_state is not None:
        serial, offset_index = _heirloom_drop_state
        moved = Items.FindBySerial(serial)
        if moved is None or moved.Deleted or not item_container_serial(moved):
            if sv['use_messages'] == 1:
                Player.HeadMessage(68, "Dropped Chest of Heirlooms")
            _heirloom_drop_state = None
        elif offset_index >= len(HEIRLOOM_DROP_OFFSETS):
            Player.HeadMessage(30, "Could not drop Chest of Heirlooms")
            _heirloom_drop_state = None
        elif not item_is_in_backpack(moved):
            _heirloom_drop_state = None

    if _heirloom_drop_state is None:
        while _heirloom_drop_queue:
            serial = _heirloom_drop_queue.pop(0)
            item = Items.FindBySerial(serial)
            if item and not item.Deleted and item_is_in_backpack(item):
                _heirloom_drop_state = (serial, 0)
                break
        if _heirloom_drop_state is None:
            return

    serial, offset_index = _heirloom_drop_state
    item = Items.FindBySerial(serial)
    if (not item or item.Deleted or not item_is_in_backpack(item) or
            item.ItemID != HEIRLOOM_CHEST_ID or item.Hue != HEIRLOOM_CHEST_HUE or
            cached_item_name(item, _artifact_name_cache) != HEIRLOOM_CHEST_NAME):
        _heirloom_drop_state = None
        return
    dx, dy = HEIRLOOM_DROP_OFFSETS[offset_index]
    Items.MoveOnGround(item, 0, Player.Position.X + dx,
                       Player.Position.Y + dy, Player.Position.Z)
    _heirloom_drop_state = (serial, offset_index + 1)
    Timer.Create('heirloom_drop_action', 600)


def move_artifacts_to_lootbag():
    if sv['use_move_artis'] != 1:
        del _artifact_scan_queue[:]
        del _artifact_move_queue[:]
        return

    scan_due = Timer.Check("artifactmove") == False
    if not scan_due and not _artifact_scan_queue and not _artifact_move_queue:
        return

    lootbag = Items.FindBySerial(sv['lootbag_serial'])
    if lootbag and not item_is_in_backpack(lootbag):
        lootbag = None
    if not lootbag:
        del _artifact_move_queue[:]
        if Timer.Check("lootbagprompt") != False:
            return
        Timer.Create("lootbagprompt", 10000)
        Player.HeadMessage(30, "Loot bag missing: select it in the GUMP")
        return

    # Do not restart a scan while its item queue is still being processed.
    # Otherwise a large backpack can reset the queue every ten seconds and
    # starve artifacts near the end of the scan indefinitely.
    if (scan_due and not _artifact_scan_queue and
            not _artifact_move_queue):
        Timer.Create("artifactmove", 10000)
        items = backpack_items_except(Player.Backpack, lootbag.Serial)
        live_serials = {item.Serial for item in items}
        for serial in list(_artifact_name_cache):
            if serial not in live_serials:
                del _artifact_name_cache[serial]
        _artifact_scan_queue[:] = [item.Serial for item in items]

    # Property discovery can block up to 500ms: do at most one per tick.
    if _artifact_scan_queue:
        serial = _artifact_scan_queue.pop(0)
        item = Items.FindBySerial(serial)
        if (item and not item.Deleted and item_is_in_backpack(item) and
                item_container_serial(item) != lootbag.Serial and
                cached_item_name(item, _artifact_name_cache) in ARTIFACT_NAMES):
            _artifact_move_queue.append(serial)

    if Timer.Check('artifact_move_action') != False:
        return
    while _artifact_move_queue:
        serial = _artifact_move_queue.pop(0)
        item = Items.FindBySerial(serial)
        if (serial == lootbag.Serial or not item_is_in_backpack(item)
                or item_container_serial(item) == lootbag.Serial):
            continue
        Items.Move(item, lootbag.Serial, -1)
        Timer.Create('artifact_move_action', 600)
        if sv['use_messages'] == 1:
            Player.HeadMessage(68, "Move artifact: %s" % _artifact_name_cache.get(serial, 'artifact'))
        return


def check_vamp():
    if sv['use_vampiricembrace'] == 1:
        if not Player.BuffsExist ("Vampiric Embrace"):
            #Spells.CastNecro ("Vampiric Embrace")
            Player.HeadMessage(20,"NO VAMPIRIC EMBRACE!")
                
def check_bandages():
    if sv['use_bandages'] == 1:
        bandagesamount = Items.ContainerCount(Player.Backpack.Serial,0x0E21,-1,False)
        firstaidbelt = Items.FindByName("First Aid Belt", -1, Player.Backpack.Serial, -1, False)
        if firstaidbelt:
            bandagesamount += Items.ContainerCount(firstaidbelt.Serial, 0x0E21, -1, False)
        waist_item = Player.GetItemOnLayer("Waist")
        if waist_item and waist_item.Name == "First Aid Belt":
            #Items.UseItem(waist_item)
            bandagesamount += Items.ContainerCount(waist_item.Serial, 0x0E21, -1, False)
        #Player.HeadMessage(50,"%s Bandages left" % bandagesamount)  
        if bandagesamount < 100:
            Player.HeadMessage(30,"Warning: %s Bandages left" % bandagesamount)

def check_arrows():
    # Threshold-based refill for arrows AND bolts (crossbow support).
    # Tops up quiver from pack stock whenever quiver count dips below
    # sv['quiver_low_threshold'] — no need to wait for empty.
    if sv['use_arrows'] != 1:
        return
    quiver = Player.GetItemOnLayer('Cloak')
    has_quiver = quiver and quiver.ItemID == 0x2B02
    threshold = sv['quiver_low_threshold']

    for ammo_id, ammo_name in ((0x0F3F, "arrows"), (0x1BFB, "bolts")):
        pack_count = Items.ContainerCount(Player.Backpack.Serial, ammo_id, 0, True)
        quiver_count = 0
        if has_quiver:
            quiver_count = Items.ContainerCount(quiver, ammo_id, 0, False)
            if quiver_count < threshold and pack_count > 0:
                ammo = Items.FindByID(ammo_id, -1, Player.Backpack.Serial, -1, False)
                if ammo:
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(50, "Refill %s -> quiver" % ammo_name)
                    Items.Move(ammo, quiver, 500)
                    pack_count = Items.ContainerCount(Player.Backpack.Serial, ammo_id, 0, True)
                    quiver_count = Items.ContainerCount(quiver, ammo_id, 0, False)
        total = pack_count + quiver_count
        # only warn for the ammo type the player actually carries (>0)
        if total > 0 and total < 100:
            Player.HeadMessage(30, "Warning: %s %s left" % (total, ammo_name))
        
def removepoison():
    if sv['use_removepoison'] == 1:
        if Player.Poisoned and not Player.BuffsExist("Bleed") and Timer.Check('spells') == False and not Player.Paralized:
            if sv['use_messages'] == 1:
                Player.HeadMessage(80,"Remove Poison!")
            if not cast_action(Spells.CastChivalry, "Cleanse by fire",Player.Serial,False):
                return
            Timer.Create('spells',calc_castspeed_chiv_sw(1000) + _cached_castpause)

def removecurse():          
    if sv['use_removecurse'] == 1 and not Player.Poisoned and not Player.BuffsExist("Bleed") and not Player.BuffsExist("Strangle")and Timer.Check('spells') == False and not Player.Paralized:
        if Player.BuffsExist("Curse") or Player.BuffsExist("Clumsy") or Player.BuffsExist("Weaken") or Player.BuffsExist("Blood Oath"):
            if sv['use_messages'] == 1:
                Player.HeadMessage(80,"Remove Curse!")
            if not cast_action(Spells.CastChivalry, 'Remove Curse',Player.Serial,False):
                return
            Timer.Create('spells',calc_castspeed_chiv_sw(1500) + _cached_castpause)
                    
def checkhits():
    if (sv['use_confidence'] != 1 or Player.Hits > Player.HitsMax * 0.90 or
            Player.BuffsExist('Evasion') or Player.BuffsExist('Confidence') or
            Timer.Check('confidence')):
        return
    if not cast_action(Spells.CastBushido, 'Confidence', False):
        return
    Timer.Create('spells', calc_castspeed_chiv_sw(250) + _cached_castpause)
    Timer.Create('confidence', 4000)
    if sv['use_messages'] == 1:
        Player.HeadMessage(80, "Confidence!")


def evasion():
    if Player.Hits <= Player.HitsMax * 0.60 and sv['use_evasion'] == 1 and Timer.Check('evasion') == False and Player.Mana >= (10 - (10 * lmc)) and not Player.Paralized and Timer.Check('spells') == False:
        if not Player.BuffsExist('Confidence'):
            if sv['use_messages'] == 1:
                Player.HeadMessage(80,"Evasion!")
            if not cast_action(Spells.CastBushido, "Evasion",False):
                return
            Timer.Create('spells',calc_castspeed_chiv_sw(250) + _cached_castpause)
            Timer.Create('evasion',20000)               
                
def divinefury_lowstam():
    # Opt-in Divine Fury whenever stamina is below the configured threshold.
    if sv.get('use_df_lowstam') != 1:
        return
    if Player.BuffsExist('Divine Fury'):
        return
    if Timer.Check('spells') != False or Player.Paralized:
        return
    if Player.Mana < (15 - (15 * lmc)):
        return
    if Player.Stam < sv['df_stam_threshold']:
        if sv.get('use_messages') == 1:
            Player.HeadMessage(80,"Divine Fury!")
        if not cast_action(Spells.CastChivalry, 'Divine Fury'):
            return
        Timer.Create('spells',calc_castspeed_chiv_sw(1000) + _cached_castpause)

def closewounds():
    if Player.Hits <= Player.HitsMax * 0.70 and sv['use_closewounds'] == 1 and Timer.Check('spells') == False and not Player.Paralized and Player.Mana >= (10 - (10 * lmc)):
        if sv['use_messages'] == 1:
            Player.HeadMessage(80,"Close Wounds!")
        if not cast_action(Spells.CastChivalry, "Close Wounds",Player.Serial,False):
            return
        Timer.Create('spells',calc_castspeed_chiv_sw(1500) + _cached_castpause)

def check_arcanefocus():
    if sv['use_arcanefocus'] == 1:
        arcanefocus = Items.BackpackCount(0x3155, 0)
        if not arcanefocus:
            Player.HeadMessage(40,"NO ARCANE FOCUS!")
                
def immolatingweapon():
    if sv['use_immolatingweapon'] == 1:
        if Timer.Check('spells') == False and not Player.Paralized and Player.Mana >= (32 - (32 * lmc)):
            if Timer.Check('immolating') == False:
                Player.HeadMessage(80,"Immolating Weapon")
                if not cast_action(Spells.CastSpellweaving, "Immolating Weapon"):
                    return
                Timer.Create('immolating',20000)
                Timer.Create('spells',calc_castspeed_chiv_sw(1000) + _cached_castpause)

def attuneweapon():
    if sv['use_attuneweapon'] == 1:
        if Timer.Check('spells') == False and not Player.Paralized and Player.Mana >= (24 - (24 * lmc)): 
            if Timer.Check('attuneweapon') == False and not Player.BuffsExist("Attunement",True):
                Player.HeadMessage(80,"Attune Weapon")
                if not cast_action(Spells.CastSpellweaving, "Attune Weapon"):
                    return
                Timer.Create('attuneweapon',120000)
                Timer.Create('spells',calc_castspeed_chiv_sw(1000) + _cached_castpause)

def keep_mana_shield():
    if (sv.get('use_mana_shield') != 1 or Timer.Check('mana_shield_retry') or
            not Player.Visible or Player.BuffsExist('Mana Shield') or
            Player.Mana < int(40 * (1 - lmc)) or Player.GetRealSkillValue('Spellweaving') < 90):
        return
    if cast_action(Spells.CastMastery, 'Mana Shield'):
        Timer.Create('spells', calc_castspeed_chiv_sw(2250) + _cached_castpause)
        Timer.Create('mana_shield_retry', 8000)
        if sv['use_messages'] == 1:
            Player.HeadMessage(68, "Mana Shield!")


def summon_reaper(target):
    if (sv.get('use_summon_reaper') != 1 or Timer.Check('summon_reaper_retry') or
            Player.Paralized or not Player.Visible or Player.BuffsExist('Bload Oath (curse)') or
            Player.FollowersMax - Player.Followers < 4 or
            Player.Mana < int(50 * (1 - lmc)) or Player.GetRealSkillValue('Spellweaving') < 90 or
            target.Deleted or getattr(target, 'IsGhost', False) or
            not 0 <= Player.DistanceTo(target) <= 10):
        return
    cast_time = calc_castspeed_chiv_sw(2250)
    if start_cursor('reaper', target, lambda: Spells.CastMastery('Summon Reaper'), cast_time + 1250):
        _flow['spell_used'] = True
        Timer.Create('spells', cast_time + _cached_castpause)
        Timer.Create('summon_reaper_retry', 8000)
        if sv['use_messages'] == 1:
            Player.HeadMessage(68, "Summon Reaper!")
        service_cursor()


def castsummonfey():
    global guardme
    if sv['use_summonfeys'] == 1:
        if Timer.Check('spells') == False and not Player.Paralized:
            if Player.Followers >= sv['fey_threshold']:   
                if guardme == 1:
                    Player.ChatSay("all guard me")
                    guardme = 0
            elif Player.Followers < sv['fey_threshold'] and Player.Mana >= (10 - (10 * lmc)):
                Player.HeadMessage(80,"Summon Fey")
                if not cast_action(Spells.CastSpellweaving, "Summon Fey"):
                    return
                guardme = 1
                Timer.Create('spells',calc_castspeed_chiv_sw(1500) + _cached_castpause)

def castmirrorimage(has_nearby_mobs):
    if sv['use_mirrorimage'] != 1:
        return
    if not has_nearby_mobs:
        return
    if Player.Followers >= MIRROR_IMAGE_FOLLOWER_THRESHOLD or Player.Mount or Player.Paralized:
        return
    if Player.GetSkillValue('Ninjitsu') < 20 or Player.Mana < (10 - (10 * lmc)):
        return
    if Timer.Check('spells') != False:
        return
    if sv['use_messages'] == 1:
        Player.HeadMessage(80,"Mirror Image")
    if not cast_action(Spells.CastNinjitsu, "Mirror Image"):
        return
    Timer.Create('spells',calc_castspeed(1500) + _cached_castpause)

def release_one_mirror_image(has_nearby_mobs):
    if sv['use_releasemirrorimage'] != 1:
        return
    # Releasing without a nearby mob causes the player to take bleed damage.
    if not has_nearby_mobs:
        return
    if Player.Followers != 4 or Timer.Check('mirror_release') != False:
        return

    if not _mirror_release_candidates:
        fil = Mobiles.Filter()
        fil.Enabled = True
        # Images can follow outside a melee character's short AttackRange.
        fil.RangeMax = max(12, sv['attackrange'])
        fil.CheckIgnoreObject = False
        fil.IgnorePets = False
        _mirror_release_candidates[:] = [mob.Serial for mob in Mobiles.ApplyFilter(fil)
                                         if mob is not None]

    if _mirror_release_candidates:
        serial = _mirror_release_candidates.pop(0)
        mob = Mobiles.FindBySerial(serial)
        if (mob is None or mob.Deleted or mob.Serial == Player.Serial or
                mob.Name != Player.Name or mob.MobileID != Player.MobileID):
            return
        if Timer.Check('mirror_context_request'):
            _mirror_release_candidates.insert(0, serial)
            return
        contexts = Misc.WaitForContext(mob.Serial, 0) or []
        Timer.Create('mirror_context_request', 250)
        if not contexts:
            _mirror_release_candidates.append(serial)
        for context in contexts:
            if str(context.Entry).strip().lower() == "release":
                # Revalidate conditions after waiting for context.
                if has_nearby_mobs and Player.Followers == 4:
                    Misc.ContextReply(mob.Serial, context.Response)
                    Timer.Create('mirror_release', 3000)
                    del _mirror_release_candidates[:]
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(68, "Released one Mirror Image")
                return
        return

def checkwhitetigerform():
    if sv['use_whitetigerform'] != 1:
        return
    if Player.GetSkillValue('Ninjitsu') < 120 or Player.GetSkillValue('Stealth') < 120:
        return
    if Player.BuffsExist("White Tiger Form") or Player.BuffsExist('Bload Oath (curse)'):
        return
    if Player.Paralized or Player.Mana < (10 - (10 * lmc)):
        return
    if Timer.Check('spells') != False or Timer.Check('white_tiger_form') != False:
        return
    if sv['use_messages'] == 1:
        Player.HeadMessage(80,"White Tiger Form")
    if not cast_action(Spells.CastMastery, "White Tiger Form"):
        return
    Timer.Create('white_tiger_form',5000)
    Timer.Create('spells',calc_castspeed(2250) + _cached_castpause)

def holylight(victims_3):
    if sv['use_holylight'] != 1 or len(victims_3) < 3:
        return
    if (sv['use_mirrorimage'] == 1 and
            Player.Followers < MIRROR_IMAGE_FOLLOWER_THRESHOLD):
        return
    if Player.BuffsExist('Bload Oath (curse)'):
        return
    if Timer.Check('spells') != False or Player.Paralized:
        return
    if Player.Mana < (10 - (10 * lmc)):
        return
    if sv['use_messages'] == 1:
        Player.HeadMessage(80,"Holy Light")
    if not cast_action(Spells.CastChivalry, 'Holy Light'):
        return
    Timer.Create('spells',calc_castspeed_chiv_sw(1750) + _cached_castpause)
                
def thunderstorm():
    if Timer.Check('spells') == False and not Player.Paralized and Player.Mana >= (32 - (32 * lmc)):
        Player.HeadMessage(80,'Thunderstorm') 
        if not cast_action(Spells.CastSpellweaving, 'Thunderstorm'):
            return
        Timer.Create('spells',calc_castspeed_chiv_sw(1500) + _cached_castpause) 
            
def selected_ninjitsu_attack():
    # Death Strike and Focus Attack are mutually exclusive. Backstab is handled
    # by its own Shadow Strike -> hidden Backstab state loop below.
    if sv['use_deathstrike'] == 1:
        return ("Death Strike", 30)
    if sv['use_focusattack'] == 1:
        return ("Focus Attack", 10)
    return None

def ninjitsu_move_mana_cost(base_mana):
    mana_scalar = 1.25 if Player.BuffsExist("Mind Rot") else 1.0
    return int(base_mana * (mana_scalar - lmc))

def shadow_strike_slot():
    weapon = weapons.get(weapon_set)
    if weapon is None:
        return None
    if weapon.weaponspecial_primary == "Shadow Strike":
        return "primary"
    if weapon.weaponspecial_secondary == "Shadow Strike":
        return "secondary"
    return None

SMOKE_BOMB_IDS = (0x2808, 0x2809)
SMOKE_BOMB_MANA = 10
SMOKE_BOMB_RETRY_MS = 10000

def find_smoke_bomb():
    global _smoke_bomb_cache_serial

    if sv.get('use_smokebombs') != 1:
        return None

    if Timer.Check('smokebomb_scan') != False:
        if _smoke_bomb_cache_serial == 0:
            return None
        cached = Items.FindBySerial(_smoke_bomb_cache_serial)
        if (cached and not cached.Deleted and
                cached.ItemID in SMOKE_BOMB_IDS and cached.Amount > 0):
            return cached
        _smoke_bomb_cache_serial = 0
        return None

    _smoke_bomb_cache_serial = 0
    for item_id in SMOKE_BOMB_IDS:
        bomb = Items.FindByID(item_id, -1, Player.Backpack.Serial, -1, True)
        if bomb:
            _smoke_bomb_cache_serial = bomb.Serial
            Timer.Create('smokebomb_scan', 1000)
            return bomb
    Timer.Create('smokebomb_scan', 1000)
    return None

def smoke_bomb_available():
    if sv['use_smokebombs'] != 1:
        return False
    if Player.GetSkillValue('Ninjitsu') < 50:
        return False
    return find_smoke_bomb() is not None

def use_smoke_bomb():
    if (sv['use_smokebombs'] != 1 or
            Player.GetSkillValue('Ninjitsu') < 50 or not Player.Visible or
            Player.Paralized or Timer.Check('smokebomb_retry') != False or
            Player.Mana < SMOKE_BOMB_MANA):
        return False

    bomb = find_smoke_bomb()
    if bomb is None:
        return False

    if sv['use_messages'] == 1:
        Player.HeadMessage(80,"Egg/Smoke Bomb")
    Items.UseItem(bomb)
    Timer.Create('smokebomb_retry', SMOKE_BOMB_RETRY_MS)
    return not Player.Visible

def backstab_loop_enabled():
    if sv['use_backstab'] != 1:
        return False
    if selected_ninjitsu_attack() is not None:
        return False
    if (Player.GetSkillValue('Ninjitsu') < 40 or
            Player.GetSkillValue('Stealth') < 80 or
            Player.GetRealSkillValue('Hiding') < 30 or
            Player.BuffsExist('Bload Oath (curse)')):
        return False

    shadow_available = (shadow_strike_slot() is not None and
                        sv['disable_weaponspecials'] != 1)
    return shadow_available or smoke_bomb_available()

def reset_backstab_cycle(clear_target=True):
    global _backstab_state, _backstab_target_serial
    global _backstab_was_armed, _backstab_attack_sent
    global _backstab_stealth_requested

    _backstab_state = BACKSTAB_STATE_SHADOW
    _backstab_was_armed = False
    _backstab_attack_sent = False
    _backstab_stealth_requested = False
    if clear_target:
        _backstab_target_serial = 0

def start_backstab_filler():
    global _backstab_state, _backstab_was_armed, _backstab_attack_sent

    _backstab_state = BACKSTAB_STATE_FILLER
    _backstab_was_armed = False
    _backstab_attack_sent = False
    Timer.Create('backstab_lock', BACKSTAB_LOCK_MS)
    if sv['use_messages'] == 1:
        Player.HeadMessage(68,"Backstab confirmed: filler combat")

def track_backstab_execution():
    global _backstab_was_armed

    if not backstab_loop_enabled():
        reset_backstab_cycle()
        return

    armed = Player.SpellIsEnabled("Backstab")
    consumed = (_backstab_state == BACKSTAB_STATE_BACKSTAB and
                _backstab_was_armed and not armed)
    attempted = (_backstab_state == BACKSTAB_STATE_BACKSTAB and
                 _backstab_attack_sent and Player.Visible)

    if consumed or attempted:
        start_backstab_filler()
        return
    _backstab_was_armed = armed

def backstab_reserved_mana():
    if (shadow_strike_slot() is not None and
            sv['disable_weaponspecials'] != 1):
        hide_mana = get_weaponabilitiesmanacost(20)
    else:
        hide_mana = SMOKE_BOMB_MANA
    return hide_mana + ninjitsu_move_mana_cost(30)

def other_weapon_special():
    weapon = weapons.get(weapon_set)
    shadow_slot = shadow_strike_slot()
    if weapon is None or shadow_slot is None:
        return (None, None)

    if shadow_slot == "primary":
        return ("secondary", weapon.weaponspecial_secondary)
    return ("primary", weapon.weaponspecial_primary)

def weapon_special_base_mana(name):
    if name == "Whirlwind":
        return 15
    if name == "Shadow Strike":
        return 20
    return 30

def arm_shadow_strike():
    if not weapon_ready():
        return False
    slot = shadow_strike_slot()
    if slot is None:
        return False
    if Player.HasSpecial:
        return True
    if Timer.Check('weaponspecial_arm') != False or Player.Paralized:
        return False
    if Player.Mana < get_weaponabilitiesmanacost(20):
        return False

    if sv['use_messages'] == 1:
        Player.HeadMessage(70,"Shadow Strike")
    if slot == "primary":
        if not arm_weapon_special('primary'):
            return
    else:
        if not arm_weapon_special('secondary'):
            return
    return Player.HasSpecial

def arm_backstab():
    global _backstab_was_armed

    if Player.SpellIsEnabled("Backstab"):
        _backstab_was_armed = True
        return True
    if Timer.Check('ninjitsu_move') != False or Player.Paralized:
        return False
    if Player.Mana < ninjitsu_move_mana_cost(30):
        return False

    if sv['use_messages'] == 1:
        Player.HeadMessage(80,"Backstab")
    if not cast_action(Spells.CastNinjitsu, "Backstab"):
        return
    Timer.Create('ninjitsu_move',800)
    if Player.SpellIsEnabled("Backstab"):
        _backstab_was_armed = True
        return True
    return False

def arm_filler_special(nearby_enemies):
    if not weapon_ready():
        return False
    if sv['disable_weaponspecials'] == 1:
        return False
    slot, name = other_weapon_special()
    if slot is None or name is None:
        return False
    if name == "Whirlwind" and len(nearby_enemies) < 2:
        return False

    remaining = Timer.Remaining('backstab_lock')
    if remaining < (BACKSTAB_FINAL_NORMAL_MS + BACKSTAB_SWING_MS + 200):
        return False
    if Player.HasSpecial or Timer.Check('weaponspecial_arm') != False:
        return Player.HasSpecial

    required = get_weaponabilitiesmanacost(weapon_special_base_mana(name))
    if Player.Mana < (backstab_reserved_mana() + required):
        return False

    if sv['use_messages'] == 1:
        Player.HeadMessage(70,name)
    if slot == "primary" and sv['use_weaponspecialprimary'] != 0:
        if not arm_weapon_special('primary'):
            return
    elif slot == "secondary" and sv['use_weaponspecialsecondary'] != 0:
        if not arm_weapon_special('secondary'):
            return
    else:
        return False
    return Player.HasSpecial

def take_backstab_stealth_step(nearest):
    try:
        px = Player.Position.X
        py = Player.Position.Y
        tx = nearest.Position.X
        ty = nearest.Position.Y
    except:
        return False

    for direction, dx, dy in BACKSTAB_STEP_DIRECTIONS:
        nx = px + dx
        ny = py + dy
        if nx == tx and ny == ty:
            continue
        if max(abs(nx - tx), abs(ny - ty)) > 1:
            continue
        if Player.Walk(direction):
            return True
    return False

def backstab_cycle_attack(nearest, nearby_enemies):
    global _backstab_state, _backstab_target_serial
    global _backstab_attack_sent, _backstab_stealth_requested

    if not backstab_loop_enabled() or nearest is None or nearest.Deleted:
        return False

    if _backstab_target_serial == 0:
        _backstab_target_serial = nearest.Serial

    if _backstab_state == BACKSTAB_STATE_SHADOW:
        if not Player.Visible:
            _backstab_state = BACKSTAB_STATE_STEALTH
            _backstab_stealth_requested = False
        elif (shadow_strike_slot() is not None and
                sv['disable_weaponspecials'] != 1 and
                not weapon_special_on_cooldown() and
                Timer.Check('weaponspecial_mana') == False and
                Player.Mana >= backstab_reserved_mana()):
            arm_shadow_strike()
            if Player.HasSpecial:
                if not Player.WarMode:
                    Player.SetWarMode(True)
                Player.Attack(nearest)
                sync_pet_target(nearest)
            return True
        elif (smoke_bomb_available() and
                Timer.Check('smokebomb_retry') == False and
                Player.Mana >= (SMOKE_BOMB_MANA + ninjitsu_move_mana_cost(30))):
            if use_smoke_bomb():
                _backstab_state = BACKSTAB_STATE_STEALTH
                _backstab_stealth_requested = False
            return True
        else:
            Player.Attack(nearest)
            sync_pet_target(nearest)
            return True

    if _backstab_state == BACKSTAB_STATE_STEALTH:
        if Player.Visible:
            reset_backstab_cycle(clear_target=False)
            return True
        if not _backstab_stealth_requested:
            if take_backstab_stealth_step(nearest):
                _backstab_stealth_requested = True
                Timer.Create('backstab_stealth_ack', BACKSTAB_STEALTH_ACK_MS)
            return True
        if Timer.Check('backstab_stealth_ack') != False:
            return True
        _backstab_state = BACKSTAB_STATE_BACKSTAB

    if _backstab_state == BACKSTAB_STATE_BACKSTAB:
        if Player.Visible:
            reset_backstab_cycle(clear_target=False)
            return True
        if Player.HasSpecial:
            clear_weapon_special()
        arm_backstab()
        if Player.SpellIsEnabled("Backstab"):
            if not Player.WarMode:
                Player.SetWarMode(True)
            Player.Attack(nearest)
            sync_pet_target(nearest)
            _backstab_attack_sent = True
        return True

    if _backstab_state == BACKSTAB_STATE_FILLER:
        if Timer.Check('backstab_lock') == False:
            _backstab_state = BACKSTAB_STATE_FINAL
        elif Timer.Remaining('backstab_lock') <= BACKSTAB_FINAL_NORMAL_MS:
            _backstab_state = BACKSTAB_STATE_FINAL
        else:
            arm_filler_special(nearby_enemies)

    if _backstab_state == BACKSTAB_STATE_FINAL:
        if Player.HasSpecial:
            clear_weapon_special()
        if (Timer.Check('backstab_lock') == False and
                Timer.Check('weaponspecial_mana') == False):
            reset_backstab_cycle(clear_target=False)

    if not Player.WarMode:
        Player.SetWarMode(True)
    Player.Attack(nearest)
    sync_pet_target(nearest)
    return True

def backstab_locked_target(victims):
    if not backstab_loop_enabled() or _backstab_target_serial == 0:
        return None
    for mob in victims:
        if mob.Serial == _backstab_target_serial and not mob.Deleted:
            return mob
    reset_backstab_cycle()
    return None

def continue_hidden_backstab():
    if (not backstab_loop_enabled() or Player.Visible or
            _backstab_target_serial == 0):
        return False

    target = Mobiles.FindBySerial(_backstab_target_serial)
    if (target is None or target.Deleted or
            Player.DistanceTo(target) > sv['attackrange']):
        return False
    return backstab_cycle_attack(target, [])

def arm_ninjitsu_attack(move=None):
    if move is None:
        move = selected_ninjitsu_attack()
    if move is None:
        return False

    move_name, base_mana = move
    if _flow['ability_used']:
        return True
    if Player.HasSpecial:
        clear_weapon_special()
    if Player.SpellIsEnabled(move_name):
        return True
    if Timer.Check('ninjitsu_move') != False or Player.Paralized:
        return True

    required_mana = ninjitsu_move_mana_cost(base_mana)
    if Player.Mana < required_mana:
        return True

    if sv['use_messages'] == 1:
        Player.HeadMessage(80,move_name)
    if not cast_action(Spells.CastNinjitsu, move_name):
        return
    Timer.Create('ninjitsu_move',800)
    return True

def weapon_special_active_or_pending():
    if sv['disable_weaponspecials'] == 1:
        return (Player.SpellIsEnabled("Onslaught") or
                Timer.Check('blockspecials') != False)
    return (Player.HasSpecial or
            Player.SpellIsEnabled("Onslaught") or
            Timer.Check('weaponspecial_arm') != False or
            Timer.Check('blockspecials') != False)

def clear_weapon_special():
    _flow['special_clear_requested'] = True
    Player.WeaponClearSA()


def track_weapon_special_state():
    has_special = Player.HasSpecial
    if not has_special:
        # Razor clears the active flag when the server consumes the special.
        if _flow['special_was_armed'] and not _flow['special_clear_requested']:
            Timer.Create('weaponspecial_mana', WEAPON_SPECIAL_REPEAT_WINDOW_MS)
            _flow['last_weapon_special_at'] = time.time()
            key = _flow.get('override_key')
            if key:
                _flow[key] = _flow['last_weapon_special_at']
            mortal_cooldown = _flow.get('mortal_strike_cooldown_ms', 0)
            target = _flow['last_attack']
            if mortal_cooldown and target:
                current = _current_weapon()
                if current is not None and current.Serial == _flow['special_weapon']:
                    Timer.Create(mortal_strike_timer(target), mortal_cooldown)
        _flow['override_key'] = None
        _flow['special_clear_requested'] = False
    _flow['special_was_armed'] = has_special


def weapon_special_on_cooldown():
    milliseconds = sv.get('weapon_special_cooldown_ms', 0)
    if milliseconds <= 0:
        return False
    track_weapon_special_state()
    last_used = _flow['last_weapon_special_at']
    return last_used is not None and time.time() < last_used + milliseconds / 1000.0

def prearm_weaponspecial():
    # Pre-arm the single-target weapon special so the FIRST swing on the next mob
    # lands a special (e.g. Double Strike / Armor Ignore) instead of a bare hit.
    # Safe with no mob around — the queued special persists until you swing.
    # Self-gates so it never fights the in-melee rotation or a readied Onslaught.
    if sv['activeattack'] != 1:
        return
    if Player.BuffsExist('Bload Oath (curse)'):
        return
    if not weapon_ready():
        return
    if selected_ninjitsu_attack() is not None:
        arm_ninjitsu_attack()
        return
    if backstab_loop_enabled():
        if (_backstab_state == BACKSTAB_STATE_SHADOW and
                Timer.Check('backstab_lock') == False and
                Timer.Check('weaponspecial_mana') == False and
                Player.Mana >= backstab_reserved_mana()):
            arm_shadow_strike()
        return
    if sv['disable_weaponspecials'] == 1:
        if Player.HasSpecial:
            clear_weapon_special()
        return
    if Player.HasSpecial:
        return
    if Player.SpellIsEnabled("Onslaught") or Timer.Check('blockspecials') != False:
        return
    # WeaponPrimarySA/SecondarySA are TOGGLES — bound re-arm attempts so a lagged
    # HasSpecial can't make us flip the ability on/off every tick.
    if Timer.Check('weaponspecial_arm') != False:
        return
    if Player.Mana < get_weaponabilitiesmanacost(30):
        return
    if sv.get('override_single'):
        return
    w = weapons.get(weapon_set)
    if w is None or getattr(w, 'mortal_strike_cooldown_ms', 0):
        return
    slot = preferred_weapon_special(w)
    if slot in ('primary', 'secondary') and sv['use_weaponspecial' + slot] != 0:
        arm_weapon_special(slot)

def fighting(nearest, victims_6, victims_10, nearby_enemies, attackrange_enemy_count):

    global firsthitmob
    #Misc.SendMessage ('Attack: {}'.format(nearest.Name))

    if not weapon_ready():
        if not Player.BuffsExist('Bload Oath (curse)') and Player.Visible:
            engage_target(nearest)
        return

    if sv['disable_weaponspecials'] == 1 and Player.HasSpecial:
        clear_weapon_special()
    
    mode = 'override_multi' if len(nearby_enemies) >= 2 else 'override_single'
    override = sv.get(mode) == 1
    opening_target = None
    if nearest is not None and nearest.Serial != _flow['last_attack']:
        opening_target = nearest.Serial
        # A change in nearby mob count alone must never reset a cooldown.
        for group in ('override_single', 'override_multi'):
            for slot in ('primary', 'secondary'):
                key = group + '_' + slot
                if sv.get(key + '_reset'):
                    _flow.pop(key, None)
    if Player.HasSpecial and _flow.get('override_key') and not override:
        clear_weapon_special()

    if Player.BuffsExist('Bload Oath (curse)'):
        slot = blood_oath_special_slot(mode) if attackrange_enemy_count > 2 else None
        if slot is None:
            if Player.WarMode:
                Player.SetWarMode(False)
            clear_weapon_special()
            _flow['special_slot'] = None
            Timer.Create('weaponspecial_arm', 1)
            return
        known_whirlwind = (_flow['special_slot'] == slot and
                            _flow['special_weapon'] == equippedweapon.Serial)
        if not known_whirlwind:
            if Player.HasSpecial:
                clear_weapon_special()
            _flow['special_slot'] = None
        if known_whirlwind and (Player.HasSpecial or Timer.Check('weaponspecial_arm')):
            if Player.HasSpecial:
                engage_target(nearest)
            return
        key = mode + '_' + slot if override else None
        if arm_weapon_special(slot, override_key=key) and Player.HasSpecial:
            engage_target(nearest)

    else:

        ninjitsu_move = selected_ninjitsu_attack()
        ninjitsu_mode = ninjitsu_move is not None

        if not ninjitsu_mode and backstab_cycle_attack(nearest, nearby_enemies):
            return
    
        if not ninjitsu_mode and sv['use_onslaught'] == 1 and Player.DistanceTo(nearest) <= 1:
            if firsthitmob != nearest.Serial or firsthitmob == 0:
                firsthitmob = nearest.Serial
                Timer.Create("hit",2000)

        # Queue the opener before the first swing on a new mob.
        if not ninjitsu_mode:
            if override:
                prepare_override_special(mode, opening_target)
            else:
                prepare_mortal_strike_opener(nearest)
        # Engage before the regular rotation so swings keep leeching HP.
        engage_target(nearest)
        reaffirm_attack = False
        # Override already chose a slot. Leave Bushido fallbacks available.
        special_on_cooldown = override or weapon_special_on_cooldown()

        if (not ninjitsu_mode and sv['disable_weaponspecials'] != 1 and
                not special_on_cooldown and Timer.Check("feint") == False):
            if equippedweapon and equippedweapon.ItemID == 0x27A9:
                if not arm_weapon_special('primary'):
                    return
                Player.HeadMessage(70,"Activate Feint!")
                reaffirm_attack = True
                Timer.Create("feint",6000)
                Timer.Create('blockspecials',1500)                
            
                
        if sv['use_eoo'] == 1 and Timer.Check("eoo") == False:
            mob_ids = {mob.MobileID for mob in victims_10}
            #Player.HeadMessage(50, "Enemy types: %i" % len(mob_ids))
            if len(victims_6) == 1 or len(mob_ids) <= 1:
                if not Player.BuffsExist('Enemy Of One') and Timer.Check('spells') == False and Player.Mana >= (20 - (20 * lmc)) and not Player.Paralized:
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(80,"Enemy Of One!")
                    if not cast_action(Spells.CastChivalry, 'Enemy Of One'):
                        return
                    Timer.Create("eoo",2500)
                    Timer.Create('spells',calc_castspeed_chiv_sw(500) + _cached_castpause)
                elif Player.BuffsExist('Enemy Of One') and Timer.Check('spells') == False and not Player.Paralized:
                    if nearest.Notoriety != 5 and nearest.Hits > 15:
                        if sv['use_messages'] == 1:
                            Player.HeadMessage(80,"Enemy Of One!")
                        if not cast_action(Spells.CastChivalry, 'Enemy Of One'):
                            return
                        Timer.Create('spells',calc_castspeed_chiv_sw(500) + _cached_castpause)
                        
            elif len(mob_ids) > 1:
                if Player.BuffsExist('Enemy Of One') and Timer.Check('spells') == False and not Player.Paralized:
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(80,"Enemy Of One!")
                    if not cast_action(Spells.CastChivalry, 'Enemy Of One'):
                        return
                    Timer.Create('spells',calc_castspeed_chiv_sw(500) + _cached_castpause)                
    
        # Onslaught is single-target only and fires in the len==1 branch below.
        # In crowds (2+ melee) Whirlwind owns the swing.

        # HE finisher — arm before weapon-special branches so it lands on next swing.
        # Gated internally on killshot % + cooldown; safe to call every tick.
        if ninjitsu_mode:
            move_name = ninjitsu_move[0]
            move_was_enabled = Player.SpellIsEnabled(move_name)
            arm_ninjitsu_attack(ninjitsu_move)
            if not move_was_enabled and Player.SpellIsEnabled(move_name):
                reaffirm_attack = True
        else:
            he_was_enabled = Player.SpellIsEnabled("Honorable Execution")
            honorable_execution(nearest)
            if (not he_was_enabled and
                    Player.SpellIsEnabled("Honorable Execution")):
                reaffirm_attack = True

        if len(nearby_enemies) == 1:

            single_special_mana = get_weaponabilitiesmanacost(30)

            if not ninjitsu_mode and sv['use_onslaught'] == 1:
                if Timer.Check("hit") == False and firsthitmob == nearest.Serial and not Player.Paralized:
                    onslaught_was_enabled = Player.SpellIsEnabled("Onslaught")
                    onslaught(nearest)
                    if (not onslaught_was_enabled and
                            Player.SpellIsEnabled("Onslaught")):
                        reaffirm_attack = True
            
            # Block weapon specials while Onslaught is readied OR still inside the
            # blockspecials window — arming a special cancels the readied Onslaught.
            # Needs AND: only fire specials when Onslaught is not pending AND the
            # block timer has expired. (An OR here lets a special fire the instant
            # the timer lapses even though Onslaught is still readied -> cancel loop.)
            if Player.SpellIsEnabled( "Onslaught" ) == False and Timer.Check('blockspecials') == False:

                if (not ninjitsu_mode and
                        sv['disable_weaponspecials'] != 1 and
                        not special_on_cooldown and
                        not weapon_special_active_or_pending() and
                        Player.Mana >= single_special_mana):
                    _resolved_slot = preferred_weapon_special(weapons[weapon_set], nearest)

                    if _resolved_slot == "primary" and sv['use_weaponspecialprimary'] != 0:
                        if sv['use_messages'] == 1:
                            Player.HeadMessage(70,"%s"% weapons[ weapon_set ].weaponspecial_primary)
                        if not arm_weapon_special('primary'):
                            return
                        reaffirm_attack = True
                    elif _resolved_slot == "secondary" and sv['use_weaponspecialsecondary'] != 0:
                        if sv['use_messages'] == 1:
                            Player.HeadMessage(70,"%s"% weapons[ weapon_set ].weaponspecial_secondary)
                        if not arm_weapon_special('secondary'):
                            return
                        reaffirm_attack = True

                    else:
                        if sv['use_weaponspecialprimary'] != 0:
                            if sv['use_messages'] == 1:
                                Player.HeadMessage(80,"Primary Attack!")    
                            if not arm_weapon_special('primary'):
                                return
                            reaffirm_attack = True

                                        
                if (not ninjitsu_mode and
                        not weapon_special_active_or_pending() and
                        (sv['disable_weaponspecials'] == 1 or special_on_cooldown or
                         Player.Mana < single_special_mana) and
                        sv['use_lightningstrike'] == 1 and
                        not Player.BuffsExist('Lightning Strike') and
                        Player.Mana >= (10 - (10 * lmc))):
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(80,"Lightning Strike")
                    if not cast_action(Spells.CastBushido, 'Lightning Strike'):
                        return
                    reaffirm_attack = True
                    
        elif len(nearby_enemies) >= 2:
            
            if weapons[ weapon_set ].weaponspecial_primary == "Whirlwind" or weapons[ weapon_set ].weaponspecial_secondary == "Whirlwind":
                requiredmana = 15 
            else:
                requiredmana = 30 
            required_special_mana = get_weaponabilitiesmanacost(requiredmana)
        
            if (not ninjitsu_mode and
                    sv['disable_weaponspecials'] != 1 and
                    not special_on_cooldown and
                    not weapon_special_active_or_pending() and
                    Player.Mana >= required_special_mana):

                weapon = weapons[weapon_set]
                _resolved_slot = preferred_weapon_special(weapon, nearest, multiple=True)
                if _resolved_slot == "primary" and sv['use_weaponspecialprimary'] != 0:
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(70,"%s"% weapons[ weapon_set ].weaponspecial_primary)
                    if not arm_weapon_special('primary'):
                        return
                    reaffirm_attack = True
                elif _resolved_slot == "secondary" and sv['use_weaponspecialsecondary'] != 0:
                    if sv['use_messages'] == 1:
                        Player.HeadMessage(70,"%s"% weapons[ weapon_set ].weaponspecial_secondary)
                    if not arm_weapon_special('secondary'):
                        return
                    reaffirm_attack = True

                elif not getattr(weapon, 'mortal_strike_cooldown_ms', 0):
                    if sv['use_weaponspecialsecondary'] != 0:
                        if sv['use_messages'] == 1:
                            Player.HeadMessage(80,"Secondary Attack!")
                        if not arm_weapon_special('secondary'):
                            return
                        reaffirm_attack = True

 
            elif (not ninjitsu_mode and
                    not weapon_special_active_or_pending() and
                    (sv['disable_weaponspecials'] == 1 or special_on_cooldown or
                     Player.Mana < required_special_mana) and
                    sv['use_momentumstrike'] == 1 and
                    not Player.BuffsExist('Momentum Strike') and
                    Player.Mana >= (10 - (10 * lmc))):
                if sv['use_messages'] == 1:
                    Player.HeadMessage(80,"Momentum Strike")
                if not cast_action(Spells.CastBushido, 'Momentum Strike'):
                    return
                reaffirm_attack = True

        # Ability setup can briefly disturb combat targeting; normal ticks do
        # not need a duplicate attack request.
        if reaffirm_attack:
            engage_target(nearest, force=True)
        sync_pet_target(nearest)
                
            
# Extra pause (ms) when no mobs are in range — throttles idle CPU between
# spawns. Combat pacing is unaffected. Raise to save more CPU, lower for
# faster re-engage when a new mob appears. Detection lags at most this long.
_IDLE_PAUSE_EXTRA = 250

def check_move_closer(victims_dist):
    if (sv.get('use_move_closer_message') != 1 or sv['activeattack'] != 1 or
            not victims_dist or _is_ranged_build or
            not 1 < min(distance for mob, distance in victims_dist) <= 3):
        _flow['move_closer'] = False
        return
    if not _flow['move_closer']:
        _flow['move_closer'] = True
        Timer.Create('move_closer', 1000)
    elif not Timer.Check('move_closer'):
        Player.HeadMessage(33, "move closer")
        Timer.Create('move_closer', 3000)


def auto_move_closer(nearest):
    if (sv.get('use_auto_move_closer') != 1 or sv['activeattack'] != 1 or
            _is_ranged_build or nearest is None or nearest.Deleted):
        return
    if (not 1 < Player.DistanceTo(nearest) <= 3 or
            getattr(nearest, 'IsGhost', False) or
            not Player.Visible or Player.Paralized or
            Player.BuffsExist('Bload Oath (curse)') or
            Timer.Check('spells') or
            Timer.Check('auto_move_closer')):
        return
    Timer.Create('auto_move_closer', 250)
    position = Player.Position
    target_position = nearest.Position
    path = PathFinding.GetPath(target_position.X, target_position.Y, True)
    if not path:
        return
    step = path[0]
    if (step.X, step.Y) == (target_position.X, target_position.Y):
        return
    direction = {
        (0, -1): "North", (1, -1): "NorthEast", (1, 0): "East",
        (1, 1): "SouthEast", (0, 1): "South", (-1, 1): "SouthWest",
        (-1, 0): "West", (-1, -1): "NorthWest",
    }.get((step.X - position.X, step.Y - position.Y))
    if direction:
        Player.Run(direction)


def publish_combat_activity(victims_dist):
    _flow['combat'] = bool(victims_dist) and sv['activeattack'] == 1
    _flow['melee'] = _flow['combat'] and any(d <= 1 for m, d in victims_dist)
    Timer.Create('attack_combat_busy', 1500 if _flow['combat'] else 1)
    slot = None
    if (_flow['combat'] and len(victims_dist) > 2 and
            Player.BuffsExist('Bload Oath (curse)') and weapon_ready()):
        nearby = sum(1 for mob, distance in victims_dist if distance <= sv.get('nearbyrange', 1))
        mode = 'override_multi' if nearby >= 2 else 'override_single'
        slot = blood_oath_special_slot(mode)
    _flow['blood_oath_whirlwind'] = (
        slot is not None and _flow['special_slot'] == slot and
        _flow['special_weapon'] == equippedweapon.Serial)
    if not _flow['combat']:
        Misc.SetSharedValue("attack_selected_target", 0)
        Timer.Create('attack_selected_target', 1)


def publish_attack_target(target):
    Misc.SetSharedValue("attack_selected_target", target.Serial)
    Timer.Create('attack_selected_target', 2000)


def engage_target(target, force=False):
    needs_attack = (force or _flow['last_attack'] != target.Serial or
                    not Player.WarMode or not Timer.Check('attack_keepalive'))
    if not Player.WarMode:
        Player.SetWarMode(True)
    if needs_attack:
        Player.Attack(target)
        _flow['last_attack'] = target.Serial
        Timer.Create('attack_keepalive', 1000)


def find_lighthouse():
    if sv['activeattack'] != 1 or sv.get('use_attack_lighthouses') != 1:
        return None
    if not Timer.Check('lighthouse_scan'):
        fil = Items.Filter()
        fil.OnGround = 1
        fil.Movable = 0
        fil.RangeMax = sv['attackrange']
        fil.Graphics = List[Int32](LIGHTHOUSE_ITEM_IDS)
        _flow['lighthouses'] = Items.ApplyFilter(fil)
        Timer.Create('lighthouse_scan', 200)
    candidates = [(item, Player.DistanceTo(item.Serial)) for item in _flow['lighthouses']
                  if item and not item.Deleted and item.Visible and item.ItemID in LIGHTHOUSE_ITEM_IDS]
    candidates = [(item, distance) for item, distance in candidates if 0 <= distance <= sv['attackrange']]
    return min(candidates, key=lambda entry: entry[1])[0] if candidates else None


def attack_lighthouse(item):
    if (sv['activeattack'] != 1 or sv.get('use_attack_lighthouses') != 1 or
            item.Deleted or not item.Visible or item.ItemID not in LIGHTHOUSE_ITEM_IDS or
            Player.BuffsExist('Bload Oath (curse)')):
        return
    needs_attack = (_flow['last_attack'] != item.Serial or
                    not Player.WarMode or not Timer.Check('attack_keepalive'))
    if not Player.WarMode:
        Player.SetWarMode(True)
    if needs_attack:
        # The serial overload handles damageable items via a war-mode double click.
        Player.Attack(item.Serial)
        _flow['last_attack'] = item.Serial
        Timer.Create('attack_keepalive', 1000)


def blood_oath_special_slot(mode=None):
    override = sv.get(mode) == 1
    if (sv['disable_weaponspecials'] == 1 or (not override and weapon_special_on_cooldown()) or
            Player.Mana < get_weaponabilitiesmanacost(15)):
        return None
    weapon = weapons[weapon_set]
    slots = ready_override_slots(mode) if override else ('primary', 'secondary')
    for slot in slots:
        if getattr(weapon, 'weaponspecial_' + slot) == 'Whirlwind' and sv['use_weaponspecial' + slot] != 0:
            return slot
    return None


def maintain_spellweaving_gifts():
    for key, spell, skill, mana, cast_ms, cooldown in (
            ('giftoflife', 'Gift Of Life', 38, 70, 4000, 6000),
            ('giftofrenewal', 'Gift Of Renewal', 0, 24, 3000, 180000)):
        if (sv.get('use_' + key) != 1 or Timer.Check(key) or Player.BuffsExist(spell) or
                Player.Mana < int(mana * (1 - lmc)) or Player.GetSkillValue('Spellweaving') < skill):
            continue
        if Player.Paralized or not cursor_available():
            return
        cast_time = calc_castspeed_chiv_sw(cast_ms)
        if start_cursor(key, Player.Serial, lambda: Spells.CastSpellweaving(spell),
                        cast_time + 1000):
            _flow['spell_used'] = True
            Timer.Create(key, cooldown)
            Timer.Create('spells', cast_time + _cached_castpause)
            if sv['use_messages'] == 1:
                Player.HeadMessage(68, spell + "!")
            service_cursor()
        return


def run_spell_priority(actions):
    for action in actions:
        if _flow['spell_used'] or Timer.Check('spells'):
            return
        action()


def combat_buffs():
    if (sv['use_cw'] == 1 and not Player.BuffsExist('Consecrate Weapon') and
            Player.Mana >= 10 * (1 - lmc)):
        if cast_action(Spells.CastChivalry, 'Consecrate Weapon'):
            Timer.Create('spells', calc_castspeed_chiv_sw(500) + _cached_castpause)
    elif (sv['use_df'] == 1 and not Player.BuffsExist('Divine Fury') and
            Player.Mana >= 15 * (1 - lmc)):
        if cast_action(Spells.CastChivalry, 'Divine Fury'):
            Timer.Create('spells', calc_castspeed_chiv_sw(1000) + _cached_castpause)


def select_combat_target(victims_dist, changeling_serials):
    candidates = [(m, d) for m, d in victims_dist
                  if not m.Deleted and not getattr(m, 'IsGhost', False) and d <= sv['attackrange']]
    if not candidates:
        _flow['target'] = 0
        return None
    # Melee fighters must engage adjacent enemies before pursuing distant targets.
    if not _is_ranged_build:
        melee = [(m, d) for m, d in candidates if d <= 1]
        candidates = melee or candidates
    locked = backstab_locked_target([m for m, d in candidates])
    if locked is not None:
        return locked
    current = next(((m, d) for m, d in candidates if m.Serial == _flow['target']), None)
    changelings = [(m, d) for m, d in candidates if m.Serial in changeling_serials]
    pool = changelings or candidates
    if _is_ranged_build and Timer.Check('ranged_stall_retry'):
        pool = [(m, d) for m, d in pool if m.Serial != _flow['ranged_stalled_target']] or pool
    if sv['use_smart_target'] == 1:
        challenger = pick_target(pool)
    elif _is_ranged_build:
        challenger = min(pool, key=lambda md: md[1])[0]
    else:
        challenger = min(pool, key=lambda md: (md[1] > 1, md[0].Hits if md[1] <= 1 else md[1]))[0]
    chosen = challenger
    if current:
        mob, distance = current
        progress = (_flow['target_hits'] != mob.Hits or
                    _flow['target_distance'] is None or distance < _flow['target_distance'])
        if progress:
            Timer.Create('target_progress', 8000)
        keep_current = not changelings or mob.Serial in changeling_serials
        if keep_current and sv['use_smart_target'] == 1:
            keep_current = pick_target([(mob, 0), (challenger, 0)]) is mob
        if keep_current and _is_ranged_build:
            challenger_distance = next(d for m, d in pool if m is challenger)
            keep_current = distance <= challenger_distance and any(m is mob for m, d in pool)
        if keep_current:
            chosen = mob
            if not Timer.Check('target_progress'):
                alternatives = [(m, d) for m, d in pool if m.Serial != mob.Serial]
                if alternatives:
                    chosen = min(alternatives, key=lambda md: md[1])[0]
                    if _is_ranged_build:
                        # Give the fallback a chance to fire before revisiting the stalled mob.
                        _flow['ranged_stalled_target'] = mob.Serial
                        Timer.Create('ranged_stall_retry', 3000)
    distance = next(d for m, d in candidates if m.Serial == chosen.Serial)
    if chosen.Serial != _flow['target']:
        Timer.Create('target_progress', 8000)
    _flow.update(target=chosen.Serial, target_hits=chosen.Hits, target_distance=distance)
    return chosen


def prepare_honor(nearest, victims_dist):
    if sv['use_honor'] != 1 or Player.BuffsExist('Bload Oath (curse)'):
        return False
    honored = Player.BuffsExist('Honored')
    previous_serial = _flow['honor_target']
    if honored and not use_honor_fix:
        if not previous_serial:
            return False
        previous = Mobiles.FindBySerial(previous_serial)
        if previous is not None and not previous.Deleted and not getattr(previous, 'IsGhost', False):
            return False

    honor_range = min(sv['honordistance'], 12)
    eligible = [(mob, distance) for mob, distance in victims_dist
                if 0 <= distance <= honor_range and
                (not _is_ranged_build or mob.Serial != _flow['last_attack'])]
    opening = next((mob for mob, distance in eligible
                    if _is_ranged_build and not _flow['melee'] and nearest is not None
                    and mob.Serial == nearest.Serial and mob.Serial != previous_serial
                    and (mob.HitsMax <= 0 or mob.Hits == mob.HitsMax)), None)
    if opening is not None:
        if _flow['honor_opening_target'] != opening.Serial:
            _flow['honor_opening_target'] = opening.Serial
            Timer.Create('honor_opening_window', 1000)
        if not Timer.Check('honor_opening_window'):
            job = _flow['cursor']
            if job and job['kind'] == 'honor' and job['target'].Serial == opening.Serial:
                job['cancel'] = True
            if sv['use_messages'] == 1:
                Player.HeadMessage(33, 'Honor unavailable; attacking')
            eligible = [(mob, distance) for mob, distance in eligible if mob.Serial != opening.Serial]
            opening = None

    if opening is not None and opening.HitsMax <= 0:
        stats_target = opening
    elif nearest is None:
        unknown = [(mob, distance) for mob, distance in eligible if mob.HitsMax <= 0]
        stats_target = min(unknown, key=lambda md: md[1])[0] if unknown else None
    else:
        stats_target = None
    if stats_target is not None:
        stats_timer = 'honor_stats_%X' % stats_target.Serial
        if not Timer.Check(stats_timer):
            Mobiles.WaitForStats(stats_target.Serial, 0)
            Timer.Create(stats_timer, 1000)

    candidates = [(mob, distance) for mob, distance in eligible
                  if mob.HitsMax > 0 and mob.Hits == mob.HitsMax
                  and (mob.Serial != previous_serial or not _is_ranged_build)]
    if candidates:
        target = opening if opening is not None and opening.HitsMax > 0 else None
        if target is None:
            target = min(candidates, key=lambda md: md[1])[0]
        retry_timer = 'honor_retry_%X' % target.Serial
        if not Timer.Check(retry_timer) and start_cursor(
                'honor', target, lambda: Player.InvokeVirtue("Honor")):
            Timer.Create(retry_timer, 1000)
            # Use an immediately available cursor in the same tick.
            service_cursor()

    # HP and cursor share one deadline. A sent Honor target releases the shot.
    return opening is not None and _flow['honor_target'] != opening.Serial


def run_tick():
    global use_honor_fix, _victims_cache, _changelings_cache
    _flow.update(spell_used=False, ability_used=False, cursor_used=False)

    # Attack Off is a safety control: do not wait for the 2.5s settings refresh.
    sv['activeattack'] = Misc.ReadSharedValue("activeattack")
    clear_stuck_cursor()

    if Timer.Check("sv_refresh") == False:
        refresh_sv()
        legendarycheck()
        Timer.Create("sv_refresh", 2500)

    # Melee approach must see 2-3 tiles even with AttackRange set to 1.
    approach_enabled = (sv['activeattack'] == 1 and
                        (sv.get('use_move_closer_message') == 1 or sv.get('use_auto_move_closer') == 1) and
                        not _is_ranged_build)

    # Cache the mob scan (~200ms) — mobs_list runs a full Mobiles.ApplyFilter,
    # the loop's single most expensive call. Targeting stays responsive.
    if Timer.Check("mobscan") == False:
        scan_range = max(3, sv['attackrange']) if approach_enabled else sv['attackrange']
        if sv['activeattack'] == 1 and sv.get('use_honor', 0) == 1:
            scan_range = max(scan_range, min(sv['honordistance'], 12))
        _victims_cache = mobs_list(scan_range)
        if sv['attack_blue_changelings'] == 1:
            _changelings_cache = changelings(changelingrange)
        else:
            _changelings_cache = []
        Timer.Create("mobscan", 200)
    # HP bars can round to zero while a mob is alive. Drop deleted or ghost
    # references; the next scan refreshes the remaining cached mobiles.
    honor_victims = [m for m in _victims_cache if m is not None and not m.Deleted
                     and not getattr(m, 'IsGhost', False)]
    changeling_victims = []
    if _changelings_cache:
        changeling_victims = [m for m in _changelings_cache
                              if m is not None and not m.Deleted]
        if changeling_victims:
            victim_serials = {m.Serial for m in honor_victims}
            honor_victims.extend(m for m in changeling_victims
                                 if m.Serial not in victim_serials)

    honor_victims_dist = [(mob, Player.DistanceTo(mob)) for mob in honor_victims]
    victims_dist = [(mob, distance) for mob, distance in honor_victims_dist
                    if 0 <= distance <= sv['attackrange']]
    victims = [mob for mob, distance in victims_dist]

    # Hostile mobiles keep priority; items never enter the mobile combat rotation.
    lighthouse = find_lighthouse() if not victims else None
    has_nearby_mobs = bool(victims) or lighthouse is not None
    combat_dist = victims_dist if lighthouse is None else [(lighthouse, Player.DistanceTo(lighthouse.Serial))]
    publish_combat_activity(combat_dist)
    approach_dist = [(m, d) for m, d in honor_victims_dist if 0 <= d <= 3] if approach_enabled else []
    check_move_closer(approach_dist)

    advance_equipment()
    if sv['activeattack'] == 1:
        reequip_last_weapon()

    track_weapon_special_state()
    track_backstab_execution()
    service_cursor()
    binding_bracelet()
    trappedcrate()
    checkbloodoath()
    auto_potion()
    if sv['activeattack'] == 1 and continue_hidden_backstab():
        Misc.Pause(100)
        return

    if len(victims) > 0 and sv['activeattack'] == 1:
    
        if Timer.Check("weaponcheck") == False:
            checkweapon()
            Timer.Create("weaponcheck", 1500)
    
        victims_1 = []
        victims_3 = []
        victims_6 = []
        victims_9 = []
        victims_10 = []
        nearby_enemies = []
        for mob, distance in victims_dist:
            if distance <= 1:
                victims_1.append(mob)
            if distance <= 3:
                victims_3.append(mob)
            if distance <= 6:
                victims_6.append(mob)
            if distance <= 9:
                victims_9.append(mob)
            if distance <= 10:
                victims_10.append(mob)
            if distance <= sv['nearbyrange']:
                nearby_enemies.append(mob)

        changeling_serials = {m.Serial for m in changeling_victims}
        nearest = select_combat_target(victims_dist, changeling_serials)

        # Select can return None if every candidate just died — skip this tick
        # rather than crash on Player.DistanceTo(None) / nearest.Hits below.
        if nearest is None:
            Misc.Pause(100)
            return

        publish_attack_target(nearest)

        if prepare_honor(nearest, honor_victims_dist):
            Misc.Pause(100)
            return

        # Slayer swap BEFORE engaging — the matching slayer must be in hand
        # when the swings land. Gated internally (group change + cooldown).
        slayer_swap_tick(nearest)

        if sv['use_distancemarker'] == 1 and Timer.Check('distancemarker') == False:
            nearest_distance = Player.DistanceTo(nearest)
            if nearest_distance <= sv['nearbyrange']:
                if sv['use_bluemarkermode'] == 1:
                    Mobiles.Message(nearest,90,"▼")
                else:
                    Mobiles.Message(nearest,70,"▼")
            elif nearest_distance <= sv['nearbyrange'] + 3:
                if sv['use_bluemarkermode'] == 1:
                    Mobiles.Message(nearest,100,"▼▼")
                else:
                    Mobiles.Message(nearest,45,"▼")
            elif nearest_distance >= sv['nearbyrange'] + 4:
                if sv['use_bluemarkermode'] == 1:
                    Mobiles.Message(nearest,110,"▼▼▼")
                else:
                    Mobiles.Message(nearest,28,"▼")
            Timer.Create('distancemarker', 300)
            
        # Approaching (not yet in melee) — pre-arm so the FIRST swing is a special.
        # In melee, fighting() owns the rotation.
        if Player.DistanceTo(nearest) > 1 and not (sv.get('override_multi') and len(nearby_enemies) >= 2):
            prearm_weaponspecial()

        # Defense has first claim on casting; attacking continues in fighting().
        run_spell_priority((evasion, checkhits, divinefury_lowstam))
        fighting(nearest, victims_6, victims_10, nearby_enemies, len(victims))
        auto_move_closer(nearest)
        if not victims_6:
            run_spell_priority((removepoison, removecurse, closewounds))
        run_spell_priority((keep_mana_shield, curseweapon, combat_buffs, attuneweapon,
                            immolatingweapon, counterattack,
                            lambda: castmirrorimage(True), lambda: holylight(victims_3)))
        if sv['use_thunderstorm'] == 1 and len(victims_9) - len(victims_1) > 3:
            run_spell_priority((thunderstorm,))
        run_spell_priority((lambda: summon_reaper(nearest), playingtheodds,
                            lambda: cast_flaming_shot(nearest), castsummonfey, checkwhitetigerform))
        Misc.Pause(100)
            
    elif lighthouse is not None and sv['activeattack'] == 1:
        _flow['target'] = 0
        attack_lighthouse(lighthouse)
        run_spell_priority((evasion, checkhits, divinefury_lowstam, keep_mana_shield))
        Misc.Pause(100)
    else:
        
        _flow['target'] = 0
        if sv['activeattack'] == 1 and honor_victims_dist:
            prepare_honor(None, honor_victims_dist)
        approaching = approach_dist and sv.get('use_auto_move_closer') == 1
        if approaching:
            auto_move_closer(min(approach_dist, key=lambda pair: pair[1])[0])
        if not any(Player.DistanceTo(m) <= 6 for m in victims):
            run_spell_priority((removepoison, removecurse, closewounds))
        run_spell_priority((evasion, checkhits, curseweapon, divinefury_lowstam, keep_mana_shield))
        if not has_nearby_mobs:
            run_spell_priority((maintain_spellweaving_gifts,))
        run_spell_priority((castsummonfey, checkwhitetigerform))
        
        if Timer.Check("checks") == False:
            check_bandages()
            check_arrows()
            check_vamp()
            check_townbuff()
            check_arcanefocus()
            Timer.Create("checks", 4000)
        
        if sv['use_honor'] == 1:
            if Player.BuffsExist('Honored') and not _flow.get('honor_target', 0):
                use_honor_fix = 1

        # Keep weapon_set current while idle so pre-arm toggles the RIGHT slot
        # (checkweapon otherwise only runs in the combat branch).
        if Timer.Check("weaponcheck") == False:
            checkweapon()
            Timer.Create("weaponcheck", 1500)

        # No mob around — pre-arm the single-target special so the first swing on
        # the next mob you engage lands a special instead of a bare hit.
        prearm_weaponspecial()

        # No mobs in range — throttle harder to cut idle CPU between spawns.
        # Combat branch pacing is untouched.
        job = _flow['cursor']
        if not approaching and not (job and job['kind'] == 'honor' and not job.get('cancel')):
            Misc.Pause(_IDLE_PAUSE_EXTRA)

    release_one_mirror_image(has_nearby_mobs)
    if not _flow['combat']:
        checkweight()
        if Timer.Check('dress') == False and not _flow['equipment']:
            dresslist()
            Timer.Create('dress', 2500)
        drop_heirloom_chests()
        move_artifacts_to_lootbag()
    Misc.Pause(100)

# Self-recovering driver: a transient API error (mob vanishing between filter
# and access, target cursor race, etc.) no longer hard-kills the script.
# A one-off fluke is shrugged off. But many failures IN A ROW = a real bug,
# not a fluke — so escalate with an alarm instead of silently retrying forever.
_tick_errors = 0          # consecutive failed ticks
_TICK_ERROR_ALARM = 10    # beep/alert after this many in a row
while not Player.IsGhost:
    try:
        run_tick()
        _tick_errors = 0          # a clean tick clears the streak
    except Exception as e:
        _tick_errors += 1
        Player.HeadMessage(30, "tick error (%i): %s" % (_tick_errors, str(e)))
        if _tick_errors == _TICK_ERROR_ALARM:
            # Not a transient hiccup — surface it loudly so it gets noticed/fixed.
            longalarm()
            Player.HeadMessage(38, "SCRIPT STUCK — %i errors in a row!" % _tick_errors)
        Misc.Pause(250)
        
