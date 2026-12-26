using System.Text;
using FeiyapCArk.Core.Battle;

namespace FeiyapCArk.Core.Data;

public sealed record BuffDetailInfo(
    string Key,
    string Name,
    string TagText,
    bool IsDebuff,
    string IconRawPath,
    string FallbackKey,
    string MetaLine,
    string StatSummary,
    string DescriptionBBCode
);

public sealed record SkillDetailInfo(
    string Key,
    string Name,
    string OwnerName,
    string OwnerKey,
    string ImageRawPath,
    int ApCost,
    string TargetText,
    List<string> Keywords,
    string NumbersLine,
    string DescriptionBBCode,
    List<BuffDetailInfo> RelatedBuffs
);

public static class InspectorHelper
{
    private static readonly Dictionary<string, (string Title, string Desc)> KeywordGlossary = new(StringComparer.OrdinalIgnoreCase)
    {
        ["符卡等级"] = ("符卡等级", "博丽灵梦连续使用不同卡名的手牌技能时+1层（最高5层），每层+2%命中与闪避并解锁技能强化形态；连续使用同名技能时归零。"),
        ["博丽结界"] = ("博丽结界", "每层使受到的伤害降低25%，受到直接伤害后解除。"),
        ["气质"] = ("气质", "比那名居天子每次获得增益效果时获得1点气质；用于触发各技能的「天启X」强化效果或强化绯想之剑。"),
        ["天启"] = ("天启", "当比那名居天子持有足够气质时，消耗对应气质触发额外效果；累计触发9种不同天启后解锁终极卡「全人类之绯想天」。"),
        ["天气增益"] = ("天气增益", "共20种东方绯想天天气增益（如晴岚、雾雨、苍天、川雾、台风等），提供暴击、吸血、护甲、减伤、回血、追击增伤等强力效果。"),
        ["元素祈唤"] = ("元素祈唤", "帕秋莉的固定能力：从已放逐转化的七曜元素中任选2种，即时合成对应的28种七曜组合魔法之一加入手牌。"),
        ["超额治疗"] = ("超额治疗", "治疗量同时提升体力保护条（Recovery），可将濒死或受损保护条直接抬升至最大体力。"),
        ["迅速"] = ("迅速", "使用此技能不会推进倒计时与敌人行动条，且不会增加角色过载。"),
        ["倒计时"] = ("倒计时", "使用后进入咏唱队列，每使用1张非迅速技能减少1点倒计时，归零或回合结束时发动。"),
        ["一次性"] = ("一次性", "本次战斗中使用后即从牌组移除，不会进入弃牌堆。"),
        ["放逐"] = ("放逐", "使用后移入放逐区，可被帕秋莉等特定机制检索或转化为元素等级。"),
    };

    public static string FormatTargetType(string target) => target switch
    {
        "enemy" => "单个敌人",
        "all_enemy" or "all_onetarget" => "全体敌人",
        "random_enemy" => "随机敌人",
        "ally" => "单个友军",
        "otherally" => "其他友军",
        "all_ally" => "全体友军",
        "all_allyonly" => "其他全体友军",
        "self" => "自身",
        "all" => "战场全体",
        "Misc" or "none" => "无目标 / 即时生效",
        _ => target
    };

    public static string FormatBuffTag(BuffData data)
    {
        if (!data.Debuff) return data.Barrier ? "护盾" : "增益";
        return data.BuffTag.ToUpperInvariant() switch
        {
            "DOT" => "痛苦减益",
            "CROWDCONTROL" => "干扰减益",
            "DEBUFF" => "弱化减益",
            _ => "减益"
        };
    }

