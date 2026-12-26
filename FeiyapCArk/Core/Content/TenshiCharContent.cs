using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Content;

public static class TenshiCharRegistrar
{
    private static bool _registered;

    public static void RegisterAll()
    {
        if (_registered) return;
        _registered = true;

        TenkiHelper.RegisterAllWeatherBuffs();

        ContentRegistry.RegisterPassive("HinanawiTenshi.P_HinanawiTenshi", () => new P_HinanawiTenshi());
        ContentRegistry.RegisterEquip("HinanawiTenshi.E_Tenshi_0", () => new E_Tenshi_0());
        ContentRegistry.RegisterRelic("HinanawiTenshi.R_Tenshi_0", () => new R_Tenshi_0());

        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_1", () => new B_Tenshi_1());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_4", () => new B_Tenshi_4());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_7", () => new B_Tenshi_7());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_8", () => new B_Tenshi_8());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_LucyD", () => new B_Tenshi_LucyD());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_P", () => new B_Tenshi_P());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_Rare_3", () => new B_Tenshi_Rare_3());
        ContentRegistry.RegisterBuff("HinanawiTenshi.B_Tenshi_Rare_3_1", () => new B_Tenshi_Rare_3_1());

        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_0", () => new S_Tenshi_0());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_1", () => new S_Tenshi_1());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_2", () => new S_Tenshi_2());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_3", () => new S_Tenshi_3());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_4", () => new S_Tenshi_4());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_5", () => new S_Tenshi_5());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_6", () => new S_Tenshi_6());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_7", () => new S_Tenshi_7());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_8", () => new S_Tenshi_8());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_Rare_1", () => new S_Tenshi_Rare_1());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_Rare_2", () => new S_Tenshi_Rare_2());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_Rare_3", () => new S_Tenshi_Rare_3());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.S_Tenshi_Rare_4", () => new S_Tenshi_Rare_4());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.SE_Tenshi_C_0", () => new SE_Tenshi_C_0());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.SE_Tenshi_C_1", () => new SE_Tenshi_C_1());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.SE_Tenshi_Rare_3", () => new SE_Tenshi_Rare_3());
    }
}

public sealed class BV_Tenshi_P
{
    public int Kishi { get; set; }
    public HashSet<int> TriggeredLevels { get; } = new();
}

public sealed class P_HinanawiTenshi : PassiveChar, IP_DamageTakeChange, IP_BattleStart_Ones, IP_BuffAdd, IP_DamageTakeChange_sumoperation, IP_SkillUseHand_Team
{
    private bool _isPerfect;

    public void BattleStart(BattleSystem bs)
    {
        _isPerfect = false;
        BChar.GetOrCreateBattleValue<BV_Tenshi_P>();
        BChar.BuffAdd("B_Tenshi_P", BChar);
    }

    public int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect)
    {
        if (hit != BChar) return dmg;
        if (BChar.GetBuffs(GetBuffType.AllDebuff).Count > 0) return dmg;
        return dmg / 2;
    }

    public void DamageTakeChange_sumoperation(BattleChar hit, BattleChar user, int dmg, bool cri, ref int plusDmg, bool pain, bool noEffect)
    {
        if (hit == BChar) plusDmg = -1;
    }

    public void Buffadded(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff)
    {
        if (buffTaker == BChar && !addedBuff.BuffData.Debuff)
        {
            var bv = BChar.GetOrCreateBattleValue<BV_Tenshi_P>();
            bv.Kishi++;
        }
    }

    public void SKillUseHand_Team(Skill skill)
    {
        var bv = BChar.GetOrCreateBattleValue<BV_Tenshi_P>();
        if (bv.TriggeredLevels.Count >= 9 && !_isPerfect && BChar.Battle != null)
        {
            _isPerfect = true;
            var ult = Skill.TempSkill("S_Tenshi_Rare_4", BChar, BChar.MyTeam);
            BChar.Battle.AllyTeam.AddToHand(ult, isTemp: true);
            BChar.Battle.Log("✨ 比那名居天子达成「十之权能」！将终极技能「全人类之绯想天」加入手牌！");
        }
    }
}

