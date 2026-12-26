using FeiyapCArk.Core.Battle;

namespace FeiyapCArk.Core.Content;

public static class BossTenshiRegistrar
{
    private static bool _registered;

    public static void RegisterAll()
    {
        if (_registered) return;
        _registered = true;

        TenkiHelper.RegisterAllWeatherBuffs();

        ContentRegistry.RegisterEnemyAI("HinanawiTenshi.Boss_Tenshih", () => new Boss_Tenshih_AI());
        ContentRegistry.RegisterBuff("HinanawiTenshi.Boss_B_Tenshi_P", () => new Boss_B_Tenshi_P());
        ContentRegistry.RegisterBuff("HinanawiTenshi.Boss_B_Tenshi_Phase_1", () => new Boss_B_Tenshi_Phase_1());
        ContentRegistry.RegisterBuff("HinanawiTenshi.Boss_B_Tenshi_Phase_2", () => new Boss_B_Tenshi_Phase_2());

        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.Boss_S_Tenshi_1", () => new Boss_S_Tenshi_1());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.Boss_S_Tenshi_2", () => new Boss_S_Tenshi_2());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.Boss_S_Tenshi_3", () => new Boss_S_Tenshi_3());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.Boss_S_Tenshi_4", () => new Boss_S_Tenshi_4());
        ContentRegistry.RegisterSkillExtended("HinanawiTenshi.Boss_S_Tenshi_5", () => new Boss_S_Tenshi_5());
    }
}

public sealed class Boss_Tenshih_AI : EnemyAI
{
    private int CurrentPhase =>
        (BChar.BuffReturn("Boss_B_Tenshi_P") as Boss_B_Tenshi_P)?.Phase ?? 1;

    public override Skill? SkillSelect(int actionCount)
    {
        if (BChar.SkillPool.Count < 6) return base.SkillSelect(actionCount);
        int phase = CurrentPhase;
        bool oddTurn = Battle.TurnNum % 2 == 1;

        int idx;
        if (phase == 1)
        {
            idx = oddTurn
                ? actionCount switch { 0 => 0, 1 => 1, _ => 2 }
                : actionCount switch { 0 => 3, 1 => 4, _ => 2 };
        }
        else
        {
            idx = oddTurn
                ? actionCount switch { 0 => 0, 1 => 1, 2 => 5, _ => 2 }
                : actionCount switch { 0 => 3, 1 => 4, 2 => 5, _ => 2 };
        }
        return BChar.SkillPool[idx].CloneSkill();
    }

    public override List<BattleChar> TargetSelect(Skill skill)
    {
        if (skill.MySkill.Key.Equals("Boss_S_Tenshi_2", StringComparison.OrdinalIgnoreCase))
        {
            var alive = Battle.AllyTeam.AliveChars;
            if (alive.Count > 0)
            {
                var best = alive.OrderByDescending(a => a.GetBuffs(GetBuffType.Buff).Count).First();
                return new List<BattleChar> { best };
            }
        }
        return base.TargetSelect(skill);
    }
}

public sealed class Boss_B_Tenshi_P : Buff, IP_BuffAddAfter, IP_DamageTakeChange, IP_BattleStart_Ones, IP_HPZero, IP_Dead
{
    public int Phase { get; set; } = 1;

    public void BattleStart(BattleSystem bs)
    {
        Phase = 1;
        bs.SetBgm("Boss_Tenshi_BGM");
        bool hasReimu = bs.AllyList.Any(a => a.Key.Equals("HakureiReimu", StringComparison.OrdinalIgnoreCase));
        if (hasReimu)
            bs.Log("比那名居天子：「哦？这不是博丽的巫女吗！正好，拿我的绯想之剑陪我活动活动筋骨吧！」");
        else
            bs.Log("比那名居天子：「区区地上人也敢闯入有顶天？就让你们见识见识天人的力量吧！」");
    }

    public void BuffaddedAfter(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff, StackBuff stackBuff)
    {
        if (buffTaker == BChar && addedBuff.BuffData.Debuff && stackBuff.RemainTime > 1)
            stackBuff.RemainTime--;
    }

    public int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect)
    {
        if (hit != BChar) return dmg;

        const int scale = 25;
        const int cap = 100;
        if (dmg >= cap)
        {
            dmg = (int)(scale * Math.Log((double)(dmg - cap) / scale + 1.0) + cap);
            TenkiHelper.AddRandomTenki(BChar, BChar, 5, remainTime: 12);
            BChar.Battle?.Log($"比那名居天子「天人之体」触发：高额伤害对数衰减为 {dmg}，并获得了 5 种随机天气！");
        }

        if (!TenkiHelper.HasAnyTenki(BChar))
        {
            dmg = Math.Max(1, (int)(dmg * 0.1));
        }
        return dmg;
    }

    public void HPZero()
    {
        BChar.Battle?.Log("比那名居天子：「唔……怎么可能……我竟然会输给地上人……！」");
    }

    public void Dead()
    {
        BChar.Battle?.Emit(new BattleEvent(BattleEventType.PhaseChanged, BChar, "比那名居天子被击败！"));
    }
}

