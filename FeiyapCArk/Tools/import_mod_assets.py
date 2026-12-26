import json
import os
import shutil
from pathlib import Path

MOD_ROOT = Path(r"F:\FeiyapMod")
PROJECT_ROOT = Path(r"f:\FeiyapCArk")
MODS = [
    "HakureiReimu",
    "PatchouliKnowledge",
    "RemiliaScarlet",
    "HinanawiTenshi",
]


def copy_tree_filtered(src: Path, dst: Path, exts: set[str]) -> int:
    count = 0
    if not src.exists():
        return 0
    for root, _, files in os.walk(src):
        rel_root = Path(root).relative_to(src)
        for fn in files:
            ext = Path(fn).suffix.lower()
            if ext not in exts:
                continue
            s = Path(root) / fn
            d = dst / rel_root / fn
            d.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(s, d)
            count += 1
    return count


def main() -> None:
    manifest = {
        "mods": MODS,
        "images": {},
        "audio": {},
        "gdata": {},
        "localization": {},
    }

    total_json = 0
    total_csv = 0
    total_png = 0
    total_audio = 0

    for mod in MODS:
        mod_src = MOD_ROOT / mod
        data_dst = PROJECT_ROOT / "Data" / "Mods" / mod
        asset_dst = PROJECT_ROOT / "Assets" / "Mods" / mod

        # 1. Copy gdata/Add/*.json
        gdata_src = mod_src / "gdata" / "Add"
        gdata_dst = data_dst / "gdata"
        total_json += copy_tree_filtered(gdata_src, gdata_dst, {".json"})

        # 2. Copy Localization/*.csv
        loc_src = mod_src / "Localization"
        loc_dst = data_dst / "Localization"
        total_csv += copy_tree_filtered(loc_src, loc_dst, {".csv"})

        # 3. Copy Assets PNGs and Audio
        assets_src = mod_src / "Assets"
        total_png += copy_tree_filtered(assets_src, asset_dst, {".png", ".jpg", ".webp"})
        total_audio += copy_tree_filtered(assets_src, asset_dst, {".mp3", ".ogg", ".wav"})

        # Copy cover png if present
        cover = mod_src / f"{mod}Cover.png"
        if cover.exists():
            asset_dst.mkdir(parents=True, exist_ok=True)
            shutil.copy2(cover, asset_dst / cover.name)
            total_png += 1

        # Build manifest lookups
        if gdata_dst.exists():
            for p in sorted(gdata_dst.glob("*.json")):
                manifest["gdata"][p.stem] = f"Data/Mods/{mod}/gdata/{p.name}"

        if loc_dst.exists():
            manifest["localization"][mod] = [
                f"Data/Mods/{mod}/Localization/{p.name}"
                for p in sorted(loc_dst.glob("*.csv"))
            ]

        if asset_dst.exists():
            for root, _, files in os.walk(asset_dst):
                for fn in files:
                    full = Path(root) / fn
                    rel_from_mod_assets = full.relative_to(asset_dst).as_posix()
                    res_path = f"res://Assets/Mods/{mod}/{rel_from_mod_assets}"
                    ext = full.suffix.lower()
                    if ext in {".png", ".jpg", ".webp"}:
                        # Map both relative path (as referenced in gdata JSON) and lowercase key
                        manifest["images"][rel_from_mod_assets] = res_path
                        manifest["images"][f"{mod}/{rel_from_mod_assets}"] = res_path
                        manifest["images"][full.stem] = res_path
                    elif ext in {".mp3", ".ogg", ".wav"}:
                        manifest["audio"][full.stem] = res_path
                        manifest["audio"][rel_from_mod_assets] = res_path

    manifest_path = PROJECT_ROOT / "Data" / "asset_manifest.json"
    manifest_path.parent.mkdir(parents=True, exist_ok=True)
    with open(manifest_path, "w", encoding="utf-8") as fp:
        json.dump(manifest, fp, ensure_ascii=False, indent=2)

    print(
        f"Imported MOD assets successfully: "
        f"json={total_json}, csv={total_csv}, images={total_png}, audio={total_audio}"
    )
    print(f"Manifest written to {manifest_path} ({len(manifest['images'])} image keys, {len(manifest['gdata'])} gdata keys)")


if __name__ == "__main__":
    main()
