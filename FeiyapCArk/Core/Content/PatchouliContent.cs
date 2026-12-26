using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Content;

public static class PatchouliContentRegistrar
{
    private static bool _registered;

    public static void RegisterAll()
    {
        if (_registered) return;
        _registered = true;

        ContentRegistry.RegisterPassive("PatchouliKnowledge.P_PatchouliKnowledge", () => new P_PatchouliKnowledge());
        ContentRegistry.RegisterEnemyAI("PatchouliKnowledge.E_Pachi_Infernal", () => new EnemyAI());

        // Buffs
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Infernal_P", () => new B_Infernal_P());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_0", () => new B_Pachi_0_0());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_0_1", () => new B_Pachi_0_0_1());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_1", () => new B_Pachi_0_1());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_1_1", () => new B_Pachi_0_1_1());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_1_2", () => new B_Pachi_0_1_2());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_2", () => new B_Pachi_0_2());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_0_4", () => new B_Pachi_0_4());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_1_1", () => new Buff());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_1_2", () => new B_Pachi_1_2());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_1_4", () => new B_Pachi_1_4());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_1_5", () => new B_Pachi_1_5());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_1_6", () => new B_Pachi_1_6());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_2_6", () => new B_Pachi_2_6());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_2_6_1", () => new B_Pachi_2_6_1());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_3_5", () => new Buff());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_3_6", () => new B_Pachi_3_6());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_4_4", () => new B_Pachi_4_4());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_4_5", () => new B_Pachi_4_5());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_4_6", () => new B_Pachi_4_6());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_6_6", () => new B_Pachi_6_6());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_6_6_1", () => new B_Pachi_6_6_1());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_Barrier", () => new B_Common_Barrier());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_P", () => new B_Pachi_P());
        ContentRegistry.RegisterBuff("PatchouliKnowledge.B_Pachi_P_1", () => new B_Pachi_P_1());

        // Core & Element & Summon Skills
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_P", () => new S_Pachi_P());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Infernal_0", () => new S_Infernal_0());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_0", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_1", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_2", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_3", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_4", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_5", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_6", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_E_7", () => new S_Pachi_E_7());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_LucyD", () => new S_Pachi_LucyD());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.SE_Pachi_C_0", () => new SE_Pachi_C_0());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.SE_Pachi_C_1", () => new SE_Pachi_C_1());

        // All 28 Seven-Element Combination Skills (0_0 through 6_6)
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_0", () => new S_Pachi_Sk_0_0());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_1", () => new S_Pachi_Sk_0_1());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_2", () => new S_Pachi_Sk_0_2());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_3", () => new S_Pachi_Sk_0_3());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_4", () => new S_Pachi_Sk_0_4());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_5", () => new S_Pachi_Sk_0_5());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_0_6", () => new S_Pachi_Sk_0_6());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_1_1", () => new S_Pachi_Sk_1_1());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_1_2", () => new S_Pachi_Sk_1_2());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_1_3", () => new S_Pachi_Sk_1_3());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_1_4", () => new S_Pachi_Sk_1_4());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_1_5", () => new S_Pachi_Sk_1_5());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_1_6", () => new S_Pachi_Sk_1_6());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_2_2", () => new S_Pachi_Sk_2_2());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_2_3", () => new S_Pachi_Sk_2_3());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_2_4", () => new S_Pachi_Sk_2_4());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_2_5", () => new S_Pachi_Sk_2_5());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_2_6", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_3_3", () => new S_Pachi_Sk_3_3());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_3_4", () => new S_Pachi_Sk_3_4());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_3_5", () => new S_Pachi_Sk_3_5());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_3_6", () => new S_Pachi_Sk_3_6());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_4_4", () => new S_Pachi_Sk_4_4());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_4_5", () => new S_Pachi_Sk_4_5());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_4_6", () => new S_Pachi_Sk_4_6());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_5_5", () => new S_Pachi_Sk_5_5());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_5_6", () => new S_Pachi_Sk_5_6());
        ContentRegistry.RegisterSkillExtended("PatchouliKnowledge.S_Pachi_Sk_6_6", () => new SkillExtended());
    }
}

public sealed class BV_Pachi_P
{
    public int[] ElementLevel { get; } = new int[7];
    public bool[] SunUsed { get; } = new bool[7];
    public bool[] MoonUsed { get; } = new bool[7];
    public int PatchouliCastCount { get; set; }

    public void AddElementLevel(BattleSystem bs, int index, int delta)
    {
        if (index < 0 || index >= 7) return;
        ElementLevel[index] += delta;
        foreach (var h in bs.IReturnAll<IP_ElementLevelUp>())
            h.ElementLevelUp(index, ElementLevel[index]);
    }

