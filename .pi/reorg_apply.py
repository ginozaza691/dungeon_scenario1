"""Apply the old/new split: move every non-kept file under Assets/ to Assets/dungeonse/."""

import importlib.util
import os
import shutil
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location("reorg_plan", os.path.join(HERE, "reorg_plan.py"))
planmod = importlib.util.module_from_spec(spec)
spec.loader.exec_module(planmod)

MANIFEST = os.path.join(HERE, "reorg_manifest.tsv")


def main():
    plan = planmod.main()
    os.makedirs(os.path.join("Assets", "dungeonse"), exist_ok=True)

    moved = 0
    skipped = 0
    with open(MANIFEST, "w", encoding="utf-8") as manifest:
        for src, dst in plan:
            if not os.path.exists(src):
                skipped += 1
                continue
            if os.path.exists(dst):
                print(f"EXISTS, skip: {dst}")
                skipped += 1
                continue

            os.makedirs(os.path.dirname(dst), exist_ok=True)
            shutil.move(src, dst)
            if os.path.exists(src + ".meta"):
                shutil.move(src + ".meta", dst + ".meta")
            manifest.write(f"{src}\t{dst}\n")
            moved += 1

    # prune directories that became empty (keep the dungeonse root itself)
    removed_dirs = 0
    for dirpath, dirnames, filenames in os.walk("Assets", topdown=False):
        if not dirnames and not filenames and os.path.normpath(dirpath) != os.path.normpath("Assets/dungeonse"):
            meta = dirpath + ".meta"
            if os.path.exists(meta):
                os.remove(meta)
            try:
                os.rmdir(dirpath)
                removed_dirs += 1
            except OSError:
                pass

    print(f"moved={moved} skipped={skipped} pruned_dirs={removed_dirs} manifest={MANIFEST}")


if __name__ == "__main__":
    sys.exit(main())