public sealed class E_Tenshi_0 : EquipBase, IP_PlayerTurn
{
    public override void Init()
    {
        PlusPerStat.Damage = 20;
        PlusStat.Hit = 5f;
    }

    public void Turn() => TenkiHelper.AddRandomTenki(BChar, BChar, 3);
}

public sealed class R_Tenshi_0 : RelicBase, IP_BuffAddAfter
{
    public void BuffaddedAfter(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff, StackBuff stackBuff)
    {
        if (!buffTaker.IsAlly || stackBuff.RemainTime < 2) return;
        if (!addedBuff.BuffData.Debuff) stackBuff.RemainTime++;
        else stackBuff.RemainTime--;
    }
}

public sealed class B_Tenshi_P : Buff
{
    public override string DescExtended()
    {
        var bv = BChar.GetOrCreateBattleValue<BV_Tenshi_P>();
        string lvList = string.Join(", ", bv.TriggeredLevels.OrderBy(x => x));
        return BuffData.Description
            .Replace("&a", bv.Kishi.ToString())
            .Replace("&b", string.IsNullOrEmpty(lvList) ? "无" : lvList);
    }
}

public sealed class B_Tenshi_1 : Buff { public override void Init() => PlusStat.DmgTaken = 15f; }

public sealed class B_Tenshi_4 : Buff, IP_PlayerTurn
{
    public void Turn()
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var opts = TenkiHelper.TenkiSkillKeys.Select(k => Skill.TempSkill(k, BChar, BChar.MyTeam)).ToList();
        bs.RequestSkillChoice("要石「天地开辟压制」— 选择一种天气施加", opts, picked =>
        {
            if (picked != null) bs.ForceAction(picked, BChar, isFollowUp: false);
            SelfDestroy();
        }, canCancel: false);
    }
}

public sealed class B_Tenshi_7 : Buff
{
    public override void Init()
    {
        PlusStat.Cri = 50f;
        PlusStat.PlusCriDmg = 25f;
    }
}

public sealed class B_Tenshi_8 : Buff
{
    public override void Init()
    {
        PlusPerStat.Damage = 25;
        PlusStat.Penetration = 100f;
        PlusStat.Hit = 600f;
    }
}

public sealed class B_Tenshi_LucyD : Buff, IP_BuffAdd
{
    private int _count;

    public void Buffadded(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff)
    {
        if (!addedBuff.IsHide && buffTaker == BChar && _count < 4)
        {
            BattleSystem.Instance?.AllyTeam.Draw(1);
            _count++;
        }
    }
}

public sealed class B_Tenshi_Rare_3 : Buff
{
    public override void FixedUpdate()
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        foreach (var sk in bs.AllyTeam.Skills)
        {
            if (sk.ExtendedFind<SE_Tenshi_Rare_3>() == null)
                sk.ExtendedAdd(new SE_Tenshi_Rare_3());
        }
    }
}

public sealed class SE_Tenshi_Rare_3 : SkillExtended
{
    public override void Init()
    {
        NotCount = true;
        NoClone = true;
    }
}

public sealed class B_Tenshi_Rare_3_1 : Buff, IP_PlayerTurn
{
    public void Turn()
    {
        if (BChar.Battle == null) return;
        foreach (var ally in BChar.Battle.AllyTeam.AliveChars)
            TenkiHelper.AddRandomTenki(ally, BChar, 1);
    }
}

public abstract class SkillBase_Tenshi : SkillExtended
{
    protected BV_Tenshi_P GetBV() => BChar.GetOrCreateBattleValue<BV_Tenshi_P>();

    protected bool CheckKishi(int count, bool isPreview)
    {
        var bv = GetBV();
        if (bv.Kishi < count) return false;
        if (!isPreview)
        {
            bv.Kishi -= count;
            bv.TriggeredLevels.Add(count);
            BChar.Battle?.Log($"比那名居天子触发「天启 {count}」（剩余气质 {bv.Kishi}）！");
        }
        return true;
    }

    protected int CheckBuffNum() => BChar.GetBuffs(GetBuffType.Buff).Count;
    protected int CheckTenkiNum() => TenkiHelper.CountTenki(BChar);
}