    public bool CanPair(int a, int b)
    {
        if (ElementLevel[a] <= 0 || ElementLevel[b] <= 0) return false;
        if (a == 5 && SunUsed[b]) return false;
        if (b == 5 && SunUsed[a]) return false;
        if (a == 6 && MoonUsed[b]) return false;
        if (b == 6 && MoonUsed[a]) return false;
        return true;
    }

    public bool IsSunAvailable()
    {
        if (ElementLevel[5] <= 0) return false;
        for (int i = 0; i < 7; i++)
            if (ElementLevel[i] > 0 && !SunUsed[i]) return true;
        return false;
    }

    public bool IsMoonAvailable()
    {
        if (ElementLevel[6] <= 0) return false;
        for (int i = 0; i < 7; i++)
            if (ElementLevel[i] > 0 && !MoonUsed[i]) return true;
        return false;
    }

    public string SynthesizePair(int a, int b)
    {
        if (a == 5) SunUsed[b] = true;
        if (b == 5) SunUsed[a] = true;
        if (a == 6) MoonUsed[b] = true;
        if (b == 6) MoonUsed[a] = true;
        int lo = Math.Min(a, b);
        int hi = Math.Max(a, b);
        return $"S_Pachi_Sk_{lo}_{hi}";
    }
}

public sealed class P_PatchouliKnowledge : PassiveChar, IP_BattleStart_Ones, IP_OnSkillExcept, IP_PlayerTurn, IP_SkillUse_User
{
    public static readonly string[] ElementKeys =
    {
        "S_Pachi_E_0", "S_Pachi_E_1", "S_Pachi_E_2", "S_Pachi_E_3", "S_Pachi_E_4", "S_Pachi_E_5", "S_Pachi_E_6"
    };

    public static int ElementIndexOf(string key) => Array.FindIndex(ElementKeys, k => k.Equals(key, StringComparison.OrdinalIgnoreCase));

    public void BattleStart(BattleSystem bs)
    {
        var bv = BChar.GetOrCreateBattleValue<BV_Pachi_P>();
        BChar.BuffAdd("B_Pachi_P", BChar);

        var toExile = bs.AllyTeam.SkillsDeck
            .Where(s => s.Master == BChar && ElementIndexOf(s.MySkill.Key) >= 0)
            .ToList();

        foreach (var sk in toExile)
        {
            bs.AllyTeam.SkillsDeck.Remove(sk);
            bs.AllyTeam.SkillsExcept.Add(sk);
            OnSkillExcept(sk);
        }

        // If player put no element cards in deck, grant LV1 of all 5 base elements as fallback so S_Pachi_P is always usable
        if (bv.ElementLevel.All(x => x == 0))
        {
            for (int i = 0; i < 5; i++) bv.AddElementLevel(bs, i, 1);
        }

        bs.Log($"帕秋莉放逐了 {toExile.Count} 张元素牌并转化为七曜元素等级！[{string.Join("/", bv.ElementLevel)}]");
    }

    public void OnSkillExcept(Skill skill)
    {
        int idx = ElementIndexOf(skill.MySkill.Key);
        if (idx >= 0 && BChar.Battle != null)
            BChar.GetOrCreateBattleValue<BV_Pachi_P>().AddElementLevel(BChar.Battle, idx, 1);
    }

    public void Turn()
    {
        if (BChar is BattleAlly ally)
        {
            ally.BasicSkillUsedThisTurn = false;
            ally.BasicSkillCooldown = 0;
            if (ally.Level >= 3) BChar.BuffAdd("B_Pachi_P_1", BChar);
            if (ally.Level >= 5) BChar.BuffAdd("B_Pachi_P_1", BChar);
        }
    }

    public void SkillUse(Skill skill, List<BattleChar> targets)
    {
        if (!skill.FreeUse && !skill.PlusHit)
            BChar.GetOrCreateBattleValue<BV_Pachi_P>().PatchouliCastCount++;
    }
}

public sealed class B_Pachi_P : Buff, IP_ElementLevelUp
{
    public override void Init() => RefreshFromLevels();
    public void ElementLevelUp(int elementIndex, int newLevel) => RefreshFromLevels();

    private void RefreshFromLevels()
    {
        var lv = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel;
        PlusStat.HitCC = lv[0] * 5;
        PlusStat.HitDebuff = lv[0] * 5;
        PlusStat.ResCC = lv[0] * 5;
        PlusStat.ResDebuff = lv[0] * 5;
        PlusStat.HitDot = lv[1] * 5;
        PlusStat.ResDot = lv[1] * 5;
        PlusStat.Reg = lv[2];
        PlusStat.Dod = lv[2];
        PlusStat.Atk = lv[3];
        PlusStat.Cri = lv[3];
        PlusStat.Def = lv[4] * 4;
        PlusStat.PlusCriDmg = lv[5] * 50;
        PlusStat.DmgTaken = lv[6] * -20;
    }