    public static string FormatStatModifiers(Stat s, PerStat p, int stacks = 1)
    {
        int mult = Math.Max(1, stacks);
        var parts = new List<string>();
        void AddF(string label, float v, string suffix = "")
        {
            float val = v * mult;
            if (Math.Abs(val) >= 0.01f) parts.Add($"{label} {(val > 0 ? "+" : "")}{(int)MathF.Round(val)}{suffix}");
        }
        void AddI(string label, int v, string suffix = "")
        {
            int val = v * mult;
            if (val != 0) parts.Add($"{label} {(val > 0 ? "+" : "")}{val}{suffix}");
        }

        AddI("最大体力", s.MaxHP);
        AddI("最大体力", p.MaxHP, "%");
        AddF("攻击", s.Atk);
        AddI("伤害", p.Damage, "%");
        AddF("治疗力", s.Reg);
        AddI("治疗量", p.Heal, "%");
        AddF("防御", s.Def, "%");
        AddF("暴击", s.Cri, "%");
        AddF("暴伤", s.PlusCriDmg, "%");
        AddF("命中", s.Hit, "%");
        AddF("闪避", s.Dod, "%");
        AddF("防御穿透", s.Penetration, "%");
        AddF("受到伤害", s.DmgTaken, "%");
        AddF("受治疗量", s.HealTaken, "%");
        AddF("干扰命中", s.HitCC, "%");
        AddF("弱化命中", s.HitDebuff, "%");
        AddF("痛苦命中", s.HitDot, "%");
        AddF("干扰抵抗", s.ResCC, "%");
        AddF("弱化抵抗", s.ResDebuff, "%");
        AddF("痛苦抵抗", s.ResDot, "%");
        AddI("嘲讽/仇恨", s.AggroPer, "%");
        AddI("每回合抽牌", s.PlusDraw);
        AddI("每回合回蓝", s.MPR);
        if (s.Stun) parts.Add("眩晕");
        if (s.Invincibility) parts.Add("无敌");
        if (s.PerfectDodge) parts.Add("完美闪避");
        if (s.IgnoreTaunt) parts.Add("无视嘲讽");
        if (s.Strength) parts.Add("保护体力条");
        if (s.Weak) parts.Add("虚弱");
        if (s.DeadImmune > 0) parts.Add("免疫无法战斗");
        return string.Join(" · ", parts);
    }

