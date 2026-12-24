#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
超时空方舟 MOD 图鉴数据构建脚本
扫描工作区根目录下的全部 MOD（ChronoArkMod.json、gdata、Localization、TMP_SpriteAssets、Mod Projects），
生成供 codex/index.html 离线加载的 codex-data.js。
"""

import csv
import glob
import json
import os
import re
import struct
import sys
from datetime import datetime
from pathlib import Path
from typing import Any, Dict, List, Optional, Set, Tuple

CODEX_DIR = Path(__file__).resolve().parent
WORKSPACE_ROOT = CODEX_DIR.parent
OUTPUT_JS = CODEX_DIR / "codex-data.js"

# 原版增益兜底表（仅用于 MOD 技能引用原版 Buff 键时提供中文说明）
VANILLA_BUFFS: Dict[str, Dict[str, Any]] = {
    "B_Common_Rest": {
        "key": "B_Common_Rest",
        "modId": "Vanilla",
        "name": "眩晕",
        "desc": "无法行动。",
        "icon": "",
        "debuff": True,
        "buffTag": "CrowdControl",
        "cantDisable": False,
        "isFieldBuff": False,
        "lifeTime": 1,
        "maxStack": 1,
        "tagPer": 100,
        "tick": None,
        "csStats": [],
    },
    "B_Taunt": {
        "key": "B_Taunt",
        "modId": "Vanilla",
        "name": "发怒！",
        "desc": "嘲讽状态：必须优先攻击施加该效果的目标。",
        "icon": "",
        "debuff": True,
        "buffTag": "Debuff",
        "cantDisable": False,
        "isFieldBuff": False,
        "lifeTime": 2,
        "maxStack": 1,
        "tagPer": 100,
        "tick": None,
        "csStats": [],
    },
    "B_Prime_6_T": {
        "key": "B_Prime_6_T",
        "modId": "Vanilla",
        "name": "决斗挑衅",
        "desc": "原版钢铁之心嘲讽减益：使用技能时目标强制变更为施加者。",
        "icon": "",
        "debuff": True,
        "buffTag": "Debuff",
        "cantDisable": False,
        "isFieldBuff": False,
        "lifeTime": 2,
        "maxStack": 1,
        "tagPer": 100,
        "tick": None,
        "csStats": ["无法减少体力极限"],
    },
    "B_Priest_3_T_0": {
        "key": "B_Priest_3_T_0",
        "modId": "Vanilla",
        "name": "防御力下降",
        "desc": "每层降低 15% 防御力。",
        "icon": "",
        "debuff": True,
        "buffTag": "Debuff",
        "cantDisable": False,
        "isFieldBuff": False,
        "lifeTime": 2,
        "maxStack": 3,
        "tagPer": 100,
        "tick": None,
        "csStats": ["防御力 -15%（每层）"],
    },
    "B_Joey_T_3": {
        "key": "B_Joey_T_3",
        "modId": "Vanilla",
        "name": "弱化药水",
        "desc": "原版乔伊减益效果。",
        "icon": "",
        "debuff": True,
        "buffTag": "Debuff",
        "cantDisable": False,
        "isFieldBuff": False,
        "lifeTime": 2,
        "maxStack": 3,
        "tagPer": 100,
        "tick": None,
        "csStats": [],
    },
}

# 原版技能选项关键词说明（对应 _decompiled/SkillView.cs 的 SKILLOPTION）
BUILTIN_KEYWORDS: Dict[str, Dict[str, str]] = {
    "BASIC": {"name": "基本", "desc": "可在战斗中设置为角色的固定能力（基础技能）。"},
    "FATAL": {"name": "致命", "desc": "对处于濒死状态的敌人使用时触发额外效果或直接击杀。"},
    "CHAINHEAL": {"name": "连锁治疗", "desc": "溢出的治疗量将转移至体力最低的其他友军。"},
    "COUNTING": {"name": "倒计时", "desc": "使用后不会立即发动，而是在经过指定行动次数后自动释放。"},
    "EXCEPT": {"name": "放逐", "desc": "使用后从本次战斗的牌库与弃牌堆中永久移除。"},
    "ONETIME": {"name": "一次性", "desc": "使用一次后在本场战斗中被移除。"},
    "SWIFT": {"name": "迅速", "desc": "使用该技能时，不会推进敌人的行动倒计时。"},
    "TRACK": {"name": "追踪", "desc": "不会因为敌人位置变动或特定回避条件而丢失目标。"},
    "IGNORETAUNT": {"name": "无视嘲讽", "desc": "可以无视敌人的嘲讽状态，自由选择目标。"},
    "AUTODELETE": {"name": "自动丢弃", "desc": "在手中停留指定回合后将被自动丢弃。"},
    "FIXED": {"name": "无法交换", "desc": "无法通过抽牌交换功能丢弃该技能。"},
    "VOID": {"name": "虚无", "desc": "回合结束时若仍留在手中，将直接被丢弃或移除。"},
    "NOBASIC": {"name": "无法设为固定能力", "desc": "该技能不能被设置为角色的固定能力。"},
}

# PlusStat / PlusPerStat 到中文属性说明的映射（对照 localization-audio.md）
PLUS_STAT_LABELS: Dict[str, Tuple[str, str]] = {
    "DMGTaken": ("受到伤害量", "%"),
    "HEALTaken": ("受到治疗量", "%"),
    "Penetration": ("防御穿透", "%"),
    "atk": ("攻击力", ""),
    "reg": ("治疗力", ""),
    "maxhp": ("最大体力值", ""),
    "def": ("防御力", "%"),
    "MPR": ("额外MP", ""),
    "cri": ("暴击率", "%"),
    "PlusCriDmg": ("暴击伤害", "%"),
    "CRIGetDMG": ("受到暴击伤害", "%"),
    "PlusCriHeal": ("暴击治疗", "%"),
    "dod": ("闪避率", "%"),
    "hit": ("命中率", "%"),
    "spd": ("速度", ""),
    "crihit": ("受到暴击率", "%"),
    "DeadImmune": ("无法战斗抵抗", "%"),
    "HIT_CC": ("干扰成功率", "%"),
    "HIT_DOT": ("痛苦成功率", "%"),
    "HIT_DEBUFF": ("弱化成功率", "%"),
    "RES_CC": ("干扰抵抗力", "%"),
    "RES_DOT": ("痛苦抵抗力", "%"),
    "RES_DEBUFF": ("弱化抵抗力", "%"),
}

PLUS_STAT_BOOL_LABELS: Dict[str, str] = {
    "invincible": "伤害免疫",
    "PerfectShield": "完美防御",
    "Strength": "保护体力极限",
    "Weak": "无法减少体力极限",
    "HitMaximum": "解除命中率上限",
    "Stun": "无法行动",
    "Silence": "无法使用技能",
}

PLUS_PER_STAT_LABELS: Dict[str, Tuple[str, str]] = {
    "Damage": ("攻击力", "%"),
    "Heal": ("治疗力", "%"),
    "MaxHP": ("最大体力值", "%"),
}


def read_json_safe(path: Path) -> Optional[Dict[str, Any]]:
    try:
        with path.open("r", encoding="utf-8-sig") as f:
            return json.load(f)
    except Exception:
        return None


def get_image_dimensions(path: Path) -> Tuple[int, int]:
    """轻量读取 PNG/JPEG/WEBP 宽高，用于识别 1x1 占位图。"""
    try:
        with path.open("rb") as f:
            header = f.read(32)
            if len(header) >= 24 and header[:8] == b"\x89PNG\r\n\x1a\n":
                w, h = struct.unpack(">II", header[16:24])
                return w, h
            if len(header) >= 30 and header[:4] == b"RIFF" and header[8:12] == b"WEBP":
                return 64, 64  # 非占位图即可
            if header[:2] == b"\xff\xd8":
                return 64, 64
    except Exception:
        pass
    return (0, 0)


def is_placeholder_image(path: Path) -> bool:
    w, h = get_image_dimensions(path)
    return 0 < w <= 2 and 0 < h <= 2


def resolve_asset_path(mod_id: str, rel: Optional[str], allow_placeholder: bool = False) -> str:
    """将 gdata 中的图片相对路径解析为相对于 codex/index.html 的路径（../{ModId}/...）。"""
    if not rel or not isinstance(rel, str):
        return ""
    cleaned = rel.strip().replace("\\", "/").lstrip("/")
    if not cleaned:
        return ""
    mod_dir = WORKSPACE_ROOT / mod_id
    candidates = [
        mod_dir / "Assets" / cleaned,
        mod_dir / cleaned,
    ]
    # 某些路径已经带了 Assets/ 前缀
    if cleaned.lower().startswith("assets/"):
        candidates.insert(0, mod_dir / cleaned)
    for cand in candidates:
        if cand.is_file():
            if not allow_placeholder and is_placeholder_image(cand):
                continue
            rel_to_root = cand.relative_to(WORKSPACE_ROOT).as_posix()
            return f"../{rel_to_root}"
    return ""


def find_fallback_battlechar(mod_id: str, key: str) -> str:
    """当 ModEditorJson 缺少 BattleChar 时，在 Assets 中自动兜底查找立绘。"""
    assets_dir = WORKSPACE_ROOT / mod_id / "Assets"
    if not assets_dir.is_dir():
        return ""
    patterns = [
        assets_dir / key / f"{key}BattleChar.png",
        assets_dir / key / f"{key}_BattleChar.png",
        assets_dir / f"{key}BattleChar.png",
    ]
    for p in patterns:
        if p.is_file() and not is_placeholder_image(p):
            return f"../{p.relative_to(WORKSPACE_ROOT).as_posix()}"
    return ""


def infer_series(mod_id: str, title: str, author: str) -> str:
    """根据 MOD 名称与标题推断系列分组，便于在图鉴中按主题浏览。"""
    t = f"{mod_id} {title}".lower()
    if any(k in t for k in ["东方", "touhou", "秘封", "红魔乡", "妖妖梦", "永夜抄", "风神录", "绯想天", "地灵殿", "香霖堂", "兽王园", "凭依华", "归言录", "幻想乡", "cirno", "seija", "prismriver", "koumakyou", "falice", "reimu", "marisa", "sakuya", "remilia", "flandre", "patchouli", "eirin", "kaguya", "reisen", "inaba", "sanae", "suwako", "kanano", "aya", "yuyuko", "yukari", "tenshi", "letty", "parsee", "morichika", "sunmeitian", "satsuki"]):
        return "东方Project"
    if any(k in t for k in ["护父", "callisto", "matthias", "rien", "valentina"]):
        return "月计·五指护父"
    if any(k in t for k in ["feiyap", "绯夜", "anshui", "暗水"]):
        return "绯夜原创"
    if any(k in t for k in ["lumiore", "ralmia", "holysaber", "szb_elena", "璐米欧儿", "洛菈米娅", "圣辉女剑士", "耶拉"]):
        return "影之诗"
    if any(k in t for k in ["最终幻想", "fface", "squall"]):
        return "最终幻想"
    if any(k in t for k in ["英雄联盟", "jhin", "sett"]):
        return "英雄联盟"
    if any(k in t for k in ["黑色幸存者", "minamirio", "rozzi"]):
        return "黑色幸存者"
    return "其他联动/同人"


def load_localization_cn(mod_dir: Path) -> Dict[str, str]:
    """读取 MOD 的 LangDataDB.csv 简体中文列。"""
    csv_path = mod_dir / "Localization" / "LangDataDB.csv"
    res: Dict[str, str] = {}
    if not csv_path.is_file():
        return res
    try:
        with csv_path.open("r", encoding="utf-8-sig", newline="") as f:
            reader = csv.DictReader(f)
            for row in reader:
                k = (row.get("Key") or "").strip()
                cn = row.get("Chinese")
                if k and cn:
                    res[k] = cn
    except Exception:
        pass
    return res


def extract_class_blocks(cs_text: str) -> List[Tuple[str, str, str]]:
    """从 C# 源码中按大括号配对提取 (class_name, base_list, body)。"""
    results: List[Tuple[str, str, str]] = []
    # 去掉块注释和单行注释（粗略处理，避免干扰大括号配对）
    clean = re.sub(r"/\*.*?\*/", "", cs_text, flags=re.S)
    clean = re.sub(r"//[^\r\n]*", "", clean)
    for m in re.finditer(r"\bclass\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?::\s*([^{]+))?\{", clean):
        cls_name = m.group(1)
        bases = (m.group(2) or "").strip()
        start = m.end()
        depth = 1
        i = start
        n = len(clean)
        in_str = False
        esc = False
        while i < n and depth > 0:
            ch = clean[i]
            if in_str:
                if esc:
                    esc = False
                elif ch == "\\":
                    esc = True
                elif ch == '"':
                    in_str = False
            else:
                if ch == '"':
                    in_str = True
                elif ch == "{":
                    depth += 1
                elif ch == "}":
                    depth -= 1
            i += 1
        if depth == 0:
            results.append((cls_name, bases, clean[start : i - 1]))
    return results


