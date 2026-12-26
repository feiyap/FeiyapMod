using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Content;

public static class ReimuContentRegistrar
{
    private static bool _registered;

    public static void RegisterAll()
    {
        if (_registered) return;
        _registered = true;

        ContentRegistry.RegisterPassive("HakureiReimu.P_HakureiReimu", () => new P_HakureiReimu());
        ContentRegistry.RegisterEquip("HakureiReimu.E_HakureiReimu_F_0", () => new E_HakureiReimu_F_0());
        ContentRegistry.RegisterEquip("HakureiReimu.E_HakureiReimu_F_1", () => new E_HakureiReimu_F_1());
        ContentRegistry.RegisterEquip("HakureiReimu.E_HakureiReimu_F_2", () => new E_HakureiReimu_F_2());
        ContentRegistry.RegisterRelic("HakureiReimu.R_HakureiReimu_F_0", () => new R_HakureiReimu_F_0());

        // Buffs
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_0", () => new B_HakureiReimu_F_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_0_2", () => new B_HakureiReimu_F_0_2());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_1", () => new B_HakureiReimu_F_1());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_2", () => new B_HakureiReimu_F_2());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_3", () => new B_HakureiReimu_F_3());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_4", () => new B_HakureiReimu_F_4());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_5", () => new B_HakureiReimu_F_5());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_6", () => new B_HakureiReimu_F_6());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_7", () => new B_Common_Stun());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_8", () => new B_HakureiReimu_F_8());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_10Rare", () => new B_HakureiReimu_F_10Rare());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_11Rare", () => new Buff());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_11Rare_0", () => new B_HakureiReimu_F_11Rare_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_C_0", () => new B_HakureiReimu_F_C_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_E_0", () => new B_HakureiReimu_F_E_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_E_1_0", () => new B_HakureiReimu_F_E_1_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_E_1_1", () => new B_HakureiReimu_F_E_1_1());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_E_1_2", () => new B_HakureiReimu_F_E_1_2());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_E_1_3", () => new B_HakureiReimu_F_E_1_3());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_E_2", () => new B_HakureiReimu_F_E_2());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_LucyD_0", () => new B_HakureiReimu_F_LucyD_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_LucyD_1", () => new B_HakureiReimu_F_LucyD_1());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_LucyD_3", () => new B_HakureiReimu_F_LucyD_3());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_P", () => new B_HakureiReimu_F_P());
        ContentRegistry.RegisterBuff("HakureiReimu.B_HakureiReimu_F_P_1", () => new B_HakureiReimu_F_P_1());

        // Musoutensei buffs
        ContentRegistry.RegisterBuff("HakureiReimu.B_Musoutensei_Cirno_0", () => new B_Musoutensei_Cirno_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_Musoutensei_Flandre_0", () => new B_Musoutensei_Flandre_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_Musoutensei_Lilywhite_0", () => new B_Musoutensei_Lilywhite_0());
        ContentRegistry.RegisterBuff("HakureiReimu.B_Musoutensei_Daiyousei_1", () => new B_Musoutensei_Daiyousei_1());

        // Skills & Variants
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_0", () => new S_HakureiReimu_F_0());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_0_1", () => new S_HakureiReimu_F_0_Lv(10));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_0_2", () => new S_HakureiReimu_F_0_Lv(20));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_0_3", () => new S_HakureiReimu_F_0_Lv(30));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_0_4", () => new S_HakureiReimu_F_0_Lv(40));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_0_5", () => new S_HakureiReimu_F_0_Lv(50));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_1", () => new S_HakureiReimu_F_1(25));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_1_2", () => new S_HakureiReimu_F_1(30));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_1_5", () => new S_HakureiReimu_F_1(35));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_2", () => new S_HakureiReimu_F_2());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_2_3", () => new S_HakureiReimu_F_2());

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_3", () => new S_HakureiReimu_F_3(false));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_3_2", () => new S_HakureiReimu_F_3(true));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_4", () => new S_HakureiReimu_F_4(false));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_4_3", () => new S_HakureiReimu_F_4(false));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_4_5", () => new S_HakureiReimu_F_4(true));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_5", () => new S_HakureiReimu_F_5(0));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_5_2", () => new S_HakureiReimu_F_5(1));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_5_5", () => new S_HakureiReimu_F_5(2));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_6", () => new S_HakureiReimu_F_6("S_HakureiReimu_F_6"));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_6_4", () => new S_HakureiReimu_F_6("S_HakureiReimu_F_6_4"));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_7", () => new S_HakureiReimu_F_7(false));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_7_3", () => new S_HakureiReimu_F_7(true));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_8", () => new S_HakureiReimu_F_8(false));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_8_3", () => new S_HakureiReimu_F_8(true));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_9", () => new S_HakureiReimu_F_9(false));
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_9_5", () => new S_HakureiReimu_F_9(true));

        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_10Rare", () => new S_HakureiReimu_F_10Rare());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_11Rare", () => new S_HakureiReimu_F_11Rare());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_HakureiReimu_F_LucyD", () => new S_HakureiReimu_F_LucyD());

        // Musoutensei fusion skills
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_Musoutensei_Remilia", () => new S_Musoutensei_Remilia());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_Musoutensei_Alice", () => new S_Musoutensei_Alice());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_Musoutensei_Eirin", () => new S_Musoutensei_Eirin());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_Musoutensei_Kaguya", () => new S_Musoutensei_Kaguya());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_Musoutensei_Satsuki", () => new S_Musoutensei_Satsuki());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.S_Musoutensei_Utuho", () => new S_Musoutensei_Utuho());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.SE_Musoutensei_Satsuki_0", () => new SE_Musoutensei_Satsuki_0());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.SE_HakureiReimu_C_0", () => new SE_HakureiReimu_C_0());
        ContentRegistry.RegisterSkillExtended("HakureiReimu.SE_HakureiReimu_C_1", () => new SE_HakureiReimu_C_1());
    }
}

