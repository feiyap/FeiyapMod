using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Battle;

public sealed class BuffTagSpec
{
    public string BuffKey { get; set; } = "";
    public BattleChar? User { get; set; }
    public int PlusTagPer { get; set; }
    public int RemainTime { get; set; } = -1;
}

public struct SkillBasePlus
{
    public int TargetDamageBase;
    public int TargetHealBase;
    public int SelfDamageBase;
    public int SelfHealBase;
}

public sealed class SkillParticle
{
    public Skill SkillData { get; }
    public BattleChar UseStatus { get; }
    public List<BattleChar> Targets { get; }
    public bool LastHit { get; set; } = true;

    public SkillParticle(Skill skill, BattleChar user, List<BattleChar> targets)
    {
        SkillData = skill;
        UseStatus = user;
        Targets = targets;
    }
}

public sealed class CastingSkill
{
    public Skill Skill { get; }
    public BattleChar Usestate { get; }
    public BattleChar? Target { get; set; }
    public List<BattleChar> Targets { get; set; } = new();
    public int CastSpeed { get; set; }
    public bool IsEnemy => !Usestate.IsAlly;

    public CastingSkill(Skill skill, BattleChar user, List<BattleChar> targets, int castSpeed)
    {
        Skill = skill;
        Usestate = user;
        Targets = new List<BattleChar>(targets);
        Target = targets.FirstOrDefault();
        CastSpeed = castSpeed;
    }
}

public class SkillExtended
{
    public Skill MySkill { get; internal set; } = null!;
    public BattleChar BChar => MySkill.Master;

    public Stat PlusSkillStat;
    public PerStat PlusSkillPerStat;
    public SkillBasePlus SkillBasePlus;
    public SkillBasePlus SkillBasePlusPreview;

    public int APChange;
    public bool NotCount;
    public bool IgnoreTaunt;
    public bool Disposable;
    public bool IsDamage;
    public bool IsHeal;
    public bool PlusHit;
    public bool NoClone;
    public int PlusTargetDamagePer;
    public int PlusTargetHealPer;
    public int PlusPenetration;
    public bool ForceOverheal;
    public bool PainDamage;

    public List<BuffTagSpec> TargetBuff { get; } = new();
    public List<BuffTagSpec> SelfBuff { get; } = new();

    public virtual void Init() { }
    public virtual void FixedUpdate() { }
    public virtual bool CanSkillEnforce(Skill mainSkill) => true;
    public virtual bool ButtonSelectTerms() => true;
    public virtual bool Terms() => true;

    public virtual void SkillUseSingle(Skill skill, List<BattleChar> targets) { }
    public virtual void SkillUseSingleAfter(Skill skill, List<BattleChar> targets) { }
    public virtual void AttackEffectSingle(BattleChar hit, SkillParticle sp, int dmg, int heal) { }
    public virtual void HandInit() { }
    public virtual string DescExtended(string desc) => desc;

    public virtual SkillExtended Clone()
    {
        var copy = (SkillExtended)MemberwiseClone();
        copy.MySkill = null!;
        return copy;
    }
}

