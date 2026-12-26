using FeiyapCArk.Core.Battle;

namespace FeiyapCArk.Core.Content;

public static class RemiliaContentRegistrar
{
    private static bool _registered;

    public static void RegisterAll()
    {
        if (_registered) return;
        _registered = true;

        ContentRegistry.RegisterPassive("RemiliaScarlet.P_RemiliaScarlet", () => new P_RemiliaScarlet());
        ContentRegistry.RegisterEquip("RemiliaScarlet.Remilia_Parasol", () => new Remilia_Parasol());

        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_0", () => new B_RemiliaScarlet_0());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_2", () => new B_RemiliaScarlet_2());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_3", () => new B_RemiliaScarlet_3());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_3_0", () => new B_RemiliaScarlet_3_0());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_4", () => new B_RemiliaScarlet_4());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_4_0", () => new B_RemiliaScarlet_4_0());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_5", () => new B_RemiliaScarlet_5());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_6", () => new B_RemiliaScarlet_6());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_7", () => new B_RemiliaScarlet_7());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_8", () => new B_RemiliaScarlet_8());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_LucyD", () => new B_RemiliaScarlet_LucyD());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_P", () => new B_RemiliaScarlet_P());
        ContentRegistry.RegisterBuff("RemiliaScarlet.B_RemiliaScarlet_Rare10", () => new B_RemiliaScarlet_Rare10());

        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_0", () => new S_RemiliaScarlet_0());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_1", () => new S_RemiliaScarlet_1());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_2", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_3", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_4", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_5", () => new S_RemiliaScarlet_5());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_6", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_7", () => new S_RemiliaScarlet_7());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_8", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_9", () => new SkillExtended());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_10Rare", () => new S_RemiliaScarlet_10Rare());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_11Rare", () => new S_RemiliaScarlet_11Rare());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.S_RemiliaScarlet_12Rare", () => new S_RemiliaScarlet_12Rare());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.SkillEn_Remilia_0", () => new SkillEn_Remilia_0());
        ContentRegistry.RegisterSkillExtended("RemiliaScarlet.SkillEn_Remilia_1", () => new SkillEn_Remilia_1());
    }
}

public sealed class P_RemiliaScarlet : PassiveChar, IP_BattleStart_Ones, IP_SomeOneDead
{
    private int _hpGained;

    public void BattleStart(BattleSystem bs)
    {
        foreach (var ally in bs.AllyList)
            ally.BuffAdd("B_RemiliaScarlet_P", BChar, hide: true);
    }

    public void SomeOneDead(BattleChar deadChar)
    {
        if (BChar is BattleAlly ally && _hpGained < ally.Level * 5)
        {
            BChar.PlusMaxHPBonus += 1;
            _hpGained++;
            BChar.Battle?.Log($"{BChar.Name} 被动「七重奏」触发：最大体力 +1（已获得 {_hpGained}/{ally.Level * 5}）。");
        }
    }
}

public sealed class Remilia_Parasol : EquipBase, IP_BuffAddAfter
{
    public override void Init()
    {
        PlusPerStat.MaxHP = 30;
        PlusStat.HitDebuff = 10f;
        PlusStat.HitDot = 30f;
    }

    public void BuffaddedAfter(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff, StackBuff stackBuff)
    {
        if (buffUser == BChar && !buffTaker.IsAlly && addedBuff.BuffData.Debuff &&
            (addedBuff.BuffData.BuffTag.Equals("Debuff", StringComparison.OrdinalIgnoreCase) ||
             addedBuff.BuffData.BuffTag.Equals("DOT", StringComparison.OrdinalIgnoreCase)))
        {
            BChar.Heal(BChar, BattleMath.PerToNum(BChar.MaxHP, 10f), cri: false);
        }
    }
}

public sealed class B_RemiliaScarlet_P : Buff
{
    public override void Init()
    {
        PlusStat.Cri = 10f;
        PlusStat.Dod = 10f;
        PlusStat.Hit = 10f;
        PlusStat.ResCC = 10f;
        PlusStat.ResDot = 10f;
        PlusStat.ResDebuff = 10f;
    }
}

public sealed class B_RemiliaScarlet_0 : Buff
{
    protected override void OnTickDamage(BattleChar source, int dealtDamage)
    {
        if (dealtDamage > 0 && source != null && !source.IsDead)
            source.Heal(source, Math.Max(1, dealtDamage * 0.25f), cri: true, force: true);
    }

    public override string DescExtended() =>
        BuffData.Description.Replace("&user", Usestate?.Name ?? "蕾米莉亚");
}

public sealed class B_RemiliaScarlet_2 : Buff, IP_DamageTakeChange
{
    public override void Init()
    {
        PlusStat.DmgTaken = 5f;
    }