public sealed class P_HakureiReimu : PassiveChar, IP_PlayerTurn, IP_SkillUseHand_Team
{
    private string _lastSkillKey = "";

    public void Turn()
    {
        BChar.BuffAdd("B_HakureiReimu_F_P_1", BChar);
    }

    public void SKillUseHand_Team(Skill skill)
    {
        if (skill.Master != BChar || skill.FreeUse) return;
        string key = skill.MySkill.Key;
        if (string.IsNullOrEmpty(_lastSkillKey) || !key.Equals(_lastSkillKey, StringComparison.OrdinalIgnoreCase))
        {
            BChar.BuffAdd("B_HakureiReimu_F_P", BChar);
            int lv = BChar.BuffReturn("B_HakureiReimu_F_P")?.StackNum ?? 0;
            BChar.Battle?.Log($"{BChar.Name} 符卡等级提升至 Lv.{lv}！");
        }
        else if (BChar.BuffFind("B_HakureiReimu_F_P") && !BChar.BuffFind("B_HakureiReimu_F_11Rare_0"))
        {
            BChar.BuffReturn("B_HakureiReimu_F_P")?.SelfDestroy();
            BChar.Battle?.Log($"{BChar.Name} 连续使用了同名技能，符卡等级归零！");
        }
        _lastSkillKey = key;
    }
}

public sealed class E_HakureiReimu_F_0 : EquipBase, IP_BattleStart_Ones
{
    public override void Init() => PlusStat.Cri = 10f;
    public void BattleStart(BattleSystem bs) => BChar.BuffAdd("B_HakureiReimu_F_E_0", BChar);
}

public sealed class E_HakureiReimu_F_1 : EquipBase, IP_SkillUse_Target, IP_PlayerTurn
{
    private int _usedThisTurn;

    public override void Init()
    {
        PlusPerStat.Damage = 10;
        PlusStat.Cri = 5f;
        PlusStat.Dod = -7f;
    }

    public void Turn() => _usedThisTurn = 0;

    public void AttackEffect(BattleChar hit, SkillParticle sp, int dmg, bool cri)
    {
        if (dmg < 1 || _usedThisTurn > 0 || BChar.Battle == null) return;
        _usedThisTurn++;
        string[] keys = { "B_HakureiReimu_F_E_1_0", "B_HakureiReimu_F_E_1_1", "B_HakureiReimu_F_E_1_2", "B_HakureiReimu_F_E_1_3" };
        hit.BuffAdd(keys[BChar.Battle.Rng.Next(keys.Length)], BChar);
    }
}

public sealed class E_HakureiReimu_F_2 : EquipBase, IP_PlayerTurn, IP_Kill
{
    public override void Init()
    {
        PlusPerStat.Damage = 15;
        PlusStat.Hit = 10f;
    }