    public override string DescExtended()
    {
        var lv = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel;
        return BuffData.Description
            .Replace("&a", lv[0].ToString())
            .Replace("&b", lv[1].ToString())
            .Replace("&c", lv[2].ToString())
            .Replace("&d", lv[3].ToString())
            .Replace("&e", lv[4].ToString())
            .Replace("&f", lv[5].ToString())
            .Replace("&g", lv[6].ToString());
    }
}

public sealed class B_Pachi_P_1 : Buff, IP_SkillUse_BasicSkill
{
    public void SkillUseBasicSkill(Skill skill)
    {
        if (skill.Master == BChar && skill.MySkill.Key.Equals("S_Pachi_P", StringComparison.OrdinalIgnoreCase) && BChar is BattleAlly ally)
        {
            ally.BasicSkillUsedThisTurn = false;
            ally.BasicSkillCooldown = 0;
            SelfStackDestroy();
        }
    }
}

public sealed class S_Pachi_P : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var bv = BChar.GetOrCreateBattleValue<BV_Pachi_P>();

        var firstOptions = new List<Skill>();
        for (int i = 0; i < 5; i++)
            if (bv.ElementLevel[i] > 0) firstOptions.Add(Skill.TempSkill(P_PatchouliKnowledge.ElementKeys[i], BChar, BChar.MyTeam));
        if (bv.IsSunAvailable()) firstOptions.Add(Skill.TempSkill(P_PatchouliKnowledge.ElementKeys[5], BChar, BChar.MyTeam));
        if (bv.IsMoonAvailable()) firstOptions.Add(Skill.TempSkill(P_PatchouliKnowledge.ElementKeys[6], BChar, BChar.MyTeam));

        if (firstOptions.Count == 0) return;

        bs.RequestSkillChoice("元素祈唤 — 请选择第 1 个元素", firstOptions, firstPick =>
        {
            if (firstPick == null) return;
            int idx1 = P_PatchouliKnowledge.ElementIndexOf(firstPick.MySkill.Key);
            var secondOptions = new List<Skill>();
            for (int j = 0; j < 7; j++)
            {
                if (bv.CanPair(idx1, j))
                    secondOptions.Add(Skill.TempSkill(P_PatchouliKnowledge.ElementKeys[j], BChar, BChar.MyTeam));
            }

            bs.RequestSkillChoice($"元素祈唤（已选 {firstPick.Name}）— 请选择第 2 个元素", secondOptions, secondPick =>
            {
                if (secondPick == null) return;
                int idx2 = P_PatchouliKnowledge.ElementIndexOf(secondPick.MySkill.Key);
                string synthKey = bv.SynthesizePair(idx1, idx2);
                var synth = Skill.TempSkill(synthKey, BChar, BChar.MyTeam);
                synth.Except = true;
                bs.AllyTeam.AddToHand(synth, isTemp: true);
                bs.Log($"✨ 帕秋莉祈唤合成了「{synth.Name}」并加入手牌！");
            });
        });
    }
}

// === PATCHOULI BUFFS ===
public sealed class B_Infernal_P : Buff, IP_PlayerTurn, IP_TurnEnd
{
    public void Turn()
    {
        if (BChar.Battle == null) return;
        int dmg = Math.Max(1, (int)(BChar.GetStat.Atk * 0.33f));
        foreach (var e in BChar.Battle.EnemyTeam.AliveChars.ToList())
            e.Damage(BChar, dmg, cri: false, pain: true);
    }

    public void TurnEnd()
    {
        if (BChar.Battle == null) return;
        bool hasOtherEnemy = BChar.Battle.EnemyTeam.AliveChars.Any(c => !c.Key.Equals("E_Pachi_Infernal", StringComparison.OrdinalIgnoreCase));
        if (!hasOtherEnemy) BChar.Dead();
    }

    public override string DescExtended() =>
        BuffData.Description.Replace("&a", ((int)(BChar.GetStat.Atk * 0.33f)).ToString());
}

public sealed class B_Pachi_0_0 : Buff, IP_SkillUse_User
{
    public void SkillUse(Skill skill, List<BattleChar> targets)
    {
        targets.Clear();
        targets.Add(BChar);
        SelfStackDestroy();
    }
}

public sealed class B_Pachi_0_0_1 : Buff { public override void Init() => PlusStat.Def = -5f; }

public sealed class B_Pachi_0_1 : Buff
{
    public override void Init()
    {
        PlusPerStat.Damage = -5;
        PlusStat.Def = -5f;
        PlusStat.Hit = -5f;
        PlusStat.Cri = -5f;
        PlusStat.Dod = -5f;
        PlusStat.ResCC = 10f;
        PlusStat.ResDebuff = 10f;
        PlusStat.ResDot = 10f;
    }
}

public sealed class B_Pachi_0_1_1 : Buff, IP_SkillUse_User
{
    public void SkillUse(Skill skill, List<BattleChar> targets)
    {
        if (BChar.Battle != null && BChar.Battle.Rng.Next(100) < 10 * StackNum)
        {
            targets.Clear();
            BChar.Battle.Log($"{BChar.Name} 受异常状态影响，行动失效！");
            SelfDestroy();
        }
    }

