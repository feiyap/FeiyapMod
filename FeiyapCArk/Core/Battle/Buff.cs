using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Battle;

public sealed class StackBuff
{
    public int RemainTime;
    public BattleChar Usestate;

    public StackBuff(int remainTime, BattleChar usestate)
    {
        RemainTime = remainTime;
        Usestate = usestate;
    }
}

public class Buff
{
    public BuffData BuffData { get; internal set; } = new();
    public BattleChar BChar { get; internal set; } = null!;
    public BattleChar Usestate => StackInfo.Count > 0 ? StackInfo[^1].Usestate : _fallbackUser;
    private BattleChar _fallbackUser = null!;

    public List<StackBuff> StackInfo { get; } = new();
    public int StackNum => StackInfo.Count;
    public int MaxStack => Math.Max(1, BuffData.MaxStack);

    public Stat PlusStat;
    public PerStat PlusPerStat;
    public int BarrierHP;
    public bool IsHide;
    public bool DestroyBuff;
    public bool View => !IsHide && !DestroyBuff;
    public bool CantDisable => BuffData.CantDisable;

    public int LifeTime
    {
        get => StackInfo.Count > 0 ? StackInfo.Max(s => s.RemainTime) : BuffData.LifeTime;
        set
        {
            foreach (var s in StackInfo) s.RemainTime = value;
        }
    }

    internal void Setup(BuffData data, BattleChar owner, BattleChar user, int remainTime = -1)
    {
        BuffData = data;
        BChar = owner;
        _fallbackUser = user;
        IsHide = data.Hide;
        int rt = remainTime >= 0 ? remainTime : data.LifeTime;
        StackInfo.Clear();
        StackInfo.Add(new StackBuff(rt, user));
    }

    public virtual void Init() { }
    public virtual void BuffOne() { }
    public virtual void BuffStat() { }
    public virtual void FixedUpdate() { }
    public virtual void SelfdestroyPlus() { }

    public virtual string DescExtended() => BuffData.Description;

    public void AddStack(BattleChar user, int remainTime = -1)
    {
        int rt = remainTime >= 0 ? remainTime : BuffData.LifeTime;
        if (StackInfo.Count < MaxStack)
        {
            StackInfo.Add(new StackBuff(rt, user));
        }
        else if (StackInfo.Count > 0)
        {
            // Refresh oldest stack
            StackInfo.RemoveAt(0);
            StackInfo.Add(new StackBuff(rt, user));
        }
        BuffStat();
    }

    public void TurnUpdate()
    {
        if (DestroyBuff) return;

        // Apply Tick effect (DoT / HoT) per stack
        if (!string.IsNullOrEmpty(BuffData.TickKey))
        {
            var tick = ModDatabase.Instance.GetSkillEffect(BuffData.TickKey);
            if (tick != null)
            {
                BattleChar source = Usestate ?? BChar;
                int stacks = Math.Max(1, StackNum);
                if (tick.DmgPer > 0 || tick.DmgBase > 0)
                {
                    int raw = (int)(BattleMath.PerToNum(source.GetStat.Atk, tick.DmgPer) + tick.DmgBase) * stacks;
                    if (raw > 0)
                    {
                        int dealt = BChar.Damage(source, raw, cri: false, pain: true);
                        OnTickDamage(source, dealt);
                    }
                }
                if (tick.HealPer > 0 || tick.HealBase > 0)
                {
                    int raw = (int)(BattleMath.PerToNum(source.GetStat.Reg, tick.HealPer) + tick.HealBase) * stacks;
                    if (raw > 0)
                        BChar.Heal(source, raw, cri: false, force: tick.ForceHeal);
                }
            }
        }

        OnTurnTick();

        if (DestroyBuff) return;

        // Decrement finite stack lifetimes (LifeTime == 0 means permanent until removed)
        if (BuffData.LifeTime > 0 || StackInfo.Any(s => s.RemainTime > 0))
        {
            for (int i = StackInfo.Count - 1; i >= 0; i--)
            {
                if (StackInfo[i].RemainTime > 0)
                {
                    StackInfo[i].RemainTime--;
                    if (StackInfo[i].RemainTime <= 0)
                        StackInfo.RemoveAt(i);
                }
            }
            if (StackInfo.Count == 0)
                SelfDestroy();
            else
                BuffStat();
        }
    }

    protected virtual void OnTickDamage(BattleChar source, int dealtDamage) { }
    protected virtual void OnTurnTick() { }

    public void SelfStackDestroy()
    {
        if (StackInfo.Count > 1)
        {
            StackInfo.RemoveAt(0);
            BuffStat();
        }
        else
        {
            SelfDestroy();
        }
    }

    public void SelfDestroy(bool noEvent = false)
    {
        if (DestroyBuff) return;
        DestroyBuff = true;
        if (!noEvent) SelfdestroyPlus();
        BChar?.RemoveBuffInternal(this);
    }
}

public class B_Taunt : Buff
{
    public override void Init()
    {
        base.Init();
        PlusStat.AggroPer = 200;
    }
}

public class B_Common_Stun : Buff
{
    public override void Init()
    {
        base.Init();
        PlusStat.Stun = true;
    }
}

public class B_Common_Barrier : Buff
{
    public override void Init()
    {
        base.Init();
        if (BarrierHP <= 0) BarrierHP = 10;
    }
}
