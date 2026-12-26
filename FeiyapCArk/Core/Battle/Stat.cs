namespace FeiyapCArk.Core.Battle;

/// <summary>
/// Faithful Chrono Ark Stat block (additive flat stats and percentage modifiers).
/// </summary>
public struct Stat
{
    public int MaxHP;
    public float Atk;
    public float Def;
    public float Cri;
    public float Dod;
    public float Hit;
    public float Reg;
    public int Spd;

    public float ResDot;
    public float ResCC;
    public float ResDebuff;
    public float HitDot;
    public float HitCC;
    public float HitDebuff;

    public float PlusCriHeal;
    public float PlusCriDmg;
    public float HealTaken;
    public int AggroPer;
    public float Penetration;
    public float DmgTaken;

    public bool Vanish;
    public bool Stun;
    public bool PerfectDodge;
    public int PlusDraw;
    public int PlusDiscard;
    public int MPR;
    public bool Strength;
    public bool Weak;
    public int DeadImmune;
    public bool PerfectShield;
    public int CriHit;
    public int CriGetDmg;
    public bool HitMaximum;
    public bool IgnoreTaunt;
    public bool CantOverHealing;
    public bool CantHeal;
    public bool Invincibility;

    public static Stat operator +(Stat a, Stat b)
    {
        return new Stat
        {
            MaxHP = a.MaxHP + b.MaxHP,
            Atk = a.Atk + b.Atk,
            Def = a.Def + b.Def,
            Cri = a.Cri + b.Cri,
            Dod = a.Dod + b.Dod,
            Hit = a.Hit + b.Hit,
            Reg = a.Reg + b.Reg,
            Spd = a.Spd + b.Spd,
            ResDot = a.ResDot + b.ResDot,
            ResCC = a.ResCC + b.ResCC,
            ResDebuff = a.ResDebuff + b.ResDebuff,
            HitDot = a.HitDot + b.HitDot,
            HitCC = a.HitCC + b.HitCC,
            HitDebuff = a.HitDebuff + b.HitDebuff,
            PlusCriHeal = a.PlusCriHeal + b.PlusCriHeal,
            PlusCriDmg = a.PlusCriDmg + b.PlusCriDmg,
            HealTaken = a.HealTaken + b.HealTaken,
            AggroPer = a.AggroPer + b.AggroPer,
            Penetration = a.Penetration + b.Penetration,
            DmgTaken = a.DmgTaken + b.DmgTaken,
            Vanish = a.Vanish || b.Vanish,
            Stun = a.Stun || b.Stun,
            PerfectDodge = a.PerfectDodge || b.PerfectDodge,
            PlusDraw = a.PlusDraw + b.PlusDraw,
            PlusDiscard = a.PlusDiscard + b.PlusDiscard,
            MPR = a.MPR + b.MPR,
            Strength = a.Strength || b.Strength,
            Weak = a.Weak || b.Weak,
            DeadImmune = a.DeadImmune + b.DeadImmune,
            PerfectShield = a.PerfectShield || b.PerfectShield,
            CriHit = a.CriHit + b.CriHit,
            CriGetDmg = a.CriGetDmg + b.CriGetDmg,
            HitMaximum = a.HitMaximum || b.HitMaximum,
            IgnoreTaunt = a.IgnoreTaunt || b.IgnoreTaunt,
            CantOverHealing = a.CantOverHealing || b.CantOverHealing,
            CantHeal = a.CantHeal || b.CantHeal,
            Invincibility = a.Invincibility || b.Invincibility,
        };
    }

    public static Stat operator *(Stat s, int stacks)
    {
        if (stacks <= 1) return s;
        return new Stat
        {
            MaxHP = s.MaxHP * stacks,
            Atk = s.Atk * stacks,
            Def = s.Def * stacks,
            Cri = s.Cri * stacks,
            Dod = s.Dod * stacks,
            Hit = s.Hit * stacks,
            Reg = s.Reg * stacks,
            Spd = s.Spd * stacks,
            ResDot = s.ResDot * stacks,
            ResCC = s.ResCC * stacks,
            ResDebuff = s.ResDebuff * stacks,
            HitDot = s.HitDot * stacks,
            HitCC = s.HitCC * stacks,
            HitDebuff = s.HitDebuff * stacks,
            PlusCriHeal = s.PlusCriHeal * stacks,
            PlusCriDmg = s.PlusCriDmg * stacks,
            HealTaken = s.HealTaken * stacks,
            AggroPer = s.AggroPer * stacks,
            Penetration = s.Penetration * stacks,
            DmgTaken = s.DmgTaken * stacks,
            Vanish = s.Vanish,
            Stun = s.Stun,
            PerfectDodge = s.PerfectDodge,
            PlusDraw = s.PlusDraw * stacks,
            PlusDiscard = s.PlusDiscard * stacks,
            MPR = s.MPR * stacks,
            Strength = s.Strength,
            Weak = s.Weak,
            DeadImmune = s.DeadImmune * stacks,
            PerfectShield = s.PerfectShield,
            CriHit = s.CriHit * stacks,
            CriGetDmg = s.CriGetDmg * stacks,
            HitMaximum = s.HitMaximum,
            IgnoreTaunt = s.IgnoreTaunt,
            CantOverHealing = s.CantOverHealing,
            CantHeal = s.CantHeal,
            Invincibility = s.Invincibility,
        };
    }
}

/// <summary>
/// Percentage-based multipliers applied after flat Stat aggregation (Chrono Ark PlusPerStat).
/// </summary>
public struct PerStat
{
    public int MaxHP;
    public int Damage;
    public int Heal;

    public static PerStat operator +(PerStat a, PerStat b) => new()
    {
        MaxHP = a.MaxHP + b.MaxHP,
        Damage = a.Damage + b.Damage,
        Heal = a.Heal + b.Heal
    };

    public static PerStat operator *(PerStat a, int stacks) => stacks <= 1 ? a : new()
    {
        MaxHP = a.MaxHP * stacks,
        Damage = a.Damage * stacks,
        Heal = a.Heal * stacks
    };
}

public static class BattleMath
{
    /// <summary>Chrono Ark Misc.PerToNum(num, per) => num * per / 100f</summary>
    public static float PerToNum(float num, float per) => num * (per / 100f);

    /// <summary>Chrono Ark Misc.NumToPer(baseVal, part) => part / baseVal * 100f</summary>
    public static float NumToPer(float baseVal, float part) => baseVal == 0 ? 0 : (part / baseVal) * 100f;
}