def parse_desc_expr_hint(expr: str) -> Dict[str, Any]:
    """将 C# DescExtended 中的 Replace 表达式解析为静态提示或动态计算配方。"""
    e = expr.strip()
    # 剥离外层 .ToString() 或括号
    e = re.sub(r"\.ToString\s*\([^)]*\)\s*$", "", e).strip()
    while e.startswith("(") and e.endswith(")"):
        # 确认首尾括号配对
        depth = 0
        ok = True
        for idx, ch in enumerate(e):
            if ch == "(":
                depth += 1
            elif ch == ")":
                depth -= 1
                if depth == 0 and idx < len(e) - 1:
                    ok = False
                    break
        if ok:
            e = e[1:-1].strip()
        else:
            break

    # 字符串字面量
    str_m = re.match(r'^"([^"]*)"$', e)
    if str_m:
        return {"type": "literal", "text": str_m.group(1)}

    # 纯数字字面量
    num_m = re.match(r"^-?\d+(?:\.\d+)?[fFdD]?$", e)
    if num_m:
        return {"type": "literal", "text": re.sub(r"[fFdD]$", "", e)}

    # 工具函数：RegPercent(user, 0.2f) / AtkPercent / MaxHpPercent
    util_m = re.search(r"(Atk|Reg|MaxHp|MaxHP)Percent\s*\([^,]+,\s*([0-9.]+)[fFdD]?\s*\)", e, flags=re.I)
    if util_m:
        stat_key = util_m.group(1).lower()
        ratio = float(util_m.group(2))
        pct = round(ratio * 100, 1)
        pct_str = f"{int(pct)}" if pct == int(pct) else f"{pct}"
        return {"type": "stat", "stat": stat_key, "pct": pct, "label": f"{pct_str}%"}

    # Misc.PerToNum(BChar.GetStat.atk, 50f)
    per_m = re.search(r"PerToNum\s*\([^,]*GetStat\.(atk|reg|maxhp|def)\s*,\s*([0-9.]+)[fFdD]?\s*\)", e, flags=re.I)
    if per_m:
        stat_key = per_m.group(1).lower()
        pct = float(per_m.group(2))
        pct_str = f"{int(pct)}" if pct == int(pct) else f"{pct}"
        return {"type": "stat", "stat": stat_key, "pct": pct, "label": f"{pct_str}%"}

    # GetStat.atk * 0.5f 或 0.5f * GetStat.atk
    mul_m = re.search(r"GetStat\.(atk|reg|maxhp|def)\s*\*\s*([0-9.]+)[fFdD]?", e, flags=re.I)
    if not mul_m:
        mul_m = re.search(r"([0-9.]+)[fFdD]?\s*\*\s*[^;\s]*GetStat\.(atk|reg|maxhp|def)", e, flags=re.I)
        if mul_m:
            ratio = float(mul_m.group(1))
            stat_key = mul_m.group(2).lower()
        else:
            ratio = 0.0
            stat_key = ""
    else:
        stat_key = mul_m.group(1).lower()
        ratio = float(mul_m.group(2))

    if stat_key and ratio > 0:
        pct = round(ratio * 100, 1)
        pct_str = f"{int(pct)}" if pct == int(pct) else f"{pct}"
        return {"type": "stat", "stat": stat_key, "pct": pct, "label": f"{pct_str}%"}

    # 角色名
    if "Info.Name" in e or "UserName(" in e or ".Name" in e:
        return {"type": "user"}

    return {"type": "dynamic", "expr": e[:60]}