    public void Turn()
    {
        BChar.BuffAdd("B_HakureiReimu_F_E_2", BChar);
        BChar.BuffAdd("B_HakureiReimu_F_E_2", BChar);
    }

    public void KillEffect(SkillParticle sp)
    {
        if (sp.UseStatus == BChar)
        {
            BChar.BuffAdd("B_HakureiReimu_F_E_2", BChar);
            BChar.BuffAdd("B_HakureiReimu_F_E_2", BChar);
        }
    }
}

public sealed class R_HakureiReimu_F_0 : RelicBase, IP_BattleStart_Ones
{
    public void BattleStart(BattleSystem bs)
    {
        foreach (var ally in bs.AllyList)
        {
            for (int i = 0; i < 3; i++)
                ally.BuffAdd("B_HakureiReimu_F_P_1", ally);
        }
    }
}

// === REIMU BUFFS ===
public sealed class B_HakureiReimu_F_P : Buff
{
    public override void Init() => FixedUpdate();

    public override void FixedUpdate()
    {
        if (BChar.BuffFind("B_HakureiReimu_F_11Rare"))
        {
            PlusStat.Hit = 0f;
            PlusStat.Dod = 0f;
            PlusPerStat.Damage = 4;
            PlusStat.Def = 4f;
        }
        else
        {
            PlusStat.Hit = 2f;
            PlusStat.Dod = 2f;
            PlusPerStat.Damage = 0;
            PlusStat.Def = 0f;
        }
    }
}

public sealed class B_HakureiReimu_F_P_1 : Buff, IP_Hit
{
    public override void Init() => PlusStat.DmgTaken = -25f;

    public void Hit(SkillParticle sp, int dmg, bool cri)
    {
        if (dmg > 0) SelfDestroy();
    }
}

public sealed class B_HakureiReimu_F_0 : Buff, IP_PlayerTurn
{
    public void Turn()
    {
        BattleSystem.Instance?.AllyTeam.Draw(1);
        SelfDestroy();
    }
}

public sealed class B_HakureiReimu_F_0_2 : Buff, IP_PlayerTurn
{
    public void Turn()
    {
        BattleSystem.Instance?.AllyTeam.CharacterDraw(BChar);
        SelfDestroy();
    }
}

public sealed class B_HakureiReimu_F_1 : Buff, IP_DamageChange
{
    public int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view) =>
        skill.AP >= 2 ? (int)(damage * 1.15) : damage;
}

public sealed class B_HakureiReimu_F_2 : Buff, IP_DamageChange, IP_SkillUse_User
{
    public override void Init() => PlusStat.Penetration = 100f;

    public int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view) =>
        skill.IsDamage ? (int)(damage * 1.5f) : damage;

    public void SkillUse(Skill skill, List<BattleChar> targets)
    {
        if (skill.IsDamage) SelfDestroy();
    }
}

public sealed class B_HakureiReimu_F_3 : Buff { public override void Init() => PlusPerStat.Damage = 7; }
public sealed class B_HakureiReimu_F_4 : Buff { public override void Init() => PlusStat.Cri = 50f; }

public sealed class B_HakureiReimu_F_5 : Buff
{
    public override void Init()
    {
        PlusPerStat.Damage = -5;
        PlusStat.Def = -5f;
        PlusStat.Hit = -5f;
    }
}

public sealed class B_HakureiReimu_F_6 : Buff, IP_DamageTakeChange
{
    public int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect) =>
        pain && hit == BChar ? dmg * 135 / 100 : dmg;
}

public sealed class B_HakureiReimu_F_8 : Buff, IP_BuffAddAfter
{
    public void BuffaddedAfter(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff, StackBuff stackBuff)
    {
        if (buffTaker == BChar && addedBuff.BuffData.Debuff && stackBuff.RemainTime > 0)
            stackBuff.RemainTime--;
    }
}

public sealed class B_HakureiReimu_F_10Rare : Buff, IP_SkillUseHand_Team
{
    private int _count;

    public void SKillUseHand_Team(Skill skill)
    {
        if (skill.Master != BChar || BChar.Battle == null) return;
        _count++;
        if (_count >= 7)
        {
            var bs = BChar.Battle;
            bs.Log($"✨ {BChar.Name} 「梦想天生」发动！！连续发射 20 发阴阳玉弹幕！");
            for (int i = 0; i < 20; i++)
            {
                var alive = bs.EnemyTeam.AliveChars;
                if (alive.Count == 0) break;
                var randTarget = alive[bs.Rng.Next(alive.Count)];
                bs.ForceAction(Skill.TempSkill("S_HakureiReimu_F_10Rare_0", BChar, BChar.MyTeam), randTarget, isFollowUp: true);
            }
            SelfDestroy();
        }
    }