    public override string DescExtended() => BuffData.Description.Replace("&a", (10 * StackNum).ToString());
}

public sealed class B_Pachi_0_1_2 : Buff
{
    protected override void OnTurnTick()
    {
        int dotStacks = BChar.GetBuffs(GetBuffType.DOT).Sum(b => b.StackNum);
        if (dotStacks > 0)
            BChar.Damage(Usestate ?? BChar, dotStacks, cri: false, pain: true);
    }
}

public sealed class B_Pachi_0_2 : Buff
{
    public override void Init()
    {
        PlusStat.ResCC = 10f;
        PlusStat.ResDebuff = 10f;
        PlusPerStat.Damage = 5;
    }
}

public sealed class B_Pachi_0_4 : Buff, IP_DamageTake
{
    public void DamageTake(BattleChar user, int dmg, bool cri, ref bool resist, bool noDef, bool noEffect, BattleChar target)
    {
        if (target == BChar && dmg >= (Usestate?.GetStat.Def ?? 0) * 0.25f)
            SelfStackDestroy();
    }

    public override string DescExtended() =>
        BuffData.Description.Replace("&user", Usestate?.Name ?? "帕秋莉").Replace("&a", ((int)((Usestate?.GetStat.Def ?? 0) * 0.25f)).ToString());
}

public sealed class B_Pachi_1_2 : Buff
{
    public override void Init()
    {
        PlusStat.CriHit = -10;
        PlusStat.ResDot = 10f;
    }
}

public sealed class B_Pachi_1_4 : Buff, IP_TurnEnd, IP_DamageTake
{
    public override void Init()
    {
        int lv1 = (Usestate ?? BChar).GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[1];
        PlusStat.Def = 10 + lv1 * 4;
        PlusStat.Spd = -1;
    }

    private int CalcShieldOrHeal()
    {
        var u = Usestate ?? BChar;
        int lv4 = u.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[4];
        return Math.Max(1, (int)(u.GetStat.Def * (0.5f + lv4 * 0.1f)));
    }

    public void TurnEnd()
    {
        BChar.Heal(Usestate ?? BChar, CalcShieldOrHeal(), cri: false);
        SelfStackDestroy();
    }

    public void DamageTake(BattleChar user, int dmg, bool cri, ref bool resist, bool noDef, bool noEffect, BattleChar target)
    {
        if (target == BChar && dmg > 0)
        {
            BChar.AddBarrier(CalcShieldOrHeal(), Usestate ?? BChar, "B_Pachi_Barrier");
            SelfStackDestroy();
        }
    }

    public override string DescExtended() =>
        BuffData.Description.Replace("&user", Usestate?.Name ?? "帕秋莉").Replace("&a", ((int)((Usestate?.GetStat.Def ?? 0) * 0.5f)).ToString());
}

public sealed class B_Pachi_1_5 : Buff { public override void Init() => PlusStat.PlusDraw = 1; }
public sealed class B_Pachi_1_6 : Buff { public override void Init() => PlusStat.MPR = 1; }

public sealed class B_Pachi_2_6 : Buff, IP_Targeted
{
    public override void FixedUpdate()
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var list = BChar.IsAlly ? bs.AllyTeam.AliveChars : bs.EnemyTeam.AliveChars;
        if (list.Any(c => c.BuffFind("B_Pachi_2_6_1"))) return;
        int idx = list.IndexOf(BChar);
        if (idx > 0) list[idx - 1].BuffAdd("B_Pachi_2_6_1", Usestate);
        else if (idx >= 0 && idx + 1 < list.Count) list[idx + 1].BuffAdd("B_Pachi_2_6_1", Usestate);
    }

    public void Targeted(Skill skill, List<BattleChar> targets)
    {
        if (targets.Count != 1 || targets[0] != BChar || skill.FreeUse || skill.PlusHit || BChar.Battle == null) return;
        var list = BChar.IsAlly ? BChar.Battle.AllyTeam.AliveChars : BChar.Battle.EnemyTeam.AliveChars;
        var linked = list.FirstOrDefault(c => c.BuffFind("B_Pachi_2_6_1"));
        if (linked != null && !linked.IsDead)
            BChar.Battle.ForceAction(skill.CloneSkill(), linked, isFollowUp: true);
    }
}