public sealed class Boss_B_Tenshi_Phase_1 : Buff, IP_PlayerTurn, IP_Hit, IP_BuffAddAfter
{
    public void Turn()
    {
        TenkiHelper.AddRandomTenki(BChar, BChar, 5, remainTime: 12);
    }

    public void Hit(SkillParticle sp, int dmg, bool cri)
    {
        if (dmg <= 0 || sp.SkillData.Master.IsDead) return;
        string? stolen = TenkiHelper.PopFirstTenki(BChar);
        if (!string.IsNullOrEmpty(stolen))
            sp.SkillData.Master.BuffAdd(stolen, sp.SkillData.Master);
    }

    public void BuffaddedAfter(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff, StackBuff stackBuff)
    {
        if (buffTaker != BChar) return;
        var mainP = BChar.BuffReturn("Boss_B_Tenshi_P") as Boss_B_Tenshi_P;
        if (mainP == null || mainP.Phase >= 2) return;

        if (TenkiHelper.CountTenki(BChar) < 20) return;

        // Transition to Phase 2!
        mainP.Phase = 2;
        SelfDestroy();
        BChar.BuffAdd("Boss_B_Tenshi_Phase_2", BChar);
        if (BChar is BattleEnemy enemy)
            enemy.EnemyData.PlusActCount.Add(1);

        foreach (string k in TenkiHelper.TenkiBuffKeys)
        {
            var existing = BChar.BuffReturn(k);
            if (existing != null) existing.LifeTime = 999;
        }

        BChar.Battle?.SetBgm("S_Tenshi_Rare_4");
        BChar.Battle?.Log("⚡ 比那名居天子集齐二十种天气！进入第二阶段「全人类之绯想天」！");
        BChar.Battle?.Emit(new BattleEvent(BattleEventType.PhaseChanged, BChar, "⚡ 进入第二阶段：全人类之绯想天！"));
    }
}

public sealed class Boss_B_Tenshi_Phase_2 : Buff, IP_UsedDeckToDeck
{
    public void UsedDeckToDeck()
    {
        var bs = BattleSystem.Instance;
        if (bs != null && bs.AllyTeam.SkillsDeck.Count >= 20)
            bs.AdvanceTurnCounter(1);
    }
}

public sealed class Boss_S_Tenshi_1 : SkillExtended
{
    public override void SkillUseSingleAfter(Skill skill, List<BattleChar> targets)
    {
        if (skill.PlusHit) return; // Prevent infinite recursion on follow-up
        var target = targets.FirstOrDefault();
        if (target != null && !target.IsDead && target.HP >= 1 && BChar.Battle != null)
        {
            var follow = Skill.TempSkill("Boss_S_Tenshi_1", BChar, BChar.MyTeam);
            BChar.Battle.ForceAction(follow, target, isFollowUp: true);
        }
    }

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        TenkiHelper.AddRandomTenki(BChar, BChar, 1, remainTime: 12);
    }
}

public sealed class Boss_S_Tenshi_2 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var target = targets.FirstOrDefault();
        if (target == null) return;
        int buffCount = target.GetBuffs(GetBuffType.Buff).Count;
        int multPer = (int)(Math.Pow(1.1, buffCount) * 100.0) - 100;
        SkillBasePlus.TargetDamageBase = (int)(BChar.GetStat.Atk * 0.5f * multPer / 100f);
    }

    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        foreach (var b in hit.Buffs.ToList())
        {
            if (!b.IsHide && !b.BuffData.Debuff && b.LifeTime >= 2)
                b.TurnUpdate();
        }
    }
}

public sealed class Boss_S_Tenshi_3 : SkillExtended
{
    public override void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal)
    {
        TenkiHelper.AddRandomTenki(BChar, BChar, 1, remainTime: 12);
    }
}

public sealed class Boss_S_Tenshi_4 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        int removed = 0;
        foreach (var b in BChar.Buffs.ToList())
        {
            if (b.BuffData.Debuff && !b.CantDisable && !b.IsHide && !b.DestroyBuff)
            {
                b.SelfDestroy();
                removed++;
            }
        }
        if (removed > 0)
            TenkiHelper.AddRandomTenki(BChar, BChar, removed, remainTime: 12);
    }
}

public sealed class Boss_S_Tenshi_5 : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        int count = bs.AllyTeam.Skills.Count;
        foreach (var sk in bs.AllyTeam.Skills.ToList())
            bs.AllyTeam.DiscardSkill(sk);
        bs.AllyTeam.Draw(count);
        bs.Log($"比那名居天子震荡手牌：重洗并重抽了 {count} 张技能！");
    }
}