    public override string DescExtended() =>
        BuffData.Description.Replace("&a", ((int)((Usestate?.GetStat.Atk ?? BChar.GetStat.Atk) * 6f)).ToString()) + $" (进度 {_count}/7)";
}

public sealed class B_HakureiReimu_F_11Rare_0 : Buff
{
    public override void SelfdestroyPlus()
    {
        BChar.BuffReturn("B_HakureiReimu_F_P")?.SelfDestroy();
    }
}

public sealed class B_HakureiReimu_F_C_0 : Buff { public override void Init() => PlusStat.DmgTaken = -15f; }
public sealed class B_HakureiReimu_F_E_0 : Buff { public override void Init() => PlusStat.Atk = 2f; }
public sealed class B_HakureiReimu_F_E_1_0 : Buff { public override void Init() => PlusPerStat.Damage = -15; }
public sealed class B_HakureiReimu_F_E_1_1 : Buff { public override void Init() => PlusStat.Def = -15f; }
public sealed class B_HakureiReimu_F_E_1_2 : Buff { public override void Init() => PlusStat.Hit = -15f; }

public sealed class B_HakureiReimu_F_E_1_3 : Buff
{
    public override void Init()
    {
        PlusStat.HitCC = -15f;
        PlusStat.HitDebuff = -15f;
        PlusStat.HitDot = -15f;
    }
}

public sealed class B_HakureiReimu_F_E_2 : Buff, IP_DamageChange, IP_SkillUse_User
{
    public int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view) =>
        skill.IsDamage ? (int)(damage * 1.25f) : damage;

    public void SkillUse(Skill skill, List<BattleChar> targets)
    {
        if (skill.IsDamage) SelfStackDestroy();
    }
}

public sealed class B_HakureiReimu_F_LucyD_0 : Buff, IP_PlayerTurn
{
    public void Turn()
    {
        BattleSystem.Instance?.AllyTeam.CharacterDraw(BChar);
        SelfDestroy();
    }
}

public sealed class B_HakureiReimu_F_LucyD_1 : Buff
{
    public override void Init()
    {
        PlusPerStat.Damage = 10;
        PlusStat.Cri = 10f;
    }
}

public sealed class B_HakureiReimu_F_LucyD_3 : Buff, IP_Dodge
{
    public override void Init() => PlusStat.PerfectDodge = true;

    public void Dodge(BattleChar target, SkillParticle sp)
    {
        if (target == BChar) SelfDestroy();
    }
}

public sealed class B_Musoutensei_Cirno_0 : Buff { public override void Init() => PlusStat.Penetration = 100f; }

public sealed class B_Musoutensei_Flandre_0 : Buff, IP_DealDamage
{
    public void DealDamage(BattleChar target, int dmg, bool cri, bool pain)
    {
        if (dmg >= 1 && !pain) target.Damage(Usestate ?? BChar, dmg / 2, cri: false, pain: true);
    }
}

public sealed class B_Musoutensei_Lilywhite_0 : Buff
{
    public override void FixedUpdate()
    {
        int n = BChar.GetBuffs(GetBuffType.Buff).Count;
        PlusPerStat.Damage = 5 * n;
        PlusStat.Cri = 5 * n;
        PlusStat.PlusCriDmg = 5 * n;
    }
}

public sealed class B_Musoutensei_Daiyousei_1 : Buff, IP_Healed
{
    public void Healed(BattleChar user, BattleChar target, int healNum, bool cri, int overHeal)
    {
        if (target == BChar) BChar.BuffAdd("B_Musoutensei_Daiyousei_2", BChar);
    }
}

