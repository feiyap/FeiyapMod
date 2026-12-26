using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Content;

public static class TenkiHelper
{
    public static readonly string[] TenkiBuffKeys =
    {
        "B_Tenki_1", "B_Tenki_2", "B_Tenki_3", "B_Tenki_4", "B_Tenki_5",
        "B_Tenki_6", "B_Tenki_7", "B_Tenki_8", "B_Tenki_9", "B_Tenki_10",
        "B_Tenki_11", "B_Tenki_12", "B_Tenki_13", "B_Tenki_14", "B_Tenki_15",
        "B_Tenki_16", "B_Tenki_17", "B_Tenki_18", "B_Tenki_19", "B_Tenki_20"
    };

    public static readonly string[] TenkiSkillKeys =
    {
        "S_Tenki_1", "S_Tenki_2", "S_Tenki_3", "S_Tenki_4", "S_Tenki_5",
        "S_Tenki_6", "S_Tenki_7", "S_Tenki_8", "S_Tenki_9", "S_Tenki_10",
        "S_Tenki_11", "S_Tenki_12", "S_Tenki_13", "S_Tenki_14", "S_Tenki_15",
        "S_Tenki_16", "S_Tenki_17", "S_Tenki_18", "S_Tenki_19", "S_Tenki_20"
    };

    public static void RegisterAllWeatherBuffs()
    {
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_1", () => new B_Tenki_1());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_2", () => new B_Tenki_2());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_3", () => new B_Tenki_3());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_4", () => new B_Tenki_4());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_5", () => new B_Tenki_5());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_6", () => new B_Tenki_6());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_7", () => new B_Tenki_7());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_8", () => new B_Tenki_8());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_9", () => new B_Tenki_9());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_10", () => new B_Tenki_10());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_11", () => new B_Tenki_11());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_12", () => new B_Tenki_12());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_13", () => new B_Tenki_13());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_14", () => new B_Tenki_14());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_15", () => new B_Tenki_15());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_16", () => new B_Tenki_16());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_17", () => new B_Tenki_17());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_18", () => new B_Tenki_18());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_19", () => new B_Tenki_19());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenki_20", () => new B_Tenki_20());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.SE_Tenki_3", () => new SE_Tenki_3());
    }

    public static int CountTenki(BattleChar ch) =>
        TenkiBuffKeys.Count(k => ch.BuffFind(k));

    public static bool HasAnyTenki(BattleChar ch) =>
        TenkiBuffKeys.Any(k => ch.BuffFind(k));

    public static string? PopFirstTenki(BattleChar ch)
    {
        foreach (string k in TenkiBuffKeys)
        {
            if (ch.BuffFind(k))
            {
                ch.BuffReturn(k)?.SelfDestroy();
                return k;
            }
        }
        return null;
    }

    public static int AddRandomTenki(BattleChar target, BattleChar source, int count, int remainTime = -1)
    {
        int added = 0;
        var rng = target.Battle?.Rng ?? new Random();
        for (int i = 0; i < count; i++)
        {
            var missing = TenkiBuffKeys.Where(k => !target.BuffFind(k)).ToList();
            if (missing.Count == 0) break;
            string picked = missing[rng.Next(missing.Count)];
            target.BuffAdd(picked, source, remainTime: remainTime);
            added++;
        }
        return added;
    }
}

public sealed class B_Tenki_1 : Buff { public override void Init() => PlusPerStat.Damage = 10; }
public sealed class B_Tenki_2 : Buff { public override void Init() => PlusStat.Cri = 20f; }

public sealed class B_Tenki_3 : Buff
{
    public override void FixedUpdate()
    {
        var bs = BattleSystem.Instance;
        if (bs == null || !BChar.IsAlly || bs.AllyTeam.Skills.Count == 0) return;
        EnsureExt(bs.AllyTeam.Skills[0]);
        EnsureExt(bs.AllyTeam.Skills[^1]);
    }

    private static void EnsureExt(Skill sk)
    {
        if (sk.ExtendedFind<SE_Tenki_3>() == null)
            sk.ExtendedAdd(new SE_Tenki_3());
    }
}

public sealed class SE_Tenki_3 : SkillExtended
{
    public override void Init()
    {
        NoClone = true;
        if (MySkill.IsDamage) SkillBasePlus.TargetDamageBase = 6;
        else if (MySkill.IsHeal) SkillBasePlus.TargetHealBase = 6;
    }
}