    public int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect)
    {
        // Amplifies pain/DoT tick damage by +33%
        if (pain && hit == BChar)
            return (int)MathF.Round(dmg * 1.33f);
        return dmg;
    }
}

public sealed class B_RemiliaScarlet_3 : Buff, IP_DamageTakeChange
{
    public int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect)
    {
        if (pain && hit == BChar && Usestate != null && BChar.Battle != null)
        {
            int criStat = (int)MathF.Round(Usestate.GetStat.Cri);
            int roll = BChar.Battle.Rng.Next(1, 101);
            if (roll <= Math.Max(0, criStat))
                return dmg * 150 / 100;
        }
        return dmg;
    }

    public override string DescExtended() =>
        BuffData.Description
            .Replace("&user", Usestate?.Name ?? "蕾米莉亚")
            .Replace("&a", ((int)MathF.Round(Usestate?.GetStat.Cri ?? 0)).ToString());
}

public sealed class B_RemiliaScarlet_3_0 : Buff
{
    public override void FixedUpdate()
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        int dotCount = bs.AllyList.Sum(a => a.GetBuffs(GetBuffType.DOT, true).Count) +
                       bs.EnemyList.Sum(e => e.GetBuffs(GetBuffType.DOT, true).Count);
        PlusStat.Cri = 5 * dotCount;
        PlusStat.HealTaken = 5 * dotCount;
    }
}

public sealed class B_RemiliaScarlet_4 : Buff, IP_Hit
{
    public override void Init() => BuffStat();

    public override void BuffStat()
    {
        PlusStat.AggroPer = 10;
        PlusStat.Def = 5f;
    }

    public void Hit(SkillParticle sp, int dmg, bool cri)
    {
        if (dmg >= 1 && !sp.UseStatus.IsAlly)
        {
            sp.UseStatus.BuffAdd("B_RemiliaScarlet_0", BChar);
            SelfStackDestroy();
        }
    }
}

public sealed class B_RemiliaScarlet_4_0 : Buff
{
    public override void Init() => PlusStat.MaxHP = 5;
}

public sealed class B_RemiliaScarlet_5 : Buff
{
    public override void BuffStat()
    {
        PlusStat.DmgTaken = -50f;
        PlusStat.ResDot = 300f;
        PlusStat.ResCC = 300f;
        PlusStat.ResDebuff = 300f;
        PlusStat.DeadImmune = 50;
    }
}

public sealed class B_RemiliaScarlet_6 : B_Taunt, IP_SkillUse_User
{
    public override void Init()
    {
        base.Init();
        PlusStat.Weak = true;
    }

    public void SkillUse(Skill skill, List<BattleChar> targets)
    {
        if (targets.Count > 0 && targets[0].IsAlly != BChar.IsAlly && Usestate != null && !Usestate.IsDead)
        {
            targets.Clear();
            targets.Add(Usestate);
        }
    }
}

public sealed class B_RemiliaScarlet_7 : Buff
{
    public override void Init()
    {
        PlusStat.Strength = true;
        PlusStat.MaxHP = 5;
        BuffStat();
    }

    public override void BuffStat()
    {
        PlusStat.Atk = 1f + (Usestate?.MaxHP ?? BChar.MaxHP) * 0.05f;
    }

    public override string DescExtended() =>
        BuffData.Description
            .Replace("&user", Usestate?.Name ?? "蕾米莉亚")
            .Replace("&a", ((int)(1f + (Usestate?.MaxHP ?? 20) * 0.05f)).ToString());
}

public sealed class B_RemiliaScarlet_8 : Buff, IP_DamageChange
{
    public int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view)
    {
        if (!view && damage > 0 && !target.IsAlly)
        {
            int painPart = (int)(damage * 0.5f + (Usestate?.MaxHP ?? BChar.MaxHP) * 0.25f);
            target.Damage(BChar, painPart, cri, pain: true);
            return damage * 50 / 100;
        }
        return damage;
    }

    public override string DescExtended() =>
        BuffData.Description
            .Replace("&user", Usestate?.Name ?? "蕾米莉亚")
            .Replace("&a", ((int)((Usestate?.MaxHP ?? 20) * 0.25f)).ToString());
}

public sealed class B_RemiliaScarlet_LucyD : Buff, IP_DealDamage
{
    private int _drawCount;

    public void DealDamage(BattleChar target, int dmg, bool cri, bool pain)
    {
        if (dmg < 1) return;
        BChar.Heal(BChar, (int)(dmg * 0.25f), cri: false);
        if (_drawCount < 4)
        {
            BattleSystem.Instance?.AllyTeam.Draw(1);
            _drawCount++;
        }
    }
}

public sealed class B_RemiliaScarlet_Rare10 : Buff, IP_SkillUseHand_Team
{
    private bool _repeating;

    public override void Init()
    {
        PlusStat.DmgTaken = -20f;
        PlusStat.HitCC = 100f;
        PlusStat.HitDebuff = 100f;
        PlusStat.HitDot = 100f;
    }