// === REIMU BASE SKILL EXTENDED (Spell Card Level dynamic morphing) ===
public abstract class SkillExtended_Reimu : SkillExtended
{
    private static readonly HashSet<string> ValidVariants = new(StringComparer.OrdinalIgnoreCase)
    {
        "S_HakureiReimu_F_0", "S_HakureiReimu_F_0_1", "S_HakureiReimu_F_0_2", "S_HakureiReimu_F_0_3", "S_HakureiReimu_F_0_4", "S_HakureiReimu_F_0_5",
        "S_HakureiReimu_F_1", "S_HakureiReimu_F_1_2", "S_HakureiReimu_F_1_5",
        "S_HakureiReimu_F_2", "S_HakureiReimu_F_2_3",
        "S_HakureiReimu_F_3", "S_HakureiReimu_F_3_2",
        "S_HakureiReimu_F_4", "S_HakureiReimu_F_4_3", "S_HakureiReimu_F_4_5",
        "S_HakureiReimu_F_5", "S_HakureiReimu_F_5_2", "S_HakureiReimu_F_5_5",
        "S_HakureiReimu_F_6", "S_HakureiReimu_F_6_4",
        "S_HakureiReimu_F_7", "S_HakureiReimu_F_7_3",
        "S_HakureiReimu_F_8", "S_HakureiReimu_F_8_3",
        "S_HakureiReimu_F_9", "S_HakureiReimu_F_9_5"
    };

    protected virtual string BaseSkillKey => "";

    protected int SpellCardLevel => BChar.BuffReturn("B_HakureiReimu_F_P")?.StackNum ?? 0;
    protected int CheckBuffNum() => BChar.GetBuffs(GetBuffType.Buff).Count;
    protected int CheckDebuffNum(BattleChar target) => target.GetBuffs(GetBuffType.AllDebuff).Count;

    public override void FixedUpdate()
    {
        if (string.IsNullOrEmpty(BaseSkillKey) || MySkill.IsNowCasting) return;
        int lv = SpellCardLevel;
        string best = BaseSkillKey;
        for (int i = 1; i <= lv; i++)
        {
            string candidate = $"{BaseSkillKey}_{i}";
            if (ValidVariants.Contains(candidate)) best = candidate;
        }
        if (!best.Equals(MySkill.MySkill.Key, StringComparison.OrdinalIgnoreCase))
            MySkill.SwapSkillData(best);
    }
}

public class S_HakureiReimu_F_0 : SkillExtended_Reimu
{
    protected override string BaseSkillKey => "S_HakureiReimu_F_0";
}

public sealed class S_HakureiReimu_F_0_Lv : S_HakureiReimu_F_0
{
    private readonly int _barrierPct;
    public S_HakureiReimu_F_0_Lv(int barrierPct) => _barrierPct = barrierPct;

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        if (dmg >= 1)
            BChar.AddBarrier(Math.Max(1, (int)BattleMath.PerToNum(dmg, _barrierPct)), BChar, "B_HakureiReimu_F_0_1");
    }
}

public sealed class S_HakureiReimu_F_1 : SkillExtended_Reimu
{
    private readonly int _hitDmgPer;
    protected override string BaseSkillKey => "S_HakureiReimu_F_1";
    public S_HakureiReimu_F_1(int hitDmgPer) => _hitDmgPer = hitDmgPer;

    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        var target = targets.FirstOrDefault();
        if (bs == null || target == null) return;
        int hits = CheckBuffNum();
        for (int i = 0; i < hits; i++)
        {
            var alive = bs.EnemyTeam.AliveChars;
            if (alive.Count == 0) break;
            var hit = target.IsDead ? alive[bs.Rng.Next(alive.Count)] : target;
            var ex = Skill.TempSkill("S_HakureiReimu_F_1_EX", BChar, BChar.MyTeam);
            ex.ExtendedAdd(new DynamicDmgPerExt(_hitDmgPer));
            bs.ForceAction(ex, hit, isFollowUp: true);
        }
    }

    public override string DescExtended(string desc) =>
        desc.Replace("&a", ((int)(BChar.GetStat.Atk * _hitDmgPer / 100f)).ToString());
}

internal sealed class DynamicDmgPerExt : SkillExtended
{
    private readonly int _dmgPer;
    public DynamicDmgPerExt(int dmgPer) => _dmgPer = dmgPer;
    public override void Init() => PlusTargetDamagePer = _dmgPer - (MySkill.EffectTarget?.DmgPer ?? 0);
}

public sealed class S_HakureiReimu_F_2 : SkillExtended_Reimu, IP_Kill
{
    protected override string BaseSkillKey => "S_HakureiReimu_F_2";

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (BChar.Battle == null || targets.Count == 0) return;
        var others = BChar.Battle.EnemyTeam.AliveChars.Where(e => e != targets[0]).OrderBy(e => e.HP).ToList();
        if (others.Count > 0) targets.Add(others[0]);
    }

    public void KillEffect(SkillParticle sp)
    {
        if (BChar.Battle != null) BChar.Battle.AllyTeam.AP += 1;
    }
}