public sealed class B_Pachi_2_6_1 : Buff, IP_Targeted
{
    public override void FixedUpdate()
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var list = BChar.IsAlly ? bs.AllyTeam.AliveChars : bs.EnemyTeam.AliveChars;
        if (!list.Any(c => c.BuffFind("B_Pachi_2_6"))) SelfDestroy();
    }

    public void Targeted(Skill skill, List<BattleChar> targets)
    {
        if (targets.Count != 1 || targets[0] != BChar || skill.FreeUse || skill.PlusHit || BChar.Battle == null) return;
        var list = BChar.IsAlly ? BChar.Battle.AllyTeam.AliveChars : BChar.Battle.EnemyTeam.AliveChars;
        var linked = list.FirstOrDefault(c => c.BuffFind("B_Pachi_2_6"));
        if (linked != null && !linked.IsDead)
            BChar.Battle.ForceAction(skill.CloneSkill(), linked, isFollowUp: true);
    }
}

public sealed class B_Pachi_3_6 : Buff, IP_HPChange
{
    public void HPChange(BattleChar target, bool healed)
    {
        if (target == BChar && BChar.HP > 0 && BChar.HP <= (int)(BChar.MaxHP * 0.13f))
        {
            BChar.Battle?.Log($"💀 帕秋莉斩杀印记触发：{BChar.Name} 体力低于 13%，直接处决！");
            BChar.HP = 0;
        }
    }
}

public sealed class B_Pachi_4_4 : Buff, IP_DamageTakeChange
{
    public override void Init() => PlusStat.Strength = true;

    public int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect)
    {
        if (hit == BChar && dmg > 0)
        {
            int def = (int)MathF.Round((Usestate ?? BChar).GetStat.Def);
            dmg -= dmg * def * 5 / 1000;
            SelfStackDestroy();
        }
        return Math.Max(0, dmg);
    }

    public override string DescExtended() =>
        BuffData.Description.Replace("&user", Usestate?.Name ?? "帕秋莉").Replace("&a", ((int)((Usestate?.GetStat.Def ?? 0) * 0.5f)).ToString());
}

public sealed class B_Pachi_4_5 : Buff
{
    public override void Init() => BuffStat();
    public override void BuffStat()
    {
        PlusStat.Atk = 1f;
        PlusStat.Def = 4f;
        PlusStat.Cri = StackNum >= 5 ? 100f / StackNum : 0f;
    }
}

public sealed class B_Pachi_4_6 : Buff
{
    public override void Init()
    {
        PlusStat.Strength = true;
        PlusPerStat.MaxHP = 70;
    }
}

public sealed class B_Pachi_6_6 : Buff, IP_SkillUse_Team
{
    public override void Init() => PlusStat.Invincibility = true;
    public void SkillUseTeam(Skill skill) { if (skill.Master == BChar) SelfDestroy(); }
}

public sealed class B_Pachi_6_6_1 : Buff, IP_TurnEndButtonEnemy
{
    public void TurnEndButtonEnemy() => BChar.BuffAdd("B_Pachi_6_6", Usestate ?? BChar);
}

// === ALL 28 COMBINATION SKILLS & UTILITY SKILLS ===
public sealed class S_Infernal_0 : SkillExtended { public override void Init() => PlusPenetration = 100; }

public sealed class S_Pachi_E_7 : SkillExtended, IP_BattleStart_Ones
{
    public void BattleStart(BattleSystem bs)
    {
        if (bs.AllyTeam.SkillsDeck.Remove(MySkill)) bs.AllyTeam.SkillsDeck.Insert(0, MySkill);
    }

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (BChar.Battle == null) return;
        BChar.Battle.AllyTeam.Draw(1);
        var bv = BChar.GetOrCreateBattleValue<BV_Pachi_P>();
        for (int i = 0; i < 5; i++) bv.AddElementLevel(BChar.Battle, i, 1);
    }
}

public sealed class S_Pachi_LucyD : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        bs.AllyTeam.Draw(2);
        var elements = bs.AllyTeam.SkillsExcept
            .Where(s => P_PatchouliKnowledge.ElementIndexOf(s.MySkill.Key) is >= 0 and < 5)
            .GroupBy(s => s.MySkill.Key)
            .Select(g => g.First())
            .ToList();
        if (elements.Count > 0)
        {
            bs.RequestSkillChoice("大图书馆查阅 — 复制 1 张被放逐的基础元素加入手牌", elements, picked =>
            {
                if (picked != null) bs.AllyTeam.AddToHand(picked.CloneSkill(), isTemp: true);
            });
        }
    }
}

public sealed class SE_Pachi_C_0 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        var elements = bs.AllyTeam.SkillsExcept
            .Where(s => P_PatchouliKnowledge.ElementIndexOf(s.MySkill.Key) is >= 0 and < 5)
            .GroupBy(s => s.MySkill.Key)
            .Select(g => g.First())
            .ToList();
        if (elements.Count > 0)
        {
            bs.RequestSkillChoice("复制 1 张被放逐的基础元素", elements, picked =>
            {
                if (picked != null) bs.AllyTeam.AddToHand(picked.CloneSkill(), isTemp: true);
            });
        }
    }
}