def parse_cs_project(mod_id: str) -> Tuple[Dict[str, List[str]], Dict[str, Dict[str, Any]]]:
    """
    解析 Mod Projects/{mod_id} 下的 C# 源码：
    1) Buff 类的 PlusStat / PlusPerStat 自动属性说明
    2) Skill_Extended / Buff / Passive 类的 DescExtended 变量替换规则
    """
    proj_dir = WORKSPACE_ROOT / "Mod Projects" / mod_id
    buff_stats: Dict[str, List[str]] = {}
    desc_vars: Dict[str, Dict[str, Any]] = {}
    if not proj_dir.is_dir():
        return buff_stats, desc_vars

    skip_dirs = {"bin", "obj", ".vs", ".git", "packages", "node_modules"}
    cs_files: List[Path] = []
    for dp, dirs, files in os.walk(proj_dir):
        dirs[:] = [d for d in dirs if d.lower() not in skip_dirs]
        for fn in files:
            if fn.lower().endswith(".cs"):
                cs_files.append(Path(dp) / fn)

    for cs_path in cs_files:
        try:
            text = cs_path.read_text(encoding="utf-8-sig", errors="ignore")
        except Exception:
            continue
        if ("PlusStat" not in text) and ("PlusPerStat" not in text) and ("DescExtended" not in text) and ("CantDisable" not in text):
            continue

        for cls_name, bases, body in extract_class_blocks(text):
            # 1) 提取 Buff 的 PlusStat / PlusPerStat
            stat_lines: List[str] = []
            # 仅看 Init() 或 BuffStat() 内（若找不到则扫描类体中简单赋值）
            init_body = body
            init_m = re.search(r"override\s+void\s+(?:Init|BuffStat)\s*\([^)]*\)\s*\{([^{}]*(?:\{[^{}]*\}[^{}]*)*)\}", body)
            if init_m:
                init_body = init_m.group(1)

            seen_stats: Set[str] = set()
            # 数值属性：PlusStat.xxx = N 或 N * StackNum
            for sm in re.finditer(r"(?:this\.)?PlusStat\.([A-Za-z0-9_]+)\s*=\s*([^;]+);", init_body):
                prop, val_raw = sm.group(1), sm.group(2).strip()
                if prop in seen_stats:
                    continue
                if prop in PLUS_STAT_BOOL_LABELS:
                    if val_raw.lower() == "true":
                        stat_lines.append(PLUS_STAT_BOOL_LABELS[prop])
                        seen_stats.add(prop)
                elif prop == "AggroPer":
                    num_m = re.match(r"^(-?\d+)[fF]?$", val_raw)
                    if num_m:
                        v = int(num_m.group(1))
                        if v >= 80:
                            stat_lines.append("被攻击概率大幅增加")
                        elif v >= 50:
                            stat_lines.append("被攻击概率普通增加")
                        elif v > 0:
                            stat_lines.append("被攻击概率小幅增加")
                        elif v <= -80:
                            stat_lines.append("被攻击概率大幅减少")
                        elif v <= -50:
                            stat_lines.append("被攻击概率普通减少")
                        elif v < 0:
                            stat_lines.append("被攻击概率小幅减少")
                        seen_stats.add(prop)
                elif prop in PLUS_STAT_LABELS:
                    label, unit = PLUS_STAT_LABELS[prop]
                    per_stack = bool(re.search(r"StackNum", val_raw))
                    num_m = re.search(r"(-?\d+(?:\.\d+)?)[fF]?", val_raw)
                    # 排除含复杂分支或非单纯数字/层数乘积的表达式
                    if num_m and not re.search(r"[?:]|GetStat|Count|Max|Min", val_raw):
                        num_val = float(num_m.group(1))
                        if num_val != 0:
                            num_str = f"{int(num_val):+d}" if num_val == int(num_val) else f"{num_val:+.1f}"
                            suffix = "（每层）" if per_stack else ""
                            stat_lines.append(f"{label} {num_str}{unit}{suffix}")
                            seen_stats.add(prop)

            for sm in re.finditer(r"(?:this\.)?PlusPerStat\.([A-Za-z0-9_]+)\s*=\s*([^;]+);", init_body):
                prop, val_raw = sm.group(1), sm.group(2).strip()
                key_id = f"Per:{prop}"
                if key_id in seen_stats or prop not in PLUS_PER_STAT_LABELS:
                    continue
                label, unit = PLUS_PER_STAT_LABELS[prop]
                per_stack = bool(re.search(r"StackNum", val_raw))
                num_m = re.search(r"(-?\d+(?:\.\d+)?)[fF]?", val_raw)
                if num_m and not re.search(r"[?:]|GetStat|Count|Max|Min", val_raw):
                    num_val = float(num_m.group(1))
                    if num_val != 0:
                        num_str = f"{int(num_val):+d}" if num_val == int(num_val) else f"{num_val:+.1f}"
                        suffix = "（每层）" if per_stack else ""
                        stat_lines.append(f"{label} {num_str}{unit}{suffix}")
                        seen_stats.add(key_id)

            # 合并相同数值的 HIT_CC/HIT_DOT/HIT_DEBUFF 或 RES_CC/RES_DOT/RES_DEBUFF
            if stat_lines:
                buff_stats[cls_name] = stat_lines

            # 2) 提取 DescExtended 的 Replace 映射
            de_m = re.search(r"override\s+string\s+DescExtended\s*\([^)]*\)\s*\{([^{}]*(?:\{[^{}]*\}[^{}]*)*)\}", body)
            if de_m:
                de_body = de_m.group(1)
                # 先收集局部变量定义（如 int flat = (int)(BChar.GetStat.maxhp * 0.1f);）
                local_vars: Dict[str, str] = {}
                for vm in re.finditer(r"\b(?:int|float|double|string|var)\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*([^;]+);", de_body):
                    local_vars[vm.group(1)] = vm.group(2).strip()

                var_map: Dict[str, Any] = {}
                # 逐个扫描 .Replace("&x", expr)
                for rm in re.finditer(r'\.Replace\s*\(\s*"(&[A-Za-z0-9_]+)"\s*,\s*', de_body):
                    token = rm.group(1)
                    pos = rm.end()
                    depth = 0
                    in_s = False
                    esc = False
                    end_pos = pos
                    while end_pos < len(de_body):
                        ch = de_body[end_pos]
                        if in_s:
                            if esc:
                                esc = False
                            elif ch == "\\":
                                esc = True
                            elif ch == '"':
                                in_s = False
                        else:
                            if ch == '"':
                                in_s = True
                            elif ch == "(":
                                depth += 1
                            elif ch == ")":
                                if depth == 0:
                                    break
                                depth -= 1
                        end_pos += 1
                    expr = de_body[pos:end_pos].strip()
                    # 如果 expr 引用了前面定义的局部变量，展开一次
                    expr_core = re.sub(r"\.ToString\s*\([^)]*\)\s*$", "", expr).strip("() ")
                    if expr_core in local_vars:
                        expr = local_vars[expr_core]
                    var_map[token] = parse_desc_expr_hint(expr)
                if var_map:
                    desc_vars[cls_name] = var_map

    return buff_stats, desc_vars