public sealed class S_HakureiReimu_F_3 : SkillExtended_Reimu
{
    private readonly bool _lv2;
    protected override string BaseSkillKey => "S_HakureiReimu_F_3";
    public S_HakureiReimu_F_3(bool lv2) => _lv2 = lv2;

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        foreach (var _ in targets) BChar.BuffAdd("B_HakureiReimu_F_3", BChar);
        if (_lv2 && targets.Count == 1)
        {
            SkillBasePlus.TargetDamageBase = (int)(BChar.GetStat.Atk * 0.5f);
            BChar.BuffAdd("B_HakureiReimu_F_3", BChar);
        }
    }

    public override string DescExtended(string desc) =>
        desc.Replace("&a", ((int)(BChar.GetStat.Atk * 0.5f)).ToString());
}

public sealed class S_HakureiReimu_F_4 : SkillExtended_Reimu
{
    private readonly bool _lv5;
    protected override string BaseSkillKey => "S_HakureiReimu_F_4";
    public S_HakureiReimu_F_4(bool lv5) => _lv5 = lv5;

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        SkillBasePlus.TargetDamageBase = CheckBuffNum() >= 5 ? (int)(BChar.GetStat.Atk * 1.2f) : 0;
    }

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (CheckBuffNum() >= 5) SkillBasePlus.TargetDamageBase = (int)(BChar.GetStat.Atk * 1.2f);
        if (CheckBuffNum() >= 10 && BChar.Battle != null)
        {
            var copy = Skill.TempSkill("S_HakureiReimu_F_4", BChar, BChar.MyTeam);
            copy.Except = true;
            BChar.Battle.AllyTeam.AddToHand(copy, isTemp: true);
        }
        var target = targets.FirstOrDefault();
        if (target != null &&
            target.GetBuffs(GetBuffType.DOT).Count >= 1 &&
            target.GetBuffs(GetBuffType.CC).Count >= 1 &&
            target.GetBuffs(GetBuffType.Debuff).Count >= 1)
        {
            PlusSkillStat.Cri = 100f;
        }
        if (_lv5 && BChar is BattleAlly ally)
            ally.Overload = Math.Max(0, ally.Overload - 2);
    }

    public override string DescExtended(string desc) =>
        desc.Replace("&a", ((int)(BChar.GetStat.Atk * 1.2f)).ToString());
}

public sealed class S_HakureiReimu_F_5 : SkillExtended_Reimu
{
    private readonly int _extraHits;
    protected override string BaseSkillKey => "S_HakureiReimu_F_5";
    public S_HakureiReimu_F_5(int extraHits) => _extraHits = extraHits;

    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        var target = targets.FirstOrDefault();
        if (_extraHits <= 0 || bs == null || target == null || skill.FreeUse) return;
        if (CheckDebuffNum(target) < 2) return;

        for (int i = 0; i < _extraHits; i++)
        {
            var alive = bs.EnemyTeam.AliveChars;
            if (alive.Count == 0) break;
            var hit = target.IsDead ? alive[bs.Rng.Next(alive.Count)] : target;
            var copy = skill.CloneSkill(keepExtended: false);
            int basePer = skill.EffectTarget?.DmgPer ?? 100;
            copy.ExtendedAdd(new DynamicDmgPerExt(Math.Max(10, basePer * 30 / 100)));
            bs.ForceAction(copy, hit, isFollowUp: true);
        }
    }
}

public sealed class S_HakureiReimu_F_6 : SkillExtended_Reimu
{
    private readonly string _recastKey;
    protected override string BaseSkillKey => "S_HakureiReimu_F_6";
    public S_HakureiReimu_F_6(string recastKey) => _recastKey = recastKey;

    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        if (skill.FreeUse || BChar.Battle == null || targets.Count == 0) return;
        var delayed = Skill.TempSkill(_recastKey, BChar, BChar.MyTeam);
        delayed.FreeUse = true;
        delayed.Counting = 2;
        BChar.Battle.CastSkills.Add(new CastingSkill(delayed, BChar, new List<BattleChar> { targets[0] }, 2));
    }
}

