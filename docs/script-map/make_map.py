"""Builds docs/script-map/index.html: every script in Assets/Scripts, grouped by area, with who uses whom.

Run from the repo root after scripts change:  python3 docs/script-map/make_map.py
Links are found by scanning each file for the class / enum names declared in the other files (comments and strings
removed), so they follow the code. Groups and the one-line descriptions below are written by hand: a new script
lands in "Other" until it is added to GROUPS.
"""
import glob
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "docs", "script-map", "index.html")

GROUPS = [
    ("Modes and time", "#e8a33d", [
        "WorldClock", "TimeOfDayData", "ClassicManager", "ChallengeManager", "ModeSelectPoint", "ModeSelectUI",
        "Bed", "PeriodBanner", "TimeManager", "StoryData", "DayData"]),
    ("Errands and items", "#d9667a", [
        "QuestManager", "ErrandData", "ErrandAssigner", "ErrandSpot", "ShopItem", "ShoppingMemo", "ErrandOfferPanel",
        "InventoryManager", "ItemData", "InventoryUI", "InventoryRow"]),
    ("People", "#5aa469", [
        "NPC", "NpcRegistry", "TownspeopleData", "FamilyData", "Follower", "FollowTrail", "DialogBox", "SpeechBubble"]),
    ("Incidents", "#9b6bc8", [
        "IncidentManager", "IncidentData", "IncidentTarget", "IncidentEffects", "LooseDog"]),
    ("Town, rooms and moving", "#4a8fc9", [
        "PlayerMovement", "InteractionState", "InteractionPrompt", "NavTarget", "Door", "SceneTransition", "RoomArea",
        "CameraFoll", "StairZone", "TownBuilding", "InteriorPlan", "TrainSchedule", "LevelCrossing"]),
    ("Screen", "#c97b4a", [
        "GameHud", "Toast", "PauseMenu", "MainMenu", "DebugPanel"]),
    ("Save and flags", "#7a8a99", [
        "SaveSystem", "SaveData", "SavePoint", "GameFlags", "GameSession", "StaticReset"]),
    ("Text (en / ja)", "#3fa7a0", [
        "Loc", "LocalizeText", "LanguageSetting", "LanguageToggle"]),
]
EDITOR_GROUP = ("Editor tools (Otsukai menu)", "#8c8c5a")

# Hand-written where the file's first comment is not a good summary
DESCRIPTIONS = {
    "QuestManager": "Runs the errands: which are active, their steps, giving and finishing them, items they need.",
    "NPC": "A person in town or at home: talks, gives errands (otsukai / requests), waits for an errand step.",
    "PlayerMovement": "Walks the player (WASD / arrows); slowed by StairZone and incidents.",
    "InteractionPrompt": "The \"[E] ...\" label above things the player can use.",
    "InventoryManager": "The bag: which items the player carries and how many.",
    "SpeechBubble": "Speech bubble over an NPC's head for short idle lines.",
    "SceneTransition": "Black fade, and moves the player to a NavTarget spawn point (doors).",
    "FollowTrail": "The path the player walked, so a Follower walks the same way (pure data, tested).",
    "Door": "A door: fades and puts the player at '<id>/In' or '<id>/Out' in the same scene. Can be closed by an incident.",
    "DialogBox": "The dialogue box at the bottom: name, lines, [E] Next.",
    "Loc": "Translates player-facing text: Loc.T(text) / Loc.F(format) with the English text as key; [GameText] marks fields.",
    "IncidentManager": "Which incidents are happening right now (rain, road works, closed shop, loose dog).",
    "CameraFoll": "Camera follows the player inside the map or the current room (file CameraFoll.cs).",
}


def first_comment(text):
    for line in text.splitlines():
        m = re.match(r"\s*///?\s*(?:<summary>)?\s*(.*)", line)
        if m and line.strip().startswith("//"):
            if m.group(1).strip():
                return m.group(1).strip()
        elif line.strip() and not line.strip().startswith("using"):
            break
    return ""


def strip(text):
    text = re.sub(r"//.*", "", text)
    text = re.sub(r"/\*.*?\*/", "", text, flags=re.S)
    return re.sub(r'@?"(?:\\.|[^"\\])*"', '""', text)


def main():
    files = {}
    for path in glob.glob(os.path.join(ROOT, "Assets", "Scripts", "**", "*.cs"), recursive=True):
        name = os.path.splitext(os.path.basename(path))[0]
        with open(path, encoding="utf-8-sig") as f:
            files[name] = (path, f.read())

    declared = {}
    for name, (_, text) in files.items():
        for t in re.findall(r"\b(?:class|enum|struct|interface)\s+(\w+)", strip(text)):
            declared.setdefault(t, name)

    uses = {}
    for name, (_, text) in files.items():
        words = set(re.findall(r"\b[A-Z]\w+", strip(text)))
        uses[name] = sorted({declared[w] for w in words if w in declared and declared[w] != name})

    grouped = {n for _, _, names in GROUPS for n in names}
    editor = sorted(n for n, (p, _) in files.items() if os.sep + "Editor" + os.sep in p)
    other = sorted(n for n in files if n not in grouped and n not in editor)
    groups = [(g, c, [n for n in names if n in files]) for g, c, names in GROUPS]
    if other:
        groups.append(("Other", "#999999", other))
    groups.append((EDITOR_GROUP[0], EDITOR_GROUP[1], editor))

    data = {
        "groups": [{"name": g, "color": c, "scripts": names} for g, c, names in groups],
        "scripts": {
            n: {
                "desc": DESCRIPTIONS.get(n) or first_comment(files[n][1]),
                "path": os.path.relpath(files[n][0], ROOT).replace(os.sep, "/"),
                "uses": uses[n],
                "usedBy": sorted(m for m in files if n in uses[m]),
            }
            for n in files
        },
    }

    with open(os.path.join(os.path.dirname(OUT), "template.html"), encoding="utf-8") as f:
        html = f.read().replace("/*DATA*/null", json.dumps(data, indent=1))
    with open(OUT, "w", encoding="utf-8") as f:
        f.write(html)
    print("Script map: %d scripts, %d links -> %s" % (len(files), sum(len(u) for u in uses.values()), OUT))


if __name__ == "__main__":
    main()