public sealed class S_Tenshi_0 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (CheckKishi(8, false) && BChar.Battle != null)
        {
            foreach (var ally in BChar.Battle.AllyTeam.AliveChars)
                TenkiHelper.AddRandomTenki(ally, BChar, 3);
        }
        else
        {
            TenkiHelper.AddRandomTenki(BChar, BChar, 3);
        }
    }
}

public sealed class S_Tenshi_1 : SkillBase_Tenshi
{
    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        var target = targets.FirstOrDefault();
        if (bs == null || target == null) return;

        int repeat = Math.Max(1, GetBV().TriggeredLevels.Count);
        bool upgraded = CheckKishi(5, false);
        string subKey = upgraded ? "S_Tenshi_1_1" : "S_Tenshi_1_0";

        for (int i = 0; i < repeat; i++)
        {
            if (bs.EnemyTeam.AliveChars.Count == 0) break;
            var hit = target.IsDead ? bs.EnemyTeam.AliveChars[bs.Rng.Next(bs.EnemyTeam.AliveChars.Count)] : target;
            bs.ForceAction(Skill.TempSkill(subKey, BChar, BChar.MyTeam), hit, isFollowUp: true);
        }
    }

    public override string DescExtended(string desc) => desc
        .Replace("&a", ((int)(BChar.GetStat.Atk * 0.35f)).ToString())
        .Replace("&b", ((int)(BChar.GetStat.Atk * 0.5f)).ToString());
}

public sealed class S_Tenshi_2 : SkillBase_Tenshi, IP_DamageChange_sumoperation
{
    public void DamageChange_sumoperation(Skill skill, BattleChar target, int damage, ref bool cri, bool view, ref int plusDamage)
    {
        var bv = GetBV();
        int kishi = bv.Kishi;
        int multPer = (int)(Math.Pow(1.1, kishi) * 100.0) - 100;
        if (multPer > 0)
            plusDamage = (int)BattleMath.PerToNum(damage, multPer);
        if (!view)
            bv.Kishi = 0;
    }

    public override string DescExtended(string desc)
    {
        int kishi = GetBV().Kishi;
        double mult = Math.Pow(1.1, kishi);
        int est = (int)(BChar.GetStat.Atk * 0.5 * mult);
        return desc.Replace("&a", mult.ToString("0.00")).Replace("&b", est.ToString());
    }
}

public sealed class S_Tenshi_3 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (CheckKishi(7, false) && BChar.Battle != null)
        {
            foreach (var e in BChar.Battle.EnemyTeam.AliveChars)
                if (!targets.Contains(e)) targets.Add(e);
        }
    }

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        TenkiHelper.AddRandomTenki(BChar, BChar, 1);
    }
}

public sealed class S_Tenshi_4 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var opts = TenkiHelper.TenkiSkillKeys.Select(k => Skill.TempSkill(k, BChar, BChar.MyTeam)).ToList();
        bs.RequestSkillChoice("选择一种天气效果施加给自己", opts, picked =>
        {
            if (picked != null) bs.ForceAction(picked, BChar, isFollowUp: false);
        }, canCancel: false);

        if (CheckKishi(4, false))
            BChar.BuffAdd("B_Tenshi_4", BChar);
    }
}

public sealed class S_Tenshi_5 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var target = targets.FirstOrDefault() ?? BChar;
        TenkiHelper.AddRandomTenki(target, BChar, 1);
        if (CheckKishi(1, false))
            TenkiHelper.AddRandomTenki(target, BChar, 1);
        if (BChar.GetBuffs(GetBuffType.AllDebuff).Count == 0)
            TenkiHelper.AddRandomTenki(target, BChar, 1);
    }
}

public sealed class S_Tenshi_6 : SkillBase_Tenshi
{
    private int BonusPerTenki => (int)(BChar.GetStat.Atk * 0.1f);

    public override void FixedUpdate() => SkillBasePlus.TargetDamageBase = BonusPerTenki * CheckTenkiNum();

    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        SkillBasePlus.TargetDamageBase = BonusPerTenki * CheckTenkiNum();
        if (CheckKishi(6, false) && targets.Count > 0)
            targets[0].BuffAdd("B_Common_Stun", BChar, plusTagPer: 150);
    }

    public override string DescExtended(string desc) => desc.Replace("&a", BonusPerTenki.ToString());
}

