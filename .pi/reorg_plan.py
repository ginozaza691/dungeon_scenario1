"""Build the old/new split plan for Assets/.

KEEP = everything reachable from the new-game scenes (chess, headQuater),
their asset dependencies, the new/shared code (seed set + code-reference closure),
plus shared libraries/fonts/TMP/settings.
Everything else is old game -> mirror under Assets/dungeonse/.
"""

import os
import re
import sys
from collections import deque

ROOT = "Assets"
NEW_SCENES = ["Assets/Scenes/chess.unity", "Assets/Scenes/headQuater.unity"]

ALWAYS_KEEP = [
    "Assets/Editor/",
    "Assets/Database SO/ItemDatabase/",
    "Assets/Database SO/CharacterDatabase/",
    "Assets/Database SO/SkillStatSO/",
    "Assets/prefab/cha.prefab",
    "Assets/sprite/UI/",
    "Assets/Fonts/",
    "Assets/TextMesh Pro/",
    "Assets/AstarPathfindingProject/",
    "Assets/Resources/",
    "Assets/Settings/",
    "Assets/AddressableAssetsData/",
    "Assets/UniversalRenderPipelineGlobalSettings.asset",
    "Assets/Scenes/chess.unity",
    "Assets/Scenes/headQuater.unity",
]

TEXT_EXT = {
    ".prefab", ".unity", ".asset", ".controller", ".anim", ".mat", ".mask",
    ".overrideController", ".playable", ".mixer", ".physicMaterial",
    ".physicsMaterial2D", ".spriteatlas", ".spriteatlasv2",
}

GUID_RE = re.compile(r"guid:\s*([0-9a-f]{32})")
CLASS_RE = re.compile(r"\b(?:class|struct|enum|interface)\s+(\w+)")
WORD_RE = re.compile(r"\b\w+\b")


def norm(path):
    return path.replace(os.sep, "/")


def build_guid_map():
    guid_to_path = {}
    for dirpath, _, files in os.walk(ROOT):
        for name in files:
            if not name.endswith(".meta"):
                continue
            meta = os.path.join(dirpath, name)
            try:
                with open(meta, encoding="utf-8", errors="ignore") as fh:
                    head = fh.read(300)
            except OSError:
                continue
            match = GUID_RE.search(head)
            if match:
                guid_to_path[match.group(1)] = norm(meta[:-5])
    return guid_to_path


def references(path):
    if os.path.splitext(path)[1].lower() not in TEXT_EXT:
        return []
    try:
        with open(path, encoding="utf-8", errors="ignore") as fh:
            return GUID_RE.findall(fh.read())
    except OSError:
        return []


def iter_files(path):
    if os.path.isfile(path):
        yield path
        return
    for dirpath, _, names in os.walk(path):
        for name in names:
            if not name.endswith(".meta"):
                yield os.path.join(dirpath, name)


def build_keep():
    guid_to_path = build_guid_map()
    keep = set()
    queue = deque()

    def add(path):
        path = norm(path)
        if path in keep:
            return
        keep.add(path)
        queue.append(path)

    for scene in NEW_SCENES:
        add(scene)
    for prefix in ALWAYS_KEEP:
        for file in iter_files(prefix):
            add(file)

    def drain():
        while queue:
            asset = queue.popleft()
            for guid in references(asset):
                target = guid_to_path.get(guid)
                if target and os.path.exists(target):
                    add(target)

    drain()

    # ---- code graph: kept code keeps the files that declare the types it uses ----
    owner = {}
    code_files = []
    for dirpath, _, names in os.walk(ROOT):
        for name in names:
            if not name.endswith(".cs"):
                continue
            path = norm(os.path.join(dirpath, name))
            code_files.append(path)
            try:
                with open(path, encoding="utf-8", errors="ignore") as fh:
                    text = fh.read()
            except OSError:
                continue
            for cls in CLASS_RE.findall(text):
                owner.setdefault(cls, path)

    seeds = (
        "Assets/Script/Chess/",
        "Assets/Script/UI/",
        "Assets/Script/Inventory/",
        "Assets/Script/skill/",
        "Assets/Editor/",
        "Assets/Database SO/",
    )
    seed_files = {"Assets/cha.cs", "Assets/teamManager.cs", "Assets/playerspwner.cs"}
    for path in code_files:
        if path.startswith(seeds) or path in seed_files:
            add(path)

    changed = True
    while changed:
        changed = False
        for path in [p for p in keep if p.endswith(".cs") and os.path.exists(p)]:
            try:
                with open(path, encoding="utf-8", errors="ignore") as fh:
                    tokens = set(WORD_RE.findall(fh.read()))
            except OSError:
                continue
            for token in tokens:
                target = owner.get(token)
                if target and target not in keep:
                    add(target)
                    changed = True
        drain()

    return keep


SPECIAL_SEGMENTS = {"Plugins", "Resources", "StreamingAssets", "Standard Assets"}


def is_special(path):
    rel = os.path.relpath(path, ROOT)
    return any(part in SPECIAL_SEGMENTS for part in rel.split(os.sep))


def plan_moves(keep):
    plan = []
    for dirpath, _, names in os.walk(ROOT):
        if os.path.normpath(dirpath).startswith(os.path.normpath(os.path.join(ROOT, "dungeonse"))):
            continue
        for name in names:
            if name.endswith(".meta"):
                continue
            src = os.path.join(dirpath, name)
            if norm(src) in keep or is_special(src):
                continue
            rel = os.path.relpath(src, ROOT)
            plan.append((src, os.path.join(ROOT, "dungeonse", rel)))
    return plan


def main():
    keep = build_keep()
    plan = plan_moves(keep)
    print(f"keep files: {len(keep)}  moves: {len(plan)}")

    probes = [
        "Assets/Script/player/PlayerStatus.cs",
        "Assets/Script/Character/AttackManager.cs",
        "Assets/Script/Inventory/InventorySystem.cs",
        "Assets/Script/GameSaveManager.cs",
        "Assets/Database SO/CharacterDatabase/CS File/CharacterSO.cs",
        "Assets/skill/SkillHolder.cs",
        "Assets/Script/skill/SkillHolder.cs",
    ]
    for probe in probes:
        print(("KEEP   " if norm(probe) in keep else "MISSING") + " " + probe)

    return plan


if __name__ == "__main__":
    result = main()
    for src, dst in result[:40]:
        print(f"  {src} -> {dst}")
    print(f"total: {len(result)}")