public sealed class SE_Pachi_C_1 : SkillExtended
{
    public override bool CanSkillEnforce(Skill mainSkill) => mainSkill.AP >= 3;
    public override void Init() => APChange = -2;
}

public sealed class S_Pachi_Sk_0_0 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        int lv = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[0];
        foreach (var t in targets)
            for (int i = 0; i < lv; i++) t.BuffAdd("B_Pachi_0_0_1", BChar);
    }
}

public sealed class S_Pachi_Sk_0_1 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var lv = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel;
        foreach (var t in targets)
        {
            for (int i = 0; i < lv[0]; i++) { t.BuffAdd("B_Pachi_0_1", BChar); t.BuffAdd("B_Pachi_0_1_1", BChar); }
            for (int i = 0; i < lv[1]; i++) t.BuffAdd("B_Pachi_0_1_2", BChar);
        }
    }
}

public sealed class S_Pachi_Sk_0_2 : SkillExtended
{
    private int BonusHeal => (int)(BChar.GetStat.Reg * 0.1f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[2]);
    public override void FixedUpdate() => SkillBasePlus.TargetHealBase = BonusHeal;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetHealBase = BonusHeal;
        int lv0 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[0];
        foreach (var t in targets)
            for (int i = 0; i < lv0; i++) t.BuffAdd("B_Pachi_0_2", BChar);
    }
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Reg * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_0_3 : SkillExtended
{
    private int BonusDmg => (int)(BChar.GetStat.Atk * 0.1f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[3]);
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = BonusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetDamageBase = BonusDmg;
        int lv0 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[0];
        foreach (var t in targets)
            for (int i = 0; i < lv0; i++) t.BuffAdd("B_Pachi_0_0_1", BChar);
    }
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Atk * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_0_4 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var lv = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel;
        int barrier = Math.Max(1, (int)(BChar.GetStat.Def * (0.5f + lv[4] * 0.1f)));
        foreach (var t in targets)
        {
            t.AddBarrier(barrier, BChar, "B_Pachi_Barrier");
            for (int i = 0; i < lv[0]; i++) t.BuffAdd("B_Pachi_0_4", BChar);
        }
    }
    public override string DescExtended(string desc) => desc
        .Replace("&a", ((int)(BChar.GetStat.Def * 0.5f)).ToString())
        .Replace("&b", ((int)(BChar.GetStat.Def * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_0_5 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        BChar.Battle?.SpawnEnemy("E_Pachi_Infernal");
        BChar.Battle?.Log("🔥 帕秋莉召唤了「地狱火」！每回合灼烧全体敌人！");
    }
}

public sealed class S_Pachi_Sk_0_6 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var t = targets.FirstOrDefault();
        if (t == null) return;
        if (t.IsAlly)
        {
            foreach (var b in t.GetBuffs(GetBuffType.AllDebuff, onlyRemovable: true)) b.SelfDestroy();
        }
        else if (t is BattleEnemy enemy)
        {
            if (enemy.IsBoss)
            {
                enemy.BuffAdd("B_Common_Stun", BChar, plusTagPer: 999);
            }
            else
            {
                // Polymorph non-boss enemy into E_Pachi_Zhu
                enemy.Dead();
                BChar.Battle?.SpawnEnemy("E_Pachi_Zhu");
                BChar.Battle?.Log($"🐷 {enemy.Name} 被变形为猪！");
            }
        }
    }
}

public sealed class S_Pachi_Sk_1_1 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var main = targets.FirstOrDefault();
        if (main == null || BChar.Battle == null) return;
        foreach (var other in BChar.Battle.EnemyTeam.AliveChars.Where(e => e != main))
        {
            foreach (var dot in main.GetBuffs(GetBuffType.DOT))
                for (int i = 0; i < dot.StackNum; i++) other.BuffAdd(dot.BuffData.Key, dot.Usestate);
        }
        int lv1 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[1];
        foreach (var t in targets)
            for (int i = 0; i < lv1; i++) t.BuffAdd("B_Pachi_1_1", BChar);
    }
}