    public void SKillUseHand_Team(Skill skill)
    {
        if (_repeating) return;
        if (skill.IsDamage && skill.Master == BChar && BattleSystem.Instance != null)
        {
            _repeating = true;
            try
            {
                var bs = BattleSystem.Instance;
                var randTarget = bs.EnemyTeam.AliveChars.Count > 0
                    ? bs.EnemyTeam.AliveChars[bs.Rng.Next(bs.EnemyTeam.AliveChars.Count)]
                    : null;
                if (randTarget != null)
                {
                    bs.Log($"{BChar.Name} 「红魔之主」触发：追加释放「{skill.Name}」！");
                    bs.ForceAction(skill.CloneSkill(), randTarget, isFollowUp: true);
                }
            }
            finally { _repeating = false; }
        }
    }
}

public sealed class S_RemiliaScarlet_0 : SkillExtended { }

public sealed class S_RemiliaScarlet_1 : SkillExtended
{
    private int PlusDmg => (int)(BChar.MaxHP * 0.25f);

    public override void Init() => SkillBasePlus.TargetDamageBase = PlusDmg;
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = PlusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => SkillBasePlus.TargetDamageBase = PlusDmg;

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        if (dmg > 0)
            BChar.Heal(BChar, dmg, cri: false, force: true);
    }

    public override string DescExtended(string desc) => desc.Replace("&a", PlusDmg.ToString());
}

public sealed class S_RemiliaScarlet_5 : SkillExtended, IP_SkillCastingStart, IP_SkillCastingQuit
{
    private int PlusDmg => BChar.MaxHP;

    public override void Init() => SkillBasePlus.TargetDamageBase = PlusDmg;
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = PlusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => SkillBasePlus.TargetDamageBase = PlusDmg;

    public void SkillCasting(CastingSkill castingSkill)
    {
        if (BattleSystem.Instance == null) return;
        foreach (var ally in BattleSystem.Instance.AllyList)
            ally.BuffAdd("B_RemiliaScarlet_5", BChar, hide: true);
    }

    public void SkillCastingQuit(CastingSkill castingSkill)
    {
        if (BattleSystem.Instance == null) return;
        foreach (var ally in BattleSystem.Instance.AllyList)
            ally.BuffReturn("B_RemiliaScarlet_5")?.SelfDestroy();
    }

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        if (dmg > 0)
            BChar.Heal(BChar, (int)(dmg * 0.5f), cri: false, force: true);
    }

    public override string DescExtended(string desc) => desc.Replace("&a", PlusDmg.ToString());
}

public sealed class S_RemiliaScarlet_7 : SkillExtended
{
    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        if (dmg > 0)
            BChar.Heal(BChar, (int)(dmg * 2.5f), cri: false, force: true);
    }
}

public sealed class S_RemiliaScarlet_10Rare : SkillExtended, IP_BattleStart_Ones
{
    public void BattleStart(BattleSystem bs)
    {
        if (bs.AllyTeam.SkillsDeck.Remove(MySkill))
            bs.AllyTeam.SkillsDeck.Insert(0, MySkill);
    }
}

public sealed class S_RemiliaScarlet_11Rare : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (BattleSystem.Instance == null) return;
        BattleSystem.Instance.AllyTeam.WaitCount += 10;
        BattleSystem.Instance.AllyTeam.Draw(2);
    }
}

public sealed class S_RemiliaScarlet_12Rare : SkillExtended, IP_Kill
{
    private int PlusDmg => (int)(BChar.MaxHP * 0.6f);

    public override void Init() => SkillBasePlus.TargetDamageBase = PlusDmg;
    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = PlusDmg;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) => SkillBasePlus.TargetDamageBase = PlusDmg;

    public void KillEffect(SkillParticle sp)
    {
        var bs = BattleSystem.Instance;
        if (bs != null && bs.TurnNum < bs.FogTurn)
        {
            BChar.PlusMaxHPBonus += 2;
            bs.AllyTeam.AP += 2;
        }
    }

    public override string DescExtended(string desc) => desc.Replace("&a", PlusDmg.ToString());
}

public sealed class SkillEn_Remilia_0 : SkillExtended
{
    public override bool CanSkillEnforce(Skill mainSkill) => mainSkill.IsDamage;

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        if (dmg > 0) BChar.Heal(BChar, (int)(dmg * 0.25f), cri: false, force: true);
    }
}

public sealed class SkillEn_Remilia_1 : SkillExtended, IP_Kill
{
    public void KillEffect(SkillParticle sp)
    {
        var bs = BattleSystem.Instance;
        if (bs != null && bs.TurnNum < bs.FogTurn)
        {
            BChar.PlusMaxHPBonus += 1;
            bs.AllyTeam.AP += 2;
        }
    }
}