public sealed class Skill
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public SkillData MySkill { get; private set; }
    public BattleChar Master { get; set; }
    public BattleTeam MyTeam { get; set; }
    public List<SkillExtended> AllExtendeds { get; } = new();

    public bool IsNowCasting { get; set; }
    public bool IsCreatedInBattle { get; set; }
    public bool BasicSkill { get; set; }
    public bool PlusHit { get; set; }
    public bool NeverCri { get; set; }
    public bool FreeUse { get; set; }
    public bool Disposable { get; set; }
    public bool Except { get; set; }
    public bool NotCount { get; set; }
    public bool IgnoreTaunt { get; set; }
    public bool AutoDelete { get; set; }
    public bool Track { get; set; }
    public int Counting { get; set; }
    public int APChangeExtra { get; set; }
    public string? OverrideName { get; set; }
    public string? OverrideImageKey { get; set; }
    public string? OverrideTarget { get; set; }

    public string Name => string.IsNullOrEmpty(OverrideName) ? MySkill.Name : OverrideName;
    public string TargetType => string.IsNullOrEmpty(OverrideTarget) ? MySkill.Target : OverrideTarget;
    public bool IsLucySkill => MySkill.IsLucySkill;

    public SkillEffectData? EffectTarget => ModDatabase.Instance.GetSkillEffect(MySkill.EffectTargetKey);
    public SkillEffectData? EffectSelf => ModDatabase.Instance.GetSkillEffect(MySkill.EffectSelfKey);

    public Skill(SkillData data, BattleChar master, BattleTeam team)
    {
        MySkill = data;
        Master = master;
        MyTeam = team;
        Disposable = data.Disposable;
        Except = data.Except;
        NotCount = data.NotCount;
        IgnoreTaunt = data.IgnoreTaunt;
        AutoDelete = data.AutoDelete;
        Track = data.Track;
        Counting = data.Counting;
    }

    public static Skill TempSkill(string key, BattleChar master, BattleTeam? team = null)
    {
        var data = ModDatabase.Instance.GetSkill(key)
            ?? throw new KeyNotFoundException($"Skill '{key}' not found in ModDatabase.");
        var resolvedTeam = team ?? master.MyTeam;
        var sk = new Skill(data, master, resolvedTeam)
        {
            IsCreatedInBattle = true
        };
        foreach (string extName in data.SkillExtended)
        {
            var ext = ContentRegistry.CreateSkillExtended(extName);
            if (ext != null) sk.ExtendedAdd(ext);
        }
        return sk;
    }

    public void ExtendedAdd(SkillExtended ext)
    {
        ext.MySkill = this;
        AllExtendeds.Add(ext);
        ext.Init();
        if (ext.NotCount) NotCount = true;
        if (ext.IgnoreTaunt) IgnoreTaunt = true;
        if (ext.Disposable) Disposable = true;
    }

    public T? ExtendedFind<T>() where T : SkillExtended => AllExtendeds.OfType<T>().FirstOrDefault();

    public SkillExtended? ExtendedFind(string className) =>
        AllExtendeds.FirstOrDefault(e => e.GetType().Name.Equals(className, StringComparison.OrdinalIgnoreCase));

    public void SwapSkillData(string newKey)
    {
        var newData = ModDatabase.Instance.GetSkill(newKey);
        if (newData == null) return;
        MySkill = newData;
        NotCount = newData.NotCount;
        IgnoreTaunt = newData.IgnoreTaunt;
        Disposable = newData.Disposable;
        Except = newData.Except;
        AutoDelete = newData.AutoDelete;
        Counting = newData.Counting;
        Track = newData.Track;
        AllExtendeds.Clear();
        foreach (string extName in newData.SkillExtended)
        {
            var ext = ContentRegistry.CreateSkillExtended(extName);
            if (ext != null) ExtendedAdd(ext);
        }
    }

    public int AP
    {
        get
        {
            if (FreeUse) return 0;
            int cost = MySkill.UseAp + APChangeExtra;
            foreach (var ext in AllExtendeds) cost += ext.APChange;
            // Overload applies to non-Swift non-Lucy ally skills when character has Overload > 0
            if (Master.IsAlly && !IsLucySkill && !EffectiveNotCount && !BasicSkill && Master is BattleAlly ally)
                cost += ally.Overload;
            return Math.Max(0, cost);
        }
    }

    public bool EffectiveNotCount => NotCount || AllExtendeds.Any(e => e.NotCount);
    public bool EffectiveIgnoreTaunt => IgnoreTaunt || AllExtendeds.Any(e => e.IgnoreTaunt) || Master.GetStat.IgnoreTaunt;
    public bool EffectiveDisposable => Disposable || AllExtendeds.Any(e => e.Disposable);

    public bool IsDamage
    {
        get
        {
            if (AllExtendeds.Any(e => e.IsDamage)) return true;
            var ef = EffectTarget;
            if (ef != null && (ef.DmgPer > 0 || ef.DmgBase > 0)) return true;
            return AllExtendeds.Sum(e => e.SkillBasePlus.TargetDamageBase) > 0;
        }
    }

    public bool IsHeal
    {
        get
        {
            if (MySkill.HealSkill || AllExtendeds.Any(e => e.IsHeal)) return true;
            var ef = EffectTarget;
            if (ef != null && (ef.HealPer > 0 || ef.HealBase > 0)) return true;
            return AllExtendeds.Sum(e => e.SkillBasePlus.TargetHealBase) > 0;
        }
    }

    public int TargetDamage
    {
        get
        {
            var ef = EffectTarget;
            float dmgPer = (ef?.DmgPer ?? 0) + AllExtendeds.Sum(e => e.PlusTargetDamagePer);
            int dmgBase = (ef?.DmgBase ?? 0) + AllExtendeds.Sum(e => e.SkillBasePlus.TargetDamageBase);
            if (dmgPer <= 0 && dmgBase <= 0) return 0;

            float atk = Master.GetStat.Atk + AllExtendeds.Sum(e => e.PlusSkillStat.Atk);
            float val = BattleMath.PerToNum(atk, dmgPer) + dmgBase;

            int perBonus = Master.GetPerStat.Damage + AllExtendeds.Sum(e => e.PlusSkillPerStat.Damage);
            if (perBonus != 0)
                val += BattleMath.PerToNum(val, perBonus);

            return Math.Max(0, (int)MathF.Round(val));
        }
    }

    public int TargetHeal
    {
        get
        {
            var ef = EffectTarget;
            float healPer = (ef?.HealPer ?? 0) + AllExtendeds.Sum(e => e.PlusTargetHealPer);
            int healBase = (ef?.HealBase ?? 0) + AllExtendeds.Sum(e => e.SkillBasePlus.TargetHealBase);
            if (healPer <= 0 && healBase <= 0) return 0;

            float reg = Master.GetStat.Reg + AllExtendeds.Sum(e => e.PlusSkillStat.Reg);
            float val = BattleMath.PerToNum(reg, healPer) + healBase;

            int perBonus = Master.GetPerStat.Heal + AllExtendeds.Sum(e => e.PlusSkillPerStat.Heal);
            if (perBonus != 0)
                val += BattleMath.PerToNum(val, perBonus);

            return Math.Max(0, (int)MathF.Round(val));
        }
    }

    public int GetCriPer(BattleChar target)
    {
        int cri = (int)MathF.Round(Master.GetStat.Cri + (EffectTarget?.Cri ?? 0) + AllExtendeds.Sum(e => e.PlusSkillStat.Cri) + target.GetStat.CriHit);
        return Math.Clamp(cri, 0, 100);
    }

    public int GetHitPer(BattleChar target)
    {
        if (MySkill.NODOD || Master.GetStat.HitMaximum || TargetType.Contains("ally") || TargetType == "self")
            return 100;
        if (target.GetStat.PerfectDodge) return 0;
        float hit = Master.GetStat.Hit + AllExtendeds.Sum(e => e.PlusSkillStat.Hit) + ((EffectTarget?.Hit ?? 100) - 100) - target.GetStat.Dod;
        return Math.Clamp((int)MathF.Round(hit), 0, 100);
    }

    public int GetPenetration() => AllExtendeds.Sum(e => e.PlusPenetration);

    public string GetResolvedDescription()
    {
        string desc = MySkill.Description;
        foreach (var ext in AllExtendeds)
            desc = ext.DescExtended(desc);
        return desc;
    }

    public Skill CloneSkill(bool keepExtended = true)
    {
        var copy = new Skill(MySkill, Master, MyTeam)
        {
            IsCreatedInBattle = true,
            Disposable = Disposable,
            Except = Except,
            NotCount = NotCount,
            IgnoreTaunt = IgnoreTaunt,
            AutoDelete = AutoDelete,
            Counting = Counting,
            Track = Track,
            APChangeExtra = APChangeExtra,
            OverrideName = OverrideName,
            OverrideImageKey = OverrideImageKey,
            OverrideTarget = OverrideTarget
        };
        if (keepExtended)
        {
            foreach (var ext in AllExtendeds)
            {
                if (!ext.NoClone) copy.ExtendedAdd(ext.Clone());
            }
        }
        return copy;
    }
}