public sealed class S_Tenshi_7 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        GetBV().Kishi += CheckBuffNum();
        if (CheckKishi(3, false))
        {
            foreach (var b in BChar.GetBuffs(GetBuffType.AllDebuff, onlyRemovable: true))
                b.SelfDestroy();
        }
    }
}

public sealed class S_Tenshi_8 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (!CheckKishi(2, false) || BChar.Battle == null) return;
        foreach (string k in TenkiHelper.TenkiBuffKeys)
        {
            if (!BChar.BuffFind(k)) continue;
            foreach (var ally in BChar.Battle.AllyTeam.AliveChars)
                ally.BuffAdd(k, BChar);
            GetBV().Kishi++;
        }
    }
}

public sealed class S_Tenshi_Rare_1 : SkillBase_Tenshi
{
    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        if (skill.PlusHit || BChar.Battle == null) return;
        var bv = GetBV();
        int hits = bv.Kishi;
        bv.Kishi = 0;

        for (int i = 0; i < hits; i++)
        {
            var alive = BChar.Battle.EnemyTeam.AliveChars;
            if (alive.Count == 0) break;
            var randEnemy = alive[BChar.Battle.Rng.Next(alive.Count)];
            var follow = Skill.TempSkill("S_Tenshi_Rare_1", BChar, BChar.MyTeam);
            BChar.Battle.ForceAction(follow, randEnemy, isFollowUp: true);
        }
    }

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal) =>
        TenkiHelper.AddRandomTenki(BChar, BChar, 1);
}

public sealed class S_Tenshi_Rare_2 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BChar.Battle;
        if (bs == null) return;
        var pool = ModDatabase.Instance.GetLearnableSkillsForCharacter("HinanawiTenshi")
            .Select(sd => { var s = Skill.TempSkill(sd.Key, BChar, BChar.MyTeam); s.Except = true; return s; })
            .ToList();

        bs.RequestSkillChoice("绯想之剑 — 生成第 1 张天子技能", pool, picked =>
        {
            if (picked != null) bs.AllyTeam.AddToHand(picked.CloneSkill(), isTemp: true);
        });
        bs.RequestSkillChoice("绯想之剑 — 生成第 2 张天子技能", pool, picked =>
        {
            if (picked != null) bs.AllyTeam.AddToHand(picked.CloneSkill(), isTemp: true);
        });

        if (CheckKishi(9, false))
        {
            foreach (var b in BChar.Buffs)
            {
                if (!b.IsHide && b.LifeTime > 0)
                    foreach (var st in b.StackInfo) st.RemainTime += 9;
            }
        }
    }
}

public sealed class S_Tenshi_Rare_3 : SkillExtended, IP_BattleStart_Ones
{
    public void BattleStart(BattleSystem bs)
    {
        if (bs.AllyTeam.SkillsDeck.Remove(MySkill))
            bs.AllyTeam.SkillsDeck.Insert(0, MySkill);
    }
}

public sealed class S_Tenshi_Rare_4 : SkillBase_Tenshi
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (CheckKishi(10, false))
        {
            BChar.Battle?.SetBgm("S_Tenshi_Rare_4");
            BChar.Battle?.Log("⚡ 全人类之绯想天解放！比那名居天子获得全部 20 种天气（99 回合）！");
            foreach (string k in TenkiHelper.TenkiBuffKeys)
                BChar.BuffAdd(k, BChar, remainTime: 99);
        }
    }
}

public sealed class SE_Tenshi_C_0 : SkillBase_Tenshi
{
    public override void Init() => APChange = -1;
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        if (targets.Count > 0) TenkiHelper.AddRandomTenki(targets[0], BChar, 1);
    }
}

public sealed class SE_Tenshi_C_1 : SkillBase_Tenshi
{
    public override void HandInit()
    {
        int n = Math.Max(1, MySkill.AP);
        TenkiHelper.AddRandomTenki(BChar, BChar, n);
    }
}