public sealed class B_Tenki_4 : Buff, IP_SkillUseHand_Team
{
    private int _count;
    public void SKillUseHand_Team(Skill skill)
    {
        _count++;
        PlusPerStat.Damage = _count;
        PlusStat.Hit = _count;
        PlusStat.Cri = _count;
    }
}

public sealed class B_Tenki_5 : Buff { public override void Init() => PlusStat.HealTaken = 33f; }
public sealed class B_Tenki_6 : Buff { public override void Init() => PlusStat.Dod = 15f; }

public sealed class B_Tenki_7 : Buff, IP_DealDamage
{
    public void DealDamage(BattleChar target, int dmg, bool cri, bool pain)
    {
        if (dmg >= 1) BChar.Heal(BChar, (int)(dmg * 0.1f), cri: false);
    }
}

public sealed class B_Tenki_8 : Buff { public override void Init() => PlusStat.MaxHP = 5; }

public sealed class B_Tenki_9 : Buff
{
    public override void FixedUpdate()
    {
        if (BChar is BattleAlly ally && ally.BasicSkill != null)
            ally.BasicSkill.NotCount = true;
    }
}

public sealed class B_Tenki_10 : Buff
{
    public override void FixedUpdate()
    {
        var bs = BattleSystem.Instance;
        if (bs == null || !BChar.IsAlly) return;
        foreach (var sk in bs.AllyTeam.Skills)
        {
            if (sk.Master == BChar && sk.MySkill.Rare)
                sk.APChangeExtra = Math.Min(sk.APChangeExtra, -1);
        }
    }
}

public sealed class B_Tenki_11 : Buff { public override void Init() => PlusStat.PlusCriDmg = 50f; }

public sealed class B_Tenki_12 : Buff, IP_DamageChange
{
    public int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view)
    {
        if (!target.IsAlly && skill.PlusHit)
            return damage * 133 / 100;
        return damage;
    }
}

public sealed class B_Tenki_13 : Buff { public override void Init() => PlusStat.IgnoreTaunt = true; }

public sealed class B_Tenki_14 : Buff
{
    public override void Init()
    {
        PlusPerStat.Damage = 30;
        PlusStat.DmgTaken = 50f;
    }
}

public sealed class B_Tenki_15 : Buff, IP_SkillUseHand_Team
{
    private int _currentIdx;

    public void SKillUseHand_Team(Skill skill)
    {
        var rng = BChar.Battle?.Rng ?? new Random();
        int roll = rng.Next(1, 21);
        _currentIdx = roll - 1;
        switch (roll)
        {
            case 1: PlusPerStat.Damage += 10; break;
            case 2: PlusStat.Cri += 20f; break;
            case 5: PlusStat.HealTaken += 33f; break;
            case 6: PlusStat.Dod += 15f; break;
            case 8: PlusStat.MaxHP += 5; break;
            case 11: PlusStat.PlusCriDmg += 50f; break;
            case 13: PlusStat.IgnoreTaunt = true; break;
            case 14: PlusPerStat.Damage += 30; PlusStat.DmgTaken += 50f; break;
            case 17: PlusStat.Def += 15f; break;
            case 18: PlusStat.Dod += 10f; PlusStat.Cri += 10f; break;
            case 19: PlusStat.HitCC += 50f; PlusStat.HitDebuff += 50f; PlusStat.HitDot += 50f; break;
            case 20: PlusStat.Strength = true; break;
        }
    }

    public override string DescExtended()
    {
        string key = TenkiHelper.TenkiBuffKeys[Math.Clamp(_currentIdx, 0, 19)];
        string nm = ModDatabase.Instance.GetBuff(key)?.Name ?? key;
        return BuffData.Description.Replace("&a", nm);
    }
}

public sealed class B_Tenki_16 : Buff, IP_TurnEnd
{
    public void TurnEnd() => BChar.Heal(BChar, 10f, cri: false);
}

public sealed class B_Tenki_17 : Buff { public override void Init() => PlusStat.Def = 15f; }

public sealed class B_Tenki_18 : Buff
{
    public override void Init()
    {
        PlusStat.Dod = 10f;
        PlusStat.Cri = 10f;
    }
}

public sealed class B_Tenki_19 : Buff
{
    public override void Init()
    {
        PlusStat.HitCC = 50f;
        PlusStat.HitDebuff = 50f;
        PlusStat.HitDot = 50f;
    }
}

public sealed class B_Tenki_20 : Buff { public override void Init() => PlusStat.Strength = true; }