public sealed class S_Pachi_Sk_1_2 : SkillExtended
{
    private int BonusHeal => (int)(BChar.GetStat.Reg * 0.1f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[2]);
    public override void FixedUpdate() => SkillBasePlus.TargetHealBase = BonusHeal;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetHealBase = BonusHeal;
        if (targets.Count > 0 && targets[0].IsAlly && BChar.Battle != null && BChar.Battle.AllyTeam.AliveChars.Count > 1)
        {
            var alive = BChar.Battle.AllyTeam.AliveChars;
            int idx = alive.IndexOf(targets[0]);
            var next = alive[(idx + 1) % alive.Count];
            if (!targets.Contains(next)) targets.Add(next);
        }
        int lv1 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[1];
        foreach (var t in targets)
            for (int i = 0; i < lv1; i++) t.BuffAdd("B_Pachi_1_2", BChar);
    }
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Reg * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_1_3 : SkillExtended
{
    private int BonusDmg => (int)(BChar.GetStat.Atk * 0.1f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[3]);
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = BonusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetDamageBase = BonusDmg;
        if (BChar.Battle != null)
        {
            foreach (var e in BChar.Battle.EnemyTeam.AliveChars.ToList())
            {
                int dotSum = 0;
                foreach (var b in e.GetBuffs(GetBuffType.DOT))
                {
                    var tick = ModDatabase.Instance.GetSkillEffect(b.BuffData.TickKey);
                    if (tick != null)
                        dotSum += (int)(BattleMath.PerToNum((b.Usestate ?? BChar).GetStat.Atk, tick.DmgPer) + tick.DmgBase) * b.StackNum;
                }
                if (dotSum > 0) e.Damage(BChar, dotSum, cri: false, pain: true);
            }
        }
        int lv1 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[1];
        foreach (var t in targets)
            for (int i = 0; i < lv1; i++) t.BuffAdd("B_Pachi_1_1", BChar);
    }
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Atk * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_1_4 : SkillExtended
{
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Def * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_1_5 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => BChar.BuffAdd("B_Pachi_1_5", BChar);
}

public sealed class S_Pachi_Sk_1_6 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => BChar.BuffAdd("B_Pachi_1_6", BChar);
}

public sealed class S_Pachi_Sk_2_2 : SkillExtended
{
    private int BonusHeal => (int)(BChar.GetStat.Reg * 0.2f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[2]);
    public override void FixedUpdate() => SkillBasePlus.TargetHealBase = BonusHeal;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetHealBase = BonusHeal;
        foreach (var t in targets)
            if (t.GetStat.CantHeal) t.HP += (int)(BChar.GetStat.Reg * 1.3f) + BonusHeal;
    }
    public override string DescExtended(string desc) => desc
        .Replace("&a", ((int)(BChar.GetStat.Reg * 1.3f)).ToString())
        .Replace("&b", ((int)(BChar.GetStat.Reg * 0.2f)).ToString());
}

public sealed class S_Pachi_Sk_2_3 : SkillExtended
{
    private int PlusHeal => (int)(BChar.GetStat.Reg * (0.45f + 0.05f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[2]));
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = (int)(BChar.GetStat.Atk * 0.05f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[3]);

    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        HealLowestAlly(bs);
        if (skill.PlusHit) return;

        var lv = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel;
        int extra = (lv[2] >= 3 && lv[3] >= 3) ? 3 : 1;
        var main = targets.FirstOrDefault();
        for (int i = 0; i < extra; i++)
        {
            var alive = bs.EnemyTeam.AliveChars;
            if (alive.Count == 0) break;
            var hit = (main == null || main.IsDead) ? alive[bs.Rng.Next(alive.Count)] : main;
            bs.ForceAction(Skill.TempSkill("S_Pachi_Sk_2_3", BChar, BChar.MyTeam), hit, isFollowUp: true);
        }
    }

    private void HealLowestAlly(BattleSystem bs)
    {
        var lowest = bs.AllyTeam.AliveChars.OrderBy(a => a.HP).FirstOrDefault();
        lowest?.Heal(BChar, PlusHeal, cri: false);
    }

    public override string DescExtended(string desc) => desc
        .Replace("&a", ((int)(BChar.GetStat.Reg * 0.45f)).ToString())
        .Replace("&b", ((int)(BChar.GetStat.Atk * 0.05f)).ToString())
        .Replace("&c", ((int)(BChar.GetStat.Reg * 0.05f)).ToString());
}

public sealed class S_Pachi_Sk_2_4 : SkillExtended
{
    private int BonusHeal => (int)(BChar.GetStat.Reg * 0.1f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[2]);
    public override void FixedUpdate() => SkillBasePlus.TargetHealBase = BonusHeal;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetHealBase = BonusHeal;
        int lv4 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[4];
        foreach (var t in targets)
        {
            for (int i = 0; i < lv4; i++)
            {
                var debuffs = t.GetBuffs(GetBuffType.AllDebuff, onlyRemovable: true);
                if (debuffs.Count == 0) break;
                debuffs[0].SelfDestroy();
                t.AddBarrier(Math.Max(1, (int)(BChar.GetStat.Reg * 0.1f)), BChar, "B_Pachi_Barrier");
            }
        }
    }
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Reg * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_2_5 : SkillExtended, IP_SkillCastingStart, IP_SkillCastingQuit, IP_DamageTake
{
    private bool _casting;
    public void SkillCasting(CastingSkill castingSkill) => _casting = true;
    public void SkillCastingQuit(CastingSkill castingSkill) => _casting = false;

    public void DamageTake(BattleChar user, int dmg, bool cri, ref bool resist, bool noDef, bool noEffect, BattleChar target)
    {
        if (!_casting || !target.IsAlly || dmg <= 0) return;
        SkillBasePlus.TargetHealBase -= dmg;
        target.Heal(BChar, dmg, cri: false);
    }
}