def group_skill_effect(se_obj: Optional[Dict[str, Any]]) -> Optional[Dict[str, Any]]:
    """整理 SkillEffect 为紧凑结构，并合并重复 Buff 为层数。"""
    if not se_obj:
        return None
    raw_buffs = se_obj.get("Buffs") or []
    raw_pers = se_obj.get("BuffPlusTagPer") or []
    # 按 Chrono Ark Buff.BuffsSort 合并相同 Buff
    buff_order: List[str] = []
    buff_map: Dict[str, Dict[str, Any]] = {}
    for idx, bkey in enumerate(raw_buffs):
        if not bkey or bkey == "null":
            continue
        plus_per = 0
        if idx < len(raw_pers) and isinstance(raw_pers[idx], (int, float)):
            plus_per = int(raw_pers[idx])
        if bkey not in buff_map:
            buff_order.append(bkey)
            buff_map[bkey] = {"key": bkey, "stacks": 1, "plusTagPer": plus_per}
        else:
            buff_map[bkey]["stacks"] += 1
            if plus_per > buff_map[bkey]["plusTagPer"]:
                buff_map[bkey]["plusTagPer"] = plus_per

    grouped = {
        "dmgPer": int(se_obj.get("DMG_Per") or 0),
        "dmgBase": int(se_obj.get("DMG_Base") or 0),
        "healPer": int(se_obj.get("HEAL_Per") or 0),
        "healBase": int(se_obj.get("HEAL_Base") or 0),
        "healMaxHpPer": int(se_obj.get("HEAL_MaxHpPer") or 0),
        "forceHeal": bool(se_obj.get("ForceHeal", False)),
        "chainHeal": bool(se_obj.get("ChainHeal", False)),
        "hit": int(se_obj.get("HIT") or 0),
        "cri": int(se_obj.get("CRI") or 0),
        "buffs": [buff_map[k] for k in buff_order],
    }
    # 如果全为空效果，返回 None
    if (
        grouped["dmgPer"] == 0
        and grouped["dmgBase"] == 0
        and grouped["healPer"] == 0
        and grouped["healBase"] == 0
        and grouped["healMaxHpPer"] == 0
        and not grouped["buffs"]
    ):
        return None
    return grouped


def normalize_vec2(val: Any) -> List[int]:
    if isinstance(val, dict):
        return [int(round(float(val.get("x", 0)))), int(round(float(val.get("y", 0))))]
    return [0, 0]


def clean_str_list(val: Any) -> List[str]:
    if not isinstance(val, list):
        return []
    return [s.strip() for s in val if isinstance(s, str) and s.strip()]