    public static BuffDetailInfo DescribeLiveBuff(Buff buff)
    {
        var data = buff.BuffData;
        string name = RichTextHelper.ToPlainText(data.Name);
        if (string.IsNullOrWhiteSpace(name)) name = data.Key;

        var meta = new List<string> { FormatBuffTag(data) };
        if (data.MaxStack > 1 || buff.StackNum > 1) meta.Add($"层数 {buff.StackNum}/{data.MaxStack}");
        meta.Add(buff.LifeTime > 0 ? $"剩余 {buff.LifeTime} 回合" : "永久 / 特殊解除");
        if (buff.BarrierHP > 0) meta.Add($"护盾值 {buff.BarrierHP}");
        if (buff.Usestate != null && !buff.Usestate.IsDummy) meta.Add($"来源: {buff.Usestate.Name}");
        if (buff.CantDisable) meta.Add("不可解除");

        string stats = FormatStatModifiers(buff.PlusStat, buff.PlusPerStat, buff.StackNum);
        string desc = RichTextHelper.ToBBCode(buff.DescExtended());

        if (!string.IsNullOrEmpty(data.TickKey))
        {
            var tick = ModDatabase.Instance.GetSkillEffect(data.TickKey);
            if (tick != null)
            {
                BattleChar src = buff.Usestate ?? buff.BChar;
                int stacks = Math.Max(1, buff.StackNum);
                if (tick.DmgPer > 0 || tick.DmgBase > 0)
                {
                    int dmg = (int)(BattleMath.PerToNum(src.GetStat.Atk, tick.DmgPer) + tick.DmgBase) * stacks;
                    desc = $"[color=#FF6B81]每回合结束造成 {dmg} 点痛苦伤害。[/color]\n" + desc;
                }
                if (tick.HealPer > 0 || tick.HealBase > 0)
                {
                    int hl = (int)(BattleMath.PerToNum(src.GetStat.Reg, tick.HealPer) + tick.HealBase) * stacks;
                    desc = $"[color=#4ADE80]每回合结束恢复 {hl} 点体力。[/color]\n" + desc;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(desc) && !string.IsNullOrWhiteSpace(stats))
            desc = $"[color=#E2E8F0]{stats}[/color]";
        if (string.IsNullOrWhiteSpace(desc))
            desc = "[color=#94A3B8]（特殊状态效果）[/color]";

        return new BuffDetailInfo(
            data.Key,
            name,
            FormatBuffTag(data),
            data.Debuff,
            data.Icon,
            data.Key,
            string.Join("  |  ", meta),
            stats,
            desc
        );
    }

    public static BuffDetailInfo DescribeBuffData(BuffData data, BattleChar? source = null)
    {
        string name = RichTextHelper.ToPlainText(data.Name);
        if (string.IsNullOrWhiteSpace(name)) name = data.Key;

        var meta = new List<string> { FormatBuffTag(data) };
        if (data.MaxStack > 1) meta.Add($"最多 {data.MaxStack} 层");
        meta.Add(data.LifeTime > 0 ? $"持续 {data.LifeTime} 回合" : "持续至战斗结束/条件解除");
        if (data.Debuff && data.TagPer > 0) meta.Add($"基础成功率 {data.TagPer}%");

        string stats = "";
        string desc = data.Description;
        // Instantiate temporary buff briefly to inspect static Init() PlusStat if description is empty or has stat effects
        try
        {
            var probe = ContentRegistry.CreateBuff(data.ClassName, data.Key);
            if (source != null)
            {
                probe.Setup(data, source, source);
                probe.Init();
                stats = FormatStatModifiers(probe.PlusStat, probe.PlusPerStat, 1);
                string ext = probe.DescExtended();
                if (!string.IsNullOrWhiteSpace(ext)) desc = ext;
            }
        }
        catch { }

        string bb = RichTextHelper.ToBBCode(desc);
        if (!string.IsNullOrEmpty(data.TickKey))
        {
            var tick = ModDatabase.Instance.GetSkillEffect(data.TickKey);
            if (tick != null)
            {
                if (tick.DmgPer > 0 || tick.DmgBase > 0)
                {
                    string val = source != null
                        ? $"{(int)(BattleMath.PerToNum(source.GetStat.Atk, tick.DmgPer) + tick.DmgBase)} 点"
                        : $"{tick.DmgPer}% 攻击力" + (tick.DmgBase > 0 ? $" + {tick.DmgBase}" : "");
                    bb = $"[color=#FF6B81]每回合造成 {val} 痛苦伤害。[/color]\n" + bb;
                }
                if (tick.HealPer > 0 || tick.HealBase > 0)
                {
                    string val = source != null
                        ? $"{(int)(BattleMath.PerToNum(source.GetStat.Reg, tick.HealPer) + tick.HealBase)} 点"
                        : $"{tick.HealPer}% 治疗力" + (tick.HealBase > 0 ? $" + {tick.HealBase}" : "");
                    bb = $"[color=#4ADE80]每回合恢复 {val} 体力。[/color]\n" + bb;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(bb) && !string.IsNullOrWhiteSpace(stats))
            bb = $"[color=#E2E8F0]{stats}[/color]";
        if (string.IsNullOrWhiteSpace(bb))
            bb = "[color=#94A3B8]（战斗特殊增益/减益）[/color]";

        return new BuffDetailInfo(
            data.Key,
            name,
            FormatBuffTag(data),
            data.Debuff,
            data.Icon,
            data.Key,
            string.Join("  |  ", meta),
            stats,
            bb
        );
    }

    public static SkillDetailInfo DescribeSkill(Skill skill, BattleChar? sampleTarget = null)
    {
        var sd = skill.MySkill;
        var keywords = BuildKeywords(sd, skill.EffectiveNotCount, skill.Counting, skill.EffectiveDisposable, skill.Except, skill.EffectiveIgnoreTaunt, skill.Track);

        var numParts = new List<string>();
        if (skill.TargetDamage > 0)
        {
            int cri = sampleTarget != null ? skill.GetCriPer(sampleTarget) : Math.Clamp((int)MathF.Round(skill.Master.GetStat.Cri + (skill.EffectTarget?.Cri ?? 0)), 0, 100);
            int hit = sampleTarget != null ? skill.GetHitPer(sampleTarget) : Math.Clamp((int)MathF.Round(skill.Master.GetStat.Hit + ((skill.EffectTarget?.Hit ?? 100) - 100)), 0, 100);
            numParts.Add($"[color=#FCA5A5]⚔ 预计伤害 {skill.TargetDamage}[/color] (命中 {hit}% / 暴击 {cri}%)");
        }
        if (skill.TargetHeal > 0)
        {
            numParts.Add($"[color=#86EFAC]💚 预计治疗 {skill.TargetHeal}[/color]");
        }
        if (skill.EffectTarget?.Ap > 0 || skill.EffectSelf?.Ap > 0)
        {
            int apGain = (skill.EffectTarget?.Ap ?? 0) + (skill.EffectSelf?.Ap ?? 0);
            numParts.Add($"[color=#38BDF8]✦ 恢复法力 +{apGain}[/color]");
        }

        string rawDesc = skill.GetResolvedDescription();
        string descBB = RichTextHelper.ToBBCode(rawDesc);

        var related = CollectRelatedBuffs(sd, skill, rawDesc, skill.Master);
        if (string.IsNullOrWhiteSpace(descBB) && related.Count > 0)
        {
            descBB = string.Join("\n", related.Select(r => $"施加 [b][color={(r.IsDebuff ? "#FCA5A5" : "#7DD3FC")}]{r.Name}[/color][/b]：{RichTextHelper.ToPlainText(r.DescriptionBBCode)}"));
        }

        return new SkillDetailInfo(
            sd.Key,
            skill.Name,
            skill.IsLucySkill ? "露西通用" : skill.Master.Name,
            skill.Master.Key,
            sd.Image0,
            skill.AP,
            FormatTargetType(skill.TargetType),
            keywords,
            string.Join("   ", numParts),
            descBB,
            related
        );
    }

    public static SkillDetailInfo DescribeSkillData(SkillData sd, string ownerName, string ownerKey)
    {
        var keywords = BuildKeywords(sd, sd.NotCount, sd.Counting, sd.Disposable, sd.Except, sd.IgnoreTaunt, sd.Track);
        var ef = ModDatabase.Instance.GetSkillEffect(sd.EffectTargetKey);
        var numParts = new List<string>();
        if (ef != null && (ef.DmgPer > 0 || ef.DmgBase > 0))
            numParts.Add($"[color=#FCA5A5]⚔ 伤害倍率 {ef.DmgPer}%" + (ef.DmgBase > 0 ? $" + {ef.DmgBase}" : "") + "[/color]");
        if (ef != null && (ef.HealPer > 0 || ef.HealBase > 0))
            numParts.Add($"[color=#86EFAC]💚 治疗倍率 {ef.HealPer}%" + (ef.HealBase > 0 ? $" + {ef.HealBase}" : "") + "[/color]");

        string descBB = RichTextHelper.ToBBCode(sd.Description);
        var related = CollectRelatedBuffs(sd, null, sd.Description, null);
        return new SkillDetailInfo(
            sd.Key,
            sd.Name,
            ownerName,
            ownerKey,
            sd.Image0,
            sd.UseAp,
            FormatTargetType(sd.Target),
            keywords,
            string.Join("   ", numParts),
            descBB,
            related
        );
    }

    private static List<string> BuildKeywords(SkillData sd, bool swift, int counting, bool disposable, bool except, bool ignoreTaunt, bool track)
    {
        var k = new List<string>();
        if (sd.Rare) k.Add("稀有");
        if (swift) k.Add("迅速");
        if (counting > 0) k.Add($"倒计时 {counting}");
        if (disposable) k.Add("一次性");
        if (except) k.Add("放逐");
        if (ignoreTaunt) k.Add("无视嘲讽");
        if (track) k.Add("追踪");
        if (sd.Fatal) k.Add("致命");
        if (sd.NODOD) k.Add("必中");
        return k;
    }

    private static List<BuffDetailInfo> CollectRelatedBuffs(SkillData sd, Skill? liveSkill, string rawDesc, BattleChar? source)
    {
        var result = new List<BuffDetailInfo>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void TryAddBuffKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || !seen.Add(key)) return;
            var bd = ModDatabase.Instance.GetBuff(key);
            if (bd == null || bd.Hide) return;
            result.Add(DescribeBuffData(bd, source));
        }

        var efT = ModDatabase.Instance.GetSkillEffect(sd.EffectTargetKey);
        if (efT != null) foreach (var b in efT.Buffs) TryAddBuffKey(b);
        var efS = ModDatabase.Instance.GetSkillEffect(sd.EffectSelfKey);
        if (efS != null) foreach (var b in efS.Buffs) TryAddBuffKey(b);

        if (liveSkill != null)
        {
            foreach (var ext in liveSkill.AllExtendeds)
            {
                foreach (var b in ext.TargetBuff) TryAddBuffKey(b.BuffKey);
                foreach (var b in ext.SelfBuff) TryAddBuffKey(b.BuffKey);
            }
        }

        // Match buff names mentioned in [名称] or plain text from same MOD
        string plainDesc = RichTextHelper.ToPlainText(rawDesc);
        foreach (var bd in ModDatabase.Instance.Buffs.Values)
        {
            if (bd.Hide || seen.Contains(bd.Key)) continue;
            if (!string.IsNullOrEmpty(sd.ModName) && !string.Equals(bd.ModName, sd.ModName, StringComparison.OrdinalIgnoreCase)) continue;
            string bName = RichTextHelper.ToPlainText(bd.Name);
            if (bName.Length >= 2 && (plainDesc.Contains($"[{bName}]") || plainDesc.Contains($"「{bName}」")))
            {
                TryAddBuffKey(bd.Key);
            }
        }

        // Add relevant keyword glossary boxes (max 6 total sub-cards so popup stays compact & readable)
        foreach (var kv in KeywordGlossary)
        {
            if (result.Count >= 6) break;
            if (plainDesc.Contains(kv.Key, StringComparison.OrdinalIgnoreCase) && seen.Add("KW_" + kv.Key))
            {
                result.Add(new BuffDetailInfo(
                    "KW_" + kv.Key,
                    kv.Value.Title,
                    "机制说明",
                    false,
                    "",
                    "",
                    "关键词",
                    "",
                    $"[color=#E2E8F0]{kv.Value.Desc}[/color]"
                ));
            }
        }

        return result.Take(6).ToList();
    }
}