public sealed class S_Pachi_Sk_3_3 : SkillExtended
{
    private int BonusDmg => (int)(BChar.GetStat.Atk * 0.2f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[3]);
    public override void Init() => PlusPenetration = 100;
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = BonusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => SkillBasePlus.TargetDamageBase = BonusDmg;
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Atk * 0.2f)).ToString());
}

public sealed class S_Pachi_Sk_3_4 : SkillExtended
{
    private int BonusDmg => (int)(BChar.GetStat.Atk * 0.1f * BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[3]);
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = BonusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => SkillBasePlus.TargetDamageBase = BonusDmg;

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        if (dmg >= 1)
        {
            int lv4 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[4];
            BChar.AddBarrier(Math.Max(1, (int)BattleMath.PerToNum(dmg, 15f + lv4 * 10f)), BChar, "B_Pachi_Barrier");
        }
    }
    public override string DescExtended(string desc) => desc.Replace("&a", ((int)(BChar.GetStat.Atk * 0.1f)).ToString());
}

public sealed class S_Pachi_Sk_3_5 : SkillExtended, IP_Kill, IP_DamageChange_sumoperation
{
    public void KillEffect(SkillParticle sp)
    {
        BChar.Battle?.AllyTeam.Draw(1);
        BChar.BuffAdd("B_Pachi_3_5", BChar);
    }

    public void DamageChange_sumoperation(Skill skill, BattleChar target, int damage, ref bool cri, bool view, ref int plusDamage)
    {
        int stacks = BChar.BuffReturn("B_Pachi_3_5")?.StackNum ?? 0;
        int multPer = (int)(Math.Pow(1.1, stacks) * 100.0) - 100;
        if (multPer > 0) plusDamage = (int)BattleMath.PerToNum(damage, multPer);
    }

    public override string DescExtended(string desc)
    {
        int stacks = BChar.BuffReturn("B_Pachi_3_5")?.StackNum ?? 0;
        double mult = Math.Pow(1.1, stacks);
        return desc.Replace("&a", stacks.ToString()).Replace("&b", mult.ToString("0.00")).Replace("&c", ((int)(BChar.GetStat.Atk * mult)).ToString());
    }
}

public sealed class S_Pachi_Sk_3_6 : SkillExtended { }

public sealed class S_Pachi_Sk_4_4 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        int lv4 = BChar.GetOrCreateBattleValue<BV_Pachi_P>().ElementLevel[4];
        foreach (var t in targets)
            for (int i = 0; i < lv4; i++) t.BuffAdd("B_Pachi_4_4", BChar);
    }
}

public sealed class S_Pachi_Sk_4_5 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => BChar.Battle?.AllyTeam.Draw(1);
}

public sealed class S_Pachi_Sk_4_6 : SkillExtended, IP_SkillUse_Team
{
    private int _useNum;
    public override void FixedUpdate() => APChange = -_useNum;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => _useNum = 0;
    public void SkillUseTeam(Skill skill) => _useNum++;
}

public sealed class S_Pachi_Sk_5_5 : SkillExtended
{
    private int ShotNum => BChar.GetOrCreateBattleValue<BV_Pachi_P>().PatchouliCastCount;

    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        if (skill.PlusHit || BChar.Battle == null) return;
        int shots = ShotNum;
        for (int i = 0; i < shots; i++)
        {
            var alive = BChar.Battle.EnemyTeam.AliveChars;
            if (alive.Count == 0) break;
            var randEnemy = alive[BChar.Battle.Rng.Next(alive.Count)];
            BChar.Battle.ForceAction(Skill.TempSkill("S_Pachi_Sk_5_5", BChar, BChar.MyTeam), randEnemy, isFollowUp: true);
        }
    }

    public override string DescExtended(string desc) => desc.Replace("&a", ShotNum.ToString());
}

public sealed class S_Pachi_Sk_5_6 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var bv = BChar.GetOrCreateBattleValue<BV_Pachi_P>();
        for (int i = 0; i < 7; i++)
        {
            bv.SunUsed[i] = false;
            bv.MoonUsed[i] = false;
        }
        bv.SunUsed[6] = true;
        bv.MoonUsed[5] = true;

        var exiled = bs.AllyTeam.SkillsExcept.Where(s => !s.MySkill.Key.Equals("S_Pachi_Sk_5_6", StringComparison.OrdinalIgnoreCase)).ToList();
        if (exiled.Count > 0)
        {
            bs.RequestSkillChoice("贤者之石 — 从放逐区取回 1 张技能", exiled, picked =>
            {
                if (picked != null)
                {
                    bs.AllyTeam.SkillsExcept.Remove(picked);
                    bs.AllyTeam.AddToHand(picked, isTemp: false);
                }
            });
        }
    }
}