def build_codex() -> None:
    mods_dirs = sorted(
        [d for d in WORKSPACE_ROOT.iterdir() if d.is_dir() and (d / "ChronoArkMod.json").is_file()],
        key=lambda p: p.name.lower(),
    )

    mods_meta: Dict[str, Dict[str, Any]] = {}
    custom_roles: Dict[str, Dict[str, str]] = {
        "Role_DPS": {"key": "Role_DPS", "name": "攻击", "icon": "", "color": "#E05252"},
        "Role_Tank": {"key": "Role_Tank", "name": "防御", "icon": "", "color": "#4C9BE8"},
        "Role_Support": {"key": "Role_Support", "name": "支援", "icon": "", "color": "#4EC978"},
    }
    sprites_map: Dict[str, str] = {}

    # 原始数据池
    raw_chars: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_skills: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_effects: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_buffs: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_keywords: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_skins: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_vfx_skills: Dict[str, Tuple[str, Dict[str, Any]]] = {}
    raw_enemies: Dict[str, Tuple[str, Dict[str, Any]]] = {}

    # ModEditorJson 映射：(mod_id, myKey, myField) -> path
    mod_editor_paths: Dict[Tuple[str, str, str], str] = {}
    mod_loc_cn: Dict[str, Dict[str, str]] = {}
    cs_buff_stats_all: Dict[str, List[str]] = {}
    cs_desc_vars_all: Dict[str, Dict[str, Any]] = {}

    # 第一遍：读取全部 MOD 的清单、TMP 精灵、本地化、ModEditorJson、gdata/Add 和 C# 工程
    for mod_dir in mods_dirs:
        mod_id = mod_dir.name
        manifest = read_json_safe(mod_dir / "ChronoArkMod.json") or {}
        title = (manifest.get("Title") or mod_id).strip()
        author = (manifest.get("Author") or "").strip()
        cover_file = manifest.get("CoverImage") or f"{mod_id}Cover.png"
        cover_path = resolve_asset_path(mod_id, cover_file)
        mods_meta[mod_id] = {
            "id": mod_id,
            "title": title,
            "author": author,
            "version": (manifest.get("Version") or "").strip(),
            "series": infer_series(mod_id, title, author),
            "cover": cover_path,
            "dependencies": manifest.get("Dependencies") or [],
        }

        # TMP_SpriteAssets
        tmp_dir = mod_dir / "TMP_SpriteAssets"
        if tmp_dir.is_dir():
            for fp in tmp_dir.iterdir():
                if fp.is_file() and fp.suffix.lower() in {".png", ".jpg", ".jpeg", ".webp"}:
                    rel_url = f"../{fp.relative_to(WORKSPACE_ROOT).as_posix()}"
                    sprites_map[f"{mod_id}_{fp.stem}"] = rel_url
                    sprites_map.setdefault(fp.stem, rel_url)

        # 本地化
        mod_loc_cn[mod_id] = load_localization_cn(mod_dir)

        # C# 静态属性与 DescExtended 解析
        b_stats, d_vars = parse_cs_project(mod_id)
        for k, v in b_stats.items():
            cs_buff_stats_all[f"{mod_id}.{k}"] = v
            cs_buff_stats_all.setdefault(k, v)
        for k, v in d_vars.items():
            cs_desc_vars_all[f"{mod_id}.{k}"] = v
            cs_desc_vars_all.setdefault(k, v)

        # ModEditorJson
        me_dir = mod_dir / "gdata" / "ModEditorJson"
        if me_dir.is_dir():
            for fp in me_dir.glob("*.json"):
                d = read_json_safe(fp)
                if not d:
                    continue
                my_key = d.get("myKey") or ""
                my_field = d.get("myField") or d.get("MyChangeType") or ""
                vals = d.get("myValues") or {}
                p = vals.get("path") if isinstance(vals, dict) else ""
                if my_key and my_field and p:
                    resolved = resolve_asset_path(mod_id, p)
                    if resolved:
                        mod_editor_paths[(mod_id, my_key, my_field)] = resolved

        # gdata/Add/*.json
        add_dir = mod_dir / "gdata" / "Add"
        if not add_dir.is_dir():
            continue
        for fp in add_dir.glob("*.json"):
            data = read_json_safe(fp)
            if not isinstance(data, dict):
                continue
            for key, obj in data.items():
                if not isinstance(obj, dict):
                    continue
                sc = obj.get("_gdeSchema")
                if sc == "Character":
                    raw_chars[key] = (mod_id, obj)
                elif sc == "Skill":
                    # 防止多个 MOD 同键覆盖（如 S_FSL_Common）；保留带名称/图更完整的一份
                    if key not in raw_skills or (not raw_skills[key][1].get("Name") and obj.get("Name")):
                        raw_skills[key] = (mod_id, obj)
                elif sc == "SkillEffect":
                    raw_effects[key] = (mod_id, obj)
                elif sc == "Buff":
                    raw_buffs[key] = (mod_id, obj)
                elif sc == "SkillKeyword":
                    raw_keywords[key] = (mod_id, obj)
                elif sc == "Character_Skin":
                    raw_skins[key] = (mod_id, obj)
                elif sc == "VFXSkill":
                    raw_vfx_skills[key] = (mod_id, obj)
                elif sc == "Enemy":
                    raw_enemies[key] = (mod_id, obj)
                elif sc == "CharRole":
                    r_icon = resolve_asset_path(mod_id, obj.get("RoleImage"))
                    custom_roles[key] = {
                        "key": key,
                        "name": (obj.get("RoleName") or key).strip(),
                        "icon": r_icon,
                        "color": "#B07BFF" if "Mage" in key else "#E6B450",
                    }

    # 构建 SkillEffect 映射
    effects_map: Dict[str, Optional[Dict[str, Any]]] = {}
    for ek, (_, eobj) in raw_effects.items():
        effects_map[ek] = group_skill_effect(eobj)

    # 构建 Buff 字典（全部 MOD Buff + 原版兜底 Buff）
    buffs_out: Dict[str, Dict[str, Any]] = dict(VANILLA_BUFFS)
    for bk, (mod_id, bobj) in raw_buffs.items():
        loc = mod_loc_cn.get(mod_id, {})
        name = (bobj.get("Name") or loc.get(f"Buff/{bk}_Name") or "").strip()
        desc = (bobj.get("Description") or loc.get(f"Buff/{bk}_Description") or "").strip()
        icon = resolve_asset_path(mod_id, bobj.get("Icon"))
        tick_key = bobj.get("Tick") or ""
        tick_eff = effects_map.get(tick_key) if tick_key and tick_key != "null" else None
        tick_summary = None
        if tick_eff and (tick_eff["dmgPer"] or tick_eff["dmgBase"] or tick_eff["healPer"] or tick_eff["healBase"] or tick_eff["healMaxHpPer"]):
            tick_summary = {
                "dmgPer": tick_eff["dmgPer"],
                "dmgBase": tick_eff["dmgBase"],
                "healPer": tick_eff["healPer"],
                "healBase": tick_eff["healBase"],
                "healMaxHpPer": tick_eff["healMaxHpPer"],
            }
        cls_name = (bobj.get("ClassName") or "").strip()
        cs_stats = cs_buff_stats_all.get(cls_name) or cs_buff_stats_all.get(bk) or []
        d_vars = cs_desc_vars_all.get(cls_name) or cs_desc_vars_all.get(bk) or {}
        buffs_out[bk] = {
            "key": bk,
            "modId": mod_id,
            "name": name or bk,
            "desc": desc,
            "icon": icon,
            "debuff": bool(bobj.get("Debuff", False)),
            "buffTag": bobj.get("BuffTag") or "null",
            "cantDisable": bool(bobj.get("Cantdisable", False)),
            "isFieldBuff": bool(bobj.get("IsFieldBuff", False)),
            "lifeTime": int(bobj.get("LifeTime") or 0),
            "maxStack": int(bobj.get("MaxStack") or 1),
            "tagPer": int(bobj.get("TagPer") or 100),
            "hide": bool(bobj.get("Hide", False)),
            "tick": tick_summary,
            "csStats": cs_stats,
            "descVars": d_vars if d_vars else None,
        }

    # 构建 Keywords 字典
    keywords_out: Dict[str, Dict[str, str]] = {}
    for kk, (mod_id, kobj) in raw_keywords.items():
        loc = mod_loc_cn.get(mod_id, {})
        name = (kobj.get("Name") or loc.get(f"SkillKeyword/{kk}_Name") or kk).strip()
        desc = (kobj.get("Desc") or loc.get(f"SkillKeyword/{kk}_Desc") or "").strip()
        keywords_out[kk] = {"key": kk, "modId": mod_id, "name": name, "desc": desc}

    # 构建 VFXSkill 映射：vfx_key -> (origSkillKey, imgPath)
    vfx_map: Dict[str, Tuple[str, str]] = {}
    for vk, (mod_id, vobj) in raw_vfx_skills.items():
        orig = vobj.get("MySkill") or ""
        img = resolve_asset_path(mod_id, vobj.get("Image_0"))
        if not img and isinstance(vobj.get("SkillImage"), list) and vobj["SkillImage"]:
            img = resolve_asset_path(mod_id, vobj["SkillImage"][0])
        if orig and img:
            vfx_map[vk] = (orig, img)

    # 按角色聚合皮肤
    skins_by_char: Dict[str, List[Dict[str, Any]]] = {}
    for sk, (mod_id, sobj) in raw_skins.items():
        char_key = sobj.get("Character") or ""
        if not char_key:
            continue
        battle_char = (
            mod_editor_paths.get((mod_id, sk, "BattleChar"))
            or find_fallback_battlechar(mod_id, sk)
        )
        face = (
            resolve_asset_path(mod_id, sobj.get("FaceSprite"))
            or mod_editor_paths.get((mod_id, sk, "FaceOriginChar"))
            or mod_editor_paths.get((mod_id, sk, "FaceSmallChar"))
            or ""
        )
        camp_sd = [p for p in (resolve_asset_path(mod_id, x) for x in (sobj.get("CampSD") or [])) if p]
        vfx_skills: Dict[str, str] = {}
        for vk in sobj.get("VFXChangeSkill") or []:
            if vk in vfx_map:
                orig_sk, img_p = vfx_map[vk]
                vfx_skills[orig_sk] = img_p
        skins_by_char.setdefault(char_key, []).append(
            {
                "key": sk,
                "modId": mod_id,
                "name": (sobj.get("SkinName") or sk).strip(),
                "desc": (sobj.get("SkinDesc") or "").strip(),
                "battleChar": battle_char,
                "face": face,
                "campSD": camp_sd,
                "vfxSkills": vfx_skills,
            }
        )

    # 识别所有敌方 / Boss 及其技能集合
    enemy_skill_owner: Dict[str, str] = {}  # skillKey -> enemyKey
    enemies_out: Dict[str, Dict[str, Any]] = {}
    for ek, (mod_id, eobj) in raw_enemies.items():
        ename = (eobj.get("name") or "").strip()
        esub = (eobj.get("SubName") or "").strip()
        eskills = [s for s in (eobj.get("Skills") or []) if isinstance(s, str) and s]
        cover = (
            resolve_asset_path(mod_id, eobj.get("CollactionSprite_Cover"))
            or mod_editor_paths.get((mod_id, ek, "EnemyBattleObject"))
            or resolve_asset_path(mod_id, f"{ek}/{ek}MainImage.png")
            or resolve_asset_path(mod_id, f"{ek}/{ek}Face.png")
            or mods_meta.get(mod_id, {}).get("cover", "")
        )
        enemies_out[ek] = {
            "key": ek,
            "modId": mod_id,
            "modTitle": mods_meta.get(mod_id, {}).get("title", mod_id),
            "name": ename or ek,
            "subName": esub,
            "isBoss": bool(eobj.get("Boss", False)),
            "maxhp": int(eobj.get("maxhp") or 0),
            "atk": int(eobj.get("atk") or 0),
            "def": int(eobj.get("def") or 0),
            "spd": int(eobj.get("spd") or 0),
            "story": (eobj.get("EnemyStory") or "").strip(),
            "image": cover,
            "skills": eskills,
        }
        for sk in eskills:
            enemy_skill_owner[sk] = ek

    # 统计每个 MOD 内包含哪些角色（用于归属同 MOD 的衍生/关联牌）
    mod_to_chars: Dict[str, List[str]] = {}
    for ck, (mod_id, _) in raw_chars.items():
        mod_to_chars.setdefault(mod_id, []).append(ck)

    # 纯 Boss MOD（无 Character 定义但有 Enemy 定义）
    pure_boss_mods: Set[str] = {
        m for m in mods_meta if m not in mod_to_chars and any(e["modId"] == m for e in enemies_out.values())
    }

    # 先构建全量技能对象（过滤掉既无 Name 又无 Description 的内部空触发器）
    skills_out: Dict[str, Dict[str, Any]] = {}
    for sk, (mod_id, sobj) in raw_skills.items():
        loc = mod_loc_cn.get(mod_id, {})
        name = (sobj.get("Name") or loc.get(f"Skill/{sk}_Name") or "").strip()
        desc = (sobj.get("Description") or loc.get(f"Skill/{sk}_Description") or "").strip()
        if not name and not desc:
            continue

        img = (
            resolve_asset_path(mod_id, sobj.get("Image_0"))
            or resolve_asset_path(mod_id, sobj.get("Image_1"))
            or resolve_asset_path(mod_id, sobj.get("Image_2"))
            or ""
        )
        et_key = sobj.get("Effect_Target") or ""
        es_key = sobj.get("Effect_Self") or ""
        eff_t = effects_map.get(et_key) if et_key and et_key != "null" else None
        eff_s = effects_map.get(es_key) if es_key and es_key != "null" else None

        # 查找对应的 C# DescExtended 变量解析
        d_vars: Dict[str, Any] = {}
        for ext in sobj.get("SkillExtended") or []:
            if isinstance(ext, str):
                short = ext.split(".")[-1]
                found = cs_desc_vars_all.get(ext) or cs_desc_vars_all.get(short)
                if found:
                    d_vars.update(found)
        if not d_vars and sk in cs_desc_vars_all:
            d_vars = dict(cs_desc_vars_all[sk])

        # 收集引用的自定义关键词
        kws: List[str] = []
        for field in ("PlusKeyWords", "PlusCustomKeywords"):
            for kw in sobj.get(field) or []:
                if isinstance(kw, str) and kw and kw != "null" and kw not in kws:
                    kws.append(kw)

        # 收集引用的 Buff 键（来自 Effect_Target 与 Effect_Self）
        ref_buffs: List[str] = []
        for eff in (eff_t, eff_s):
            if eff:
                for b in eff["buffs"]:
                    if b["key"] not in ref_buffs:
                        ref_buffs.append(b["key"])

        skills_out[sk] = {
            "key": sk,
            "modId": mod_id,
            "name": name or sk,
            "desc": desc,
            "useAp": int(sobj.get("UseAp")) if sobj.get("UseAp") is not None else 0,
            "target": sobj.get("Target") or "None",
            "category": sobj.get("Category") or "null",
            "rare": bool(sobj.get("Rare", False)),
            "basic": bool(sobj.get("Basic", False)),
            "noBasicSkill": bool(sobj.get("NoBasicSkill", False)),
            "noDrop": bool(sobj.get("NoDrop", False)),
            "disposable": bool(sobj.get("Disposable", False)),
            "except": bool(sobj.get("Except", False)),
            "notCount": bool(sobj.get("NotCount", False)),
            "notChuck": bool(sobj.get("NotChuck", False)),
            "ignoreTaunt": bool(sobj.get("IgnoreTaunt", False)),
            "track": bool(sobj.get("Track", False)),
            "fatal": bool(sobj.get("Fatal", False)),
            "healSkill": bool(sobj.get("HealSkill", False)),
            "nodod": bool(sobj.get("NODOD", False)),
            "autoDelete": int(sobj.get("AutoDelete") or 0),
            "counting": int(sobj.get("Counting") or 0),
            "vfx": bool(sobj.get("VFX", False)),
            "user": (sobj.get("User") or "").strip(),
            "lucyPartyDraw": (sobj.get("LucyPartyDraw") or "").strip(),
            "plusSkillView": (sobj.get("PlusSkillView") or "").strip(),
            "plusKeyWords": kws,
            "image": img,
            "effectTarget": eff_t,
            "effectSelf": eff_s,
            "refBuffs": ref_buffs,
            "descVars": d_vars if d_vars else None,
        }

    # 为每个角色归类技能（normal / basic / rare / lucyParty / derived / extra）
    char_skill_buckets: Dict[str, Dict[str, List[str]]] = {
        ck: {"main": [], "lucy": [], "derived": [], "extra": []} for ck in raw_chars
    }
    assigned_skills: Set[str] = set()

    # 辅助函数：递归收集 PlusSkillView 链
    def collect_plus_chain(start_key: str, visited: Set[str]) -> List[str]:
        chain: List[str] = []
        cur = skills_out.get(start_key, {}).get("plusSkillView", "")
        while cur and cur in skills_out and cur not in visited:
            visited.add(cur)
            chain.append(cur)
            cur = skills_out[cur].get("plusSkillView", "")
        return chain

    # Step A：角色直接持有（User == ck 或 LucyPartyDraw == ck）
    for sk, s in skills_out.items():
        u = s["user"]
        lpd = s["lucyPartyDraw"]
        if u in raw_chars:
            char_skill_buckets[u]["main"].append(sk)
            assigned_skills.add(sk)
        elif lpd in raw_chars:
            char_skill_buckets[lpd]["lucy"].append(sk)
            assigned_skills.add(sk)

    # Step B：通过 PlusSkillView 链找到的衍生技能
    for ck in raw_chars:
        base_list = char_skill_buckets[ck]["main"] + char_skill_buckets[ck]["lucy"]
        seen_chain: Set[str] = set(base_list)
        for sk in base_list:
            for dsk in collect_plus_chain(sk, seen_chain):
                if dsk not in char_skill_buckets[ck]["derived"] and dsk not in base_list:
                    char_skill_buckets[ck]["derived"].append(dsk)
                    assigned_skills.add(dsk)

    # Step C：分类敌方 / Boss 技能、露西独立技能、通用技能、以及同 MOD 剩余衍生技能
    other_lucy: List[str] = []
    other_common: List[str] = []
    other_boss_by_enemy: Dict[str, List[str]] = {}
    other_boss_unmapped: Dict[str, List[str]] = {}  # modId -> [skillKey]

    # 先按 Enemy.Skills 归组敌方技能及其 PlusSkillView
    enemy_assigned: Set[str] = set()
    for ek, eobj in enemies_out.items():
        elist: List[str] = []
        seen_e: Set[str] = set()
        for sk in eobj["skills"]:
            if sk in skills_out and sk not in seen_e:
                elist.append(sk)
                seen_e.add(sk)
                enemy_assigned.add(sk)
                for dsk in collect_plus_chain(sk, seen_e):
                    elist.append(dsk)
                    enemy_assigned.add(dsk)
        if elist:
            other_boss_by_enemy[ek] = elist

    # 多角色 MOD 的前缀归属启发式
    def match_multi_char_mod(mod_id: str, sk: str, sname: str) -> Optional[str]:
        chars_in_mod = mod_to_chars.get(mod_id, [])
        if len(chars_in_mod) == 1:
            return chars_in_mod[0]
        sl = sk.lower()
        if mod_id == "HiHouClab":
            if "maribel" in sl:
                return "MaribelHearn"
            if "renko" in sl or "usami" in sl:
                return "UsamiRenko"
            return "MaribelHearn"  # 合体/共享技归在首位并在列表中可见
        if mod_id == "YorigamiSister":
            if "shion" in sl:
                return "YorigamiShion"
            return "YorigamiJoon"
        return chars_in_mod[0] if chars_in_mod else None

    for sk, s in skills_out.items():
        if sk in assigned_skills or sk in enemy_assigned:
            continue
        u = s["user"]
        cat = s["category"]
        mod_id = s["modId"]

        # 露西独立技能
        if u in {"Lucy", "LucyDraw", "LucyCurse"} or cat == "LucySkill":
            other_lucy.append(sk)
            continue

        # 明显的 Boss 技能（纯 Boss MOD 或键名含 Boss_ / _Boss_ / E_Pachi_ / Enemy_）
        if (
            mod_id in pure_boss_mods
            or sk.startswith(("Boss_", "S_Boss"))
            or "_Boss_" in sk
            or sk.startswith("S_Infernal_")
        ):
            # 尽量挂到同 MOD 的第一个 Boss 上
            mod_enemies = [ek for ek, e in enemies_out.items() if e["modId"] == mod_id]
            if mod_enemies:
                target_ek = next((ek for ek in mod_enemies if enemies_out[ek]["isBoss"]), mod_enemies[0])
                other_boss_by_enemy.setdefault(target_ek, []).append(sk)
            else:
                other_boss_unmapped.setdefault(mod_id, []).append(sk)
            continue

        # 公共/职业基础技能
        if mod_id in {"MageBasic", "TouhouBasic", "WisdomTrial"} or cat == "PublicSkill":
            other_common.append(sk)
            continue

        # 同 MOD 角色衍生/关联技能（User 为空但写在角色 MOD 内）
        if mod_id in mod_to_chars:
            owner_ck = match_multi_char_mod(mod_id, sk, s["name"])
            if owner_ck:
                char_skill_buckets[owner_ck]["extra"].append(sk)
                assigned_skills.add(sk)
                continue

        other_common.append(sk)

    # 排序角色技能：普通技 → 固定技（FirstSkill / DefultSkill）→ 稀有技 → 露西联动抽牌 → 衍生技 → 同MOD关联技
    def skill_sort_key(ck: str, first_skill: str, sk: str) -> Tuple[int, str]:
        s = skills_out[sk]
        if s["rare"]:
            return (2, sk)
        if sk == first_skill or s["category"] == "DefultSkill":
            return (1, sk)
        return (0, sk)

    # 组装最终角色列表
    characters_out: List[Dict[str, Any]] = []
    for ck, (mod_id, cobj) in raw_chars.items():
        mmeta = mods_meta.get(mod_id, {})
        first_sk = (cobj.get("FirstSkill") or "").strip()
        fixed_basic_sk = (cobj.get("FixedBasicSkill") or "").strip()
        buckets = char_skill_buckets[ck]
        if fixed_basic_sk and fixed_basic_sk in skills_out:
            if fixed_basic_sk not in buckets["main"]:
                buckets["main"].append(fixed_basic_sk)
            if fixed_basic_sk in buckets["derived"]:
                buckets["derived"].remove(fixed_basic_sk)
            if fixed_basic_sk in buckets["extra"]:
                buckets["extra"].remove(fixed_basic_sk)
        buckets["main"].sort(key=lambda sk: skill_sort_key(ck, first_sk, sk))
        buckets["lucy"].sort()
        buckets["derived"].sort()
        buckets["extra"].sort()

        battle_char = (
            mod_editor_paths.get((mod_id, ck, "BattleChar"))
            or find_fallback_battlechar(mod_id, ck)
        )
        face = (
            resolve_asset_path(mod_id, cobj.get("face"))
            or mod_editor_paths.get((mod_id, ck, "FaceOriginChar"))
            or mod_editor_paths.get((mod_id, ck, "FaceSmallChar"))
            or ""
        )
        cover = (
            resolve_asset_path(mod_id, cobj.get("CollectionSprite_Cover"))
            or face
            or battle_char
            or mmeta.get("cover", "")
        )
        skill_face = (
            resolve_asset_path(mod_id, cobj.get("CollectionSprite_SkillFace"))
            or face
            or cover
        )
        passive_icon = resolve_asset_path(mod_id, cobj.get("PassiveIcon"))
        camp_sd = [p for p in (resolve_asset_path(mod_id, x) for x in (cobj.get("CampSD") or [])) if p]

        # 被动 DescExtended
        p_cls = (cobj.get("PassiveClassName") or "").strip()
        p_vars = cs_desc_vars_all.get(p_cls) or cs_desc_vars_all.get(p_cls.split(".")[-1]) or None

        # 台词汇总
        dialogues = {
            "campSelect": (cobj.get("CampSelectWord") or "").strip(),
            "battleStart": clean_str_list(cobj.get("Text_Battle_Start")),
            "battleCri": clean_str_list(cobj.get("Text_Battle_Cri")),
            "battleKill": clean_str_list(cobj.get("Text_Battle_Kill")),
            "battleIdle": clean_str_list(cobj.get("Text_Battle_Idle")),
            "battleND": clean_str_list(cobj.get("Text_Battle_ND")),
            "battleAllyND": clean_str_list(cobj.get("Text_Battle_AllyND")),
            "battleHealed": clean_str_list(cobj.get("Text_Battle_Healed")),
            "fieldIdle": clean_str_list(cobj.get("Text_Field_Idle")),
            "fieldGetItem": clean_str_list(cobj.get("Text_Field_GetItem")),
            "pharosLeader": clean_str_list(cobj.get("Text_PharosLeader")),
            "witch": clean_str_list(cobj.get("Text_Witch")),
            "masterTarget": (cobj.get("Text_MasterTarget") or "").strip(),
        }
        has_dialogues = any(bool(v) for v in dialogues.values())

        main_cnt = len(buckets["main"]) + len(buckets["lucy"])
        total_cnt = main_cnt + len(buckets["derived"]) + len(buckets["extra"])
        is_wip = main_cnt == 0

        # 收集与本角色 MOD 相关的非隐藏 Buff（方便在角色页也浏览）
        char_skins = sorted(skins_by_char.get(ck, []), key=lambda x: x["name"])

        characters_out.append(
            {
                "key": ck,
                "modId": mod_id,
                "modTitle": mmeta.get("title", mod_id),
                "author": mmeta.get("author", ""),
                "series": mmeta.get("series", "其他联动/同人"),
                "name": (cobj.get("name") or ck).strip(),
                "role": cobj.get("Role") or "Role_DPS",
                "gender": int(cobj.get("Gender") or 0),
                "wip": is_wip,
                "off": bool(cobj.get("Off", False)),
                "firstSkill": first_sk,
                "fixedBasicSkill": fixed_basic_sk,
                "cover": cover,
                "skillFace": skill_face,
                "face": face,
                "battleChar": battle_char,
                "campSD": camp_sd,
                "passiveName": (cobj.get("PassiveName") or "").strip(),
                "passiveDes": (cobj.get("PassiveDes") or "").strip(),
                "passiveIcon": passive_icon,
                "passiveUnlockLv1": bool(cobj.get("PassiveUnlockLV1", False)),
                "passiveVars": p_vars,
                "selectInfo": (cobj.get("SelectInfo") or "").strip(),
                "stats": {
                    "maxhp": normalize_vec2(cobj.get("MAXHP")),
                    "atk": normalize_vec2(cobj.get("ATK")),
                    "reg": normalize_vec2(cobj.get("REG")),
                    "def": normalize_vec2(cobj.get("DEF")),
                    "hit": normalize_vec2(cobj.get("HIT")),
                    "dodge": normalize_vec2(cobj.get("DODGE")),
                    "cri": normalize_vec2(cobj.get("CRI")),
                    "resDebuff": normalize_vec2(cobj.get("RES_DEBUFF")),
                    "resDot": normalize_vec2(cobj.get("RES_DOT")),
                    "resCc": normalize_vec2(cobj.get("RES_CC")),
                    "hitDebuff": normalize_vec2(cobj.get("HIT_DEBUFF")),
                    "hitDot": normalize_vec2(cobj.get("HIT_DOT")),
                    "hitCc": normalize_vec2(cobj.get("HIT_CC")),
                },
                "statView": {
                    "atk": int(cobj.get("StatView_Atk") or 0),
                    "def": int(cobj.get("StatView_Def") or 0),
                    "heal": int(cobj.get("StatView_Heal") or 0),
                    "sup": int(cobj.get("StatView_Sup") or 0),
                    "debuff": int(cobj.get("StatView_Debuff") or 0),
                    "cc": int(cobj.get("StatView_CC") or 0),
                    "dot": int(cobj.get("StatView_Dot") or 0),
                    "difficult": int(cobj.get("StatView_Difficult") or 1),
                },
                "dialogues": dialogues if has_dialogues else None,
                "skins": char_skins,
                "skills": buckets,
                "skillCounts": {
                    "main": main_cnt,
                    "derived": len(buckets["derived"]) + len(buckets["extra"]),
                    "total": total_cnt,
                },
            }
        )

    # 角色排序：正式角色优先 → 职业顺序（攻/防/支/魔）→ 名称
    role_order = {"Role_DPS": 0, "Role_Tank": 1, "Role_Support": 2, "Role_Mage": 3, "Role_Sage": 4}
    characters_out.sort(key=lambda c: (1 if c["wip"] else 0, role_order.get(c["role"], 9), c["series"], c["name"]))

    # 组装「其他」分类的 Boss 列表
    boss_entries: List[Dict[str, Any]] = []
    for ek, sk_list in other_boss_by_enemy.items():
        e = enemies_out[ek]
        boss_entries.append(
            {
                "key": ek,
                "modId": e["modId"],
                "modTitle": e["modTitle"],
                "name": e["name"],
                "subName": e["subName"],
                "isBoss": e["isBoss"],
                "maxhp": e["maxhp"],
                "atk": e["atk"],
                "def": e["def"],
                "spd": e["spd"],
                "story": e["story"],
                "image": e["image"],
                "skills": sk_list,
            }
        )
    for mod_id, sk_list in other_boss_unmapped.items():
        mmeta = mods_meta.get(mod_id, {})
        boss_entries.append(
            {
                "key": f"MOD_BOSS_{mod_id}",
                "modId": mod_id,
                "modTitle": mmeta.get("title", mod_id),
                "name": mmeta.get("title", mod_id),
                "subName": "",
                "isBoss": True,
                "maxhp": 0,
                "atk": 0,
                "def": 0,
                "spd": 0,
                "story": "",
                "image": mmeta.get("cover", ""),
                "skills": sorted(sk_list),
            }
        )
    boss_entries.sort(key=lambda b: (0 if b["isBoss"] else 1, -len(b["skills"]), b["name"]))

    # 仅保留被实际引用的或属于角色/Boss MOD 的有效 Buff，同时保留全部非空 Buff 供全局查词
    payload = {
        "meta": {
            "generatedAt": datetime.now().strftime("%Y-%m-%d %H:%M:%S"),
            "workspace": WORKSPACE_ROOT.name,
            "modCount": len(mods_meta),
            "characterCount": len(characters_out),
            "wipCharacterCount": sum(1 for c in characters_out if c["wip"]),
            "skillCount": len(skills_out),
            "buffCount": len(buffs_out),
            "keywordCount": len(keywords_out),
            "skinCount": sum(len(c["skins"]) for c in characters_out),
            "bossCount": len(boss_entries),
        },
        "roles": custom_roles,
        "sprites": sprites_map,
        "builtinKeywords": BUILTIN_KEYWORDS,
        "keywords": keywords_out,
        "buffs": buffs_out,
        "characters": characters_out,
        "skills": skills_out,
        "other": {
            "lucy": sorted(other_lucy),
            "common": sorted(other_common),
            "bosses": boss_entries,
        },
    }

    CODEX_DIR.mkdir(parents=True, exist_ok=True)
    json_str = json.dumps(payload, ensure_ascii=False, separators=(",", ":"))
    OUTPUT_JS.write_text(f"window.CODEX_DATA = {json_str};\n", encoding="utf-8")

    # 诊断汇报
    size_kb = OUTPUT_JS.stat().st_size / 1024
    missing_cover = [c["key"] for c in characters_out if not c["cover"]]
    missing_bc = [c["key"] for c in characters_out if not c["battleChar"]]
    boss_sk_cnt = sum(len(b["skills"]) for b in boss_entries)
    print(f"[OK] 已生成 {OUTPUT_JS} ({size_kb:.1f} KB)")
    print(
        f"     MOD={len(mods_meta)} | 角色={len(characters_out)} (含开发中 {payload['meta']['wipCharacterCount']}) | "
        f"皮肤={payload['meta']['skinCount']} | 技能={len(skills_out)} | 增益={len(buffs_out)} | "
        f"关键词={len(keywords_out)} | TMP图标={len(sprites_map)}"
    )
    print(f"     其他分类: 露西={len(other_lucy)} | 通用={len(other_common)} | Boss/敌方={len(boss_entries)} ({boss_sk_cnt} 技能)")
    if missing_cover:
        print(f"     [提示] 无封面角色: {missing_cover}")
    if missing_bc:
        print(f"     [提示] 无战斗立绘角色: {missing_bc}")


if __name__ == "__main__":
    build_codex()
