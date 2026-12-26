"""
Curated importer for official Chrono Ark UI, Background, VFX, and SFX assets
from CHRONOARKASSETS-master into Assets/ChronoArkUI/.
"""
from __future__ import annotations

import shutil
from pathlib import Path

PROJECT_ROOT = Path(__file__).resolve().parent.parent
SRC_ROOT = PROJECT_ROOT / "CHRONOARKASSETS-master"
DST_ROOT = PROJECT_ROOT / "Assets" / "ChronoArkUI"

# (src_subdir, src_filename, dst_rel_path)
ASSET_MAP: list[tuple[str, str, str]] = [
    # === Turn & Fog ===
    ("Sprite", "Turn Triangle_New.png", "UI/turn_triangle.png"),
    ("Sprite", "Turn Triangle_effect.png", "UI/turn_triangle_fx.png"),
    ("Sprite", "Cloud.png", "UI/fog_cloud.png"),
    ("Sprite", "Mist_.png", "UI/fog_mist.png"),
    ("Sprite", "BloodyMist.png", "UI/bloody_mist.png"),
    ("Sprite", "1_Danger_box.png", "UI/danger_box.png"),

    # === Command Buttons & Deck / Relic Icons ===
    ("Sprite", "1_Turn.png", "UI/btn_turn_normal.png"),
    ("Sprite", "1_Turn_Mouseover.png", "UI/btn_turn_hover.png"),
    ("Sprite", "1_Turn_Click.png", "UI/btn_turn_pressed.png"),
    ("Sprite", "1_Turn_Non.png", "UI/btn_turn_disabled.png"),
    ("Sprite", "Turn_effect.png", "UI/btn_turn_fx.png"),
    ("Sprite", "1_Exchange button icon.png", "UI/icon_exchange.png"),
    ("Sprite", "Exchange.png", "UI/icon_exchange_simple.png"),
    ("Sprite", "Exchange_Wait_effect.png", "UI/exchange_wait_fx.png"),
    ("Sprite", "1_Action Count Button Icon_.png", "UI/icon_action_btn.png"),
    ("Sprite", "Action Count_Icon.png", "UI/icon_hourglass_lg.png"),
    ("Sprite", "Action Count.png", "UI/icon_hourglass_sm.png"),
    ("Sprite", "Card deck_icon.png", "UI/icon_deck.png"),
    ("Sprite", "Abandoned deck icons.png", "UI/icon_discard.png"),
    ("Sprite", "Trash_icon.png", "UI/icon_banish.png"),
    ("Sprite", "ArtifactPouch.png", "UI/icon_relic_pouch.png"),

    # === Mana / AP Gems ===
    ("Sprite", "1_MANA Text image.png", "UI/mana_text.png"),
    ("Sprite", "Mana_Big.png", "UI/mana_big.png"),
    ("Sprite", "Mana_Big_Fast.png", "UI/mana_big_fast.png"),
    ("Sprite", "Mana_Big_Fast_Color.png", "UI/mana_big_reduced.png"),
    ("Sprite", "Mana Black.png", "UI/mana_big_empty.png"),
    ("Sprite", "Mana_S.png", "UI/mana_pip_full.png"),
    ("Sprite", "Mana_Empty.png", "UI/mana_pip_empty.png"),

    # === Left Skill Strip ===
    ("Sprite", "Skill Bar_Black.png", "UI/skill_bar_bg.png"),
    ("Sprite", "Skill Bar_Clickable.png", "UI/skill_bar_hover.png"),
    ("Sprite", "Skill Bar_Select screen_.png", "UI/skill_bar_selected.png"),
    ("Sprite", "Skill Bar_Line.png", "UI/skill_bar_line_normal.png"),
    ("Sprite", "Skill Bar_Line_Rare.png", "UI/skill_bar_line_rare.png"),
    ("Sprite", "Skill Bar_Line_Common use.png", "UI/skill_bar_line_common.png"),
    ("Sprite", "Skill Bar_Line_basics.png", "UI/skill_bar_line_basic.png"),
    ("Sprite", "58 Lucy_Default.png", "UI/lucy_face.png"),
    ("Sprite", "Lucy_bar_2.png", "UI/lucy_bar.png"),

    # === Character Plate, HP / Recovery / Shield & Fixed Skill ===
    ("Sprite", "CharacterWindow.png", "UI/char_window.png"),
    ("Sprite", "CharacterWindow_Shadow.png", "UI/char_window_shadow.png"),
    ("Sprite", "Character_HP.png", "UI/char_hp_fill.png"),
    ("Sprite", "Character_HP_Empty.png", "UI/char_hp_empty.png"),
    ("Sprite", "Recovery-Gauge.png", "UI/char_recovery_fill.png"),
    ("Sprite", "Recovery Gauge_Line.png", "UI/char_recovery_line.png"),
    ("Sprite", "Protection Gauge.png", "UI/char_shield_fill.png"),
    ("Sprite", "Shield Icon.png", "UI/icon_shield.png"),
    ("Sprite", "Basic skills effect.png", "UI/fixed_skill_glow.png"),
    ("Sprite", "Basic skills effect_Line.png", "UI/fixed_skill_frame.png"),

    # === Boss / Monster HP & Casting List ===
    ("Sprite", "Monster hp.png", "UI/monster_hp_fill.png"),
    ("Sprite", "Monster hp_Empty.png", "UI/monster_hp_empty.png"),
    ("Sprite", "Monster hp_Shot.png", "UI/monster_hp_shot.png"),
    ("Sprite", "Counting list.png", "UI/casting_list_header.png"),
    ("Sprite", "Boss.png", "UI/icon_boss.png"),

    # === Setup / Popups / Role Icons / Cursor / Logo ===
    ("Sprite", "1_Position_icon_Deal.png", "UI/role_deal.png"),
    ("Sprite", "1_Position_icon_Heal.png", "UI/role_heal.png"),
    ("Sprite", "1_Position_icon_Tank.png", "UI/role_tank.png"),
    ("Sprite", "Title window.png", "UI/title_window.png"),
    ("Sprite", "New_Window.png", "UI/panel_window.png"),
    ("Sprite", "Background_Effect_Gold.png", "UI/banner_gold_fx.png"),
    ("Sprite", "Background_Effect.png", "UI/banner_blue_fx.png"),
    ("Texture2D", "ChronoArkLogo.png", "UI/chrono_logo.png"),
    ("Texture2D", "Mouse_.png", "UI/cursor_arrow.png"),

    # === Backgrounds & Atmosphere ===
    ("Texture2D", "BG_Forest.png", "BG/bg_battle_p1.png"),
    ("Sprite", "BG_SceneOfFire.png", "BG/bg_battle_p2.png"),
    ("Sprite", "BG_ArkOutskirts.png", "BG/bg_setup.png"),
    ("Texture2D", "BG_ClockTower.png", "BG/bg_clocktower.png"),
    ("Sprite", "fog1.png", "BG/fog_layer_1.png"),
    ("Sprite", "fog2.png", "BG/fog_layer_2.png"),
    ("Sprite", "BloodFrame.png", "BG/blood_frame.png"),

    # === Combat VFX Textures ===
    ("Texture2D", "0-hit-1.png", "VFX/hit_slash_8x1.png"),
    ("Texture2D", "E-fire-hit.png", "VFX/hit_fire_7x1.png"),
    ("Texture2D", "Slash3.png", "VFX/slash_arc.png"),
    ("Texture2D", "Glow White.png", "VFX/glow_soft.png"),
    ("Texture2D", "MagicCircle23.png", "VFX/magic_circle.png"),

    # === Original Chrono Ark SFX ===
    ("AudioClip", "BattleStart.wav", "Audio/sfx_battle_start.wav"),
    ("AudioClip", "CardPick.wav", "Audio/sfx_card_pick.wav"),
    ("AudioClip", "FastCardShuffle.wav", "Audio/sfx_card_shuffle.wav"),
    ("AudioClip", "ArkSystemClick.wav", "Audio/sfx_ui_click.wav"),
    ("AudioClip", "HiTech Click 5.wav", "Audio/sfx_ui_hover.wav"),
    ("AudioClip", "ArkSystemError.wav", "Audio/sfx_ui_cancel.wav"),
    ("AudioClip", "AllSlash.wav", "Audio/sfx_slash_ally.wav"),
    ("AudioClip", "MonsterAttackSlash.wav", "Audio/sfx_slash_enemy.wav"),
    ("AudioClip", "Healing.wav", "Audio/sfx_heal.wav"),
    ("AudioClip", "Buff_Shield_02.wav", "Audio/sfx_shield.wav"),
    ("AudioClip", "Buff_Nomal2.wav", "Audio/sfx_buff.wav"),
    ("AudioClip", "Debuff_DebuffNomal.wav", "Audio/sfx_debuff.wav"),
    ("AudioClip", "CardOpenClimax.wav", "Audio/sfx_phase2.wav"),
    ("AudioClip", "BlackFogWind.wav", "Audio/sfx_fog.wav"),
]


def main() -> None:
    if not SRC_ROOT.exists():
        raise SystemExit(f"Source directory not found: {SRC_ROOT}")

    copied = 0
    missing: list[str] = []
    for sub, fn, dst_rel in ASSET_MAP:
        src = SRC_ROOT / sub / fn
        dst = DST_ROOT / dst_rel
        if not src.exists():
            missing.append(f"{sub}/{fn}")
            continue
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(src, dst)
        copied += 1

    print(f"Imported {copied}/{len(ASSET_MAP)} Chrono Ark UI assets into {DST_ROOT}")
    if missing:
        print("MISSING:", missing)


if __name__ == "__main__":
    main()