public sealed class S_HakureiReimu_F_7 : SkillExtended_Reimu
{
    private readonly bool _aoeStun;
    protected override string BaseSkillKey => "S_HakureiReimu_F_7";
    public S_HakureiReimu_F_7(bool aoeStun) => _aoeStun = aoeStun;

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (!_aoeStun || BChar.Battle == null || targets.Count == 0) return;
        foreach (var enemy in BChar.Battle.EnemyTeam.AliveChars)
            if (enemy != targets[0]) enemy.BuffAdd("B_HakureiReimu_F_7", BChar, plusTagPer: -40);
    }
}

public sealed class S_HakureiReimu_F_8 : SkillExtended_Reimu
{
    private readonly bool _drawOnCleanse;
    protected override string BaseSkillKey => "S_HakureiReimu_F_8";
    public S_HakureiReimu_F_8(bool drawOnCleanse) => _drawOnCleanse = drawOnCleanse;

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        int removed = 0;
        foreach (var b in BChar.GetBuffs(GetBuffType.AllDebuff, onlyRemovable: true))
        {
            b.SelfDestroy();
            if (_drawOnCleanse && removed <= 3) BattleSystem.Instance?.AllyTeam.Draw(1);
            removed++;
        }
    }
}

public sealed class S_HakureiReimu_F_9 : SkillExtended_Reimu
{
    private readonly bool _searchDeck;
    protected override string BaseSkillKey => "S_HakureiReimu_F_9";
    public S_HakureiReimu_F_9(bool searchDeck) => _searchDeck = searchDeck;

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var target = targets.FirstOrDefault();
        if (target != null)
        {
            foreach (var b in target.Buffs)
            {
                if (!b.IsHide && b.LifeTime > 0)
                    foreach (var st in b.StackInfo) st.RemainTime++;
            }
        }
        if (_searchDeck && BChar.Battle != null)
        {
            var bs = BChar.Battle;
            var deckReimu = bs.AllyTeam.SkillsDeck.Where(s => s.Master == BChar).ToList();
            if (deckReimu.Count > 0)
            {
                bs.RequestSkillChoice("博丽灵梦 — 从牌库选择 1 张自己的技能抽取", deckReimu, picked =>
                {
                    if (picked != null && bs.AllyTeam.SkillsDeck.Remove(picked))
                        bs.AllyTeam.AddToHand(picked, isTemp: false);
                });
            }
        }
    }
}

public sealed class S_HakureiReimu_F_10Rare : SkillExtended_Reimu
{
    private bool _fused;

    private static readonly Dictionary<string, string> FusionMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["S_RemiliaScarlet_2"] = "S_Musoutensei_Remilia"
    };

    public override void FixedUpdate()
    {
        if (_fused || MySkill.BasicSkill || BChar.Battle == null) return;
        var hand = BChar.Battle.AllyTeam.Skills;
        int idx = hand.IndexOf(MySkill);
        if (idx < 0) return;

        for (int j = 0; j < hand.Count; j++)
        {
            if (Math.Abs(j - idx) != 1) continue;
            if (FusionMap.TryGetValue(hand[j].MySkill.Key, out string? fusedKey))
            {
                _fused = true;
                BChar.Battle.Log($"✨ 灵梦与蕾米莉亚符卡共鸣！「梦想天生」进化为「{ModDatabase.Instance.GetSkill(fusedKey)?.Name ?? fusedKey}」！");
                MySkill.SwapSkillData(fusedKey);
                break;
            }
        }
    }

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) =>
        BattleSystem.Instance?.AllyTeam.Draw(1);
}

public sealed class S_HakureiReimu_F_11Rare : SkillExtended, IP_BattleStart_Ones
{
    public void BattleStart(BattleSystem bs)
    {
        if (bs.AllyTeam.SkillsDeck.Remove(MySkill))
            bs.AllyTeam.SkillsDeck.Insert(0, MySkill);
    }
}

public sealed class S_HakureiReimu_F_LucyD : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        bs.AllyTeam.Draw(2);
        var target = targets.FirstOrDefault() ?? bs.AllyTeam.AliveChars.FirstOrDefault();
        if (target == null) return;

        string[] buffs = { "B_HakureiReimu_F_LucyD_0", "B_HakureiReimu_F_LucyD_1", "B_HakureiReimu_F_LucyD_2", "B_HakureiReimu_F_LucyD_3" };
        int first = bs.Rng.Next(4);
        target.BuffAdd(buffs[first], BChar);
        if (bs.TurnNum >= 5)
        {
            int second = (first + 1 + bs.Rng.Next(3)) % 4;
            target.BuffAdd(buffs[second], BChar);
        }
    }
}

public sealed class S_Musoutensei_Remilia : SkillExtended_Reimu, IP_Kill
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var b5 = BChar.BuffReturn("B_RemiliaScarlet_5");
        if (b5 != null && skill.EffectTarget != null)
            SkillBasePlus.TargetDamageBase = b5.StackNum * 20 * skill.EffectTarget.DmgPer / 100;
    }

    public void KillEffect(SkillParticle sp)
    {
        BChar.OriginStat.Cri += 2f;
        if (BChar.Battle != null) BChar.Battle.AllyTeam.AP += 2;
    }
}

public sealed class S_Musoutensei_Alice : SkillExtended_Reimu
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        int removed = 0;
        foreach (var t in targets)
            foreach (var b in t.GetBuffs(GetBuffType.AllDebuff, onlyRemovable: true))
            {
                b.SelfDestroy();
                removed++;
            }
        if (BChar.Battle != null)
        {
            BChar.Battle.AllyTeam.AP += removed;
            BChar.Battle.AllyTeam.Draw(Math.Min(4, removed));
        }
    }
}

public sealed class S_Musoutensei_Eirin : SkillExtended_Reimu
{
    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        if (BChar.Battle == null) return;
        TenkiHelper.AddRandomTenki(BChar, BChar, 5);
        int hits = CheckBuffNum();
        for (int i = 0; i < hits; i++)
        {
            foreach (var t in targets)
            {
                if (t.IsDead) continue;
                var ex = Skill.TempSkill("S_HakureiReimu_F_1_EX", BChar, BChar.MyTeam);
                ex.ExtendedAdd(new DynamicDmgPerExt(30));
                BChar.Battle.ForceAction(ex, t, isFollowUp: true);
                BChar.Heal(BChar, BChar.GetStat.Atk * 0.1f, cri: false);
            }
        }
    }
}

public sealed class S_Musoutensei_Kaguya : SkillExtended_Reimu
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var target = targets.FirstOrDefault();
        if (target == null || BChar.Battle == null) return;
        var rares = ModDatabase.Instance.GetLearnableSkillsForCharacter(target.Key).Where(s => s.Rare);
        foreach (var r in rares)
        {
            var s = Skill.TempSkill(r.Key, target, BChar.MyTeam);
            s.Except = true;
            BChar.Battle.AllyTeam.AddToHand(s, isTemp: true);
        }
    }
}

public sealed class S_Musoutensei_Satsuki : SkillExtended_Reimu
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        foreach (var sk in bs.AllyTeam.Skills.Concat(bs.AllyTeam.SkillsDeck))
            if (sk.IsDamage) sk.ExtendedAdd(new SE_Musoutensei_Satsuki_0());
    }
}

public sealed class SE_Musoutensei_Satsuki_0 : SkillExtended, IP_DamageChange
{
    public int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view) =>
        skill.IsDamage ? (int)(damage * 1.5f) : damage;
}

public sealed class S_Musoutensei_Utuho : SkillExtended_Reimu
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        foreach (var t in targets)
        {
            int dotSum = 0;
            foreach (var b in t.GetBuffs(GetBuffType.DOT))
            {
                var tick = ModDatabase.Instance.GetSkillEffect(b.BuffData.TickKey);
                if (tick != null)
                    dotSum += (int)(BattleMath.PerToNum((b.Usestate ?? BChar).GetStat.Atk, tick.DmgPer) + tick.DmgBase) * b.StackNum;
            }
            if (dotSum > 0)
            {
                for (int i = 0; i < 3; i++)
                    t.Damage(BChar, dotSum, cri: false, pain: true);
            }
        }
    }
}

public sealed class SE_HakureiReimu_C_0 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (targets.Count > 0) targets[0].BuffAdd("B_HakureiReimu_F_C_0", BChar);
    }
}

public sealed class SE_HakureiReimu_C_1 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var reimu = BattleSystem.Instance?.AllyList.FirstOrDefault(a => a.Key.Equals("HakureiReimu", StringComparison.OrdinalIgnoreCase) && !a.IsDead);
        if (reimu != null)
        {
            reimu.BuffAdd("B_HakureiReimu_F_P", reimu);
            reimu.BuffAdd("B_HakureiReimu_F_P", reimu);
        }
    }
}
