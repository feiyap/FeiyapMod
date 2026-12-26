using System;

[Serializable]
public class Stat
{
	public int maxhp;

	public float atk;

	public float def;

	public float cri;

	public float dod;

	public float hit;

	public float reg;

	public int spd;

	public float RES_DOT;

	public float RES_CC;

	public float RES_DEBUFF;

	public float HIT_DOT;

	public float HIT_CC;

	public float HIT_DEBUFF;

	public float PlusCriHeal;

	public float PlusCriDmg;

	public float HEALTaken;

	public int AggroPer;

	public float Penetration;

	public float DMGTaken;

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

	public int crihit;

	public int CRIGetDMG;

	public bool HitMaximum;

	public bool IgnoreTaunt_EnemySelf;

	public bool IgnoreTaunt;

	public bool HideHP;

	public bool CantOverHealing;

	public bool CantHeal;

	public PlusMP PlusMPUse = new PlusMP();

	public bool invincibility;

	public void Init()
	{
		maxhp = 0;
		atk = 0f;
		def = 0f;
		cri = 0f;
		dod = 0f;
		hit = 0f;
		reg = 0f;
		spd = 0;
		CRIGetDMG = 0;
		PlusCriDmg = 0f;
		PlusCriHeal = 0f;
		HEALTaken = 0f;
		AggroPer = 0;
		Penetration = 0f;
		DMGTaken = 0f;
		RES_CC = 0f;
		RES_DEBUFF = 0f;
		RES_DOT = 0f;
		HIT_CC = 0f;
		HIT_DEBUFF = 0f;
		HIT_DOT = 0f;
		PlusDraw = 0;
		PlusDiscard = 0;
		DeadImmune = 0;
		PlusMPUse.PlusMP_UsedDeck = 0;
		PlusMPUse.PlusMP_Fixed = 0;
		PlusMPUse.PlusMP_Skills = 0;
		PlusMPUse.PlusMP_Deck = 0;
		PlusMPUse.PlusMP_OnlyHand = 0;
		crihit = 0;
		MPR = 0;
		Stun = false;
		Vanish = false;
		PerfectDodge = false;
		Strength = false;
		Weak = false;
		PerfectShield = false;
		HitMaximum = false;
		invincibility = false;
		IgnoreTaunt_EnemySelf = false;
		IgnoreTaunt = false;
		HideHP = false;
		CantOverHealing = false;
		CantHeal = false;
	}

	public static Stat operator +(Stat A, Stat B)
	{
		Stat stat = (Stat)A.Clone(null);
		stat.maxhp += B.maxhp;
		stat.atk += B.atk;
		stat.def += B.def;
		stat.cri += B.cri;
		stat.dod += B.dod;
		stat.hit += B.hit;
		stat.reg += B.reg;
		stat.spd += B.spd;
		stat.CRIGetDMG += B.CRIGetDMG;
		stat.PlusCriDmg += B.PlusCriDmg;
		stat.PlusCriHeal += B.PlusCriHeal;
		stat.HEALTaken += B.HEALTaken;
		stat.AggroPer += B.AggroPer;
		stat.Penetration += B.Penetration;
		stat.DMGTaken += B.DMGTaken;
		stat.RES_CC += B.RES_CC;
		stat.RES_DEBUFF += B.RES_DEBUFF;
		stat.RES_DOT += B.RES_DOT;
		stat.HIT_CC += B.HIT_CC;
		stat.HIT_DEBUFF += B.HIT_DEBUFF;
		stat.HIT_DOT += B.HIT_DOT;
		stat.PlusDraw += B.PlusDraw;
		stat.PlusDiscard += B.PlusDiscard;
		stat.DeadImmune += B.DeadImmune;
		stat.PlusMPUse += B.PlusMPUse;
		stat.crihit += B.crihit;
		stat.MPR += B.MPR;
		if (B.Stun)
		{
			stat.Stun = true;
		}
		if (B.Vanish)
		{
			stat.Vanish = true;
		}
		if (B.PerfectDodge)
		{
			stat.PerfectDodge = true;
		}
		if (B.Strength)
		{
			stat.Strength = true;
		}
		if (B.Weak)
		{
			stat.Weak = true;
		}
		if (B.PerfectShield)
		{
			stat.PerfectShield = true;
		}
		if (B.HitMaximum)
		{
			stat.HitMaximum = true;
		}
		if (B.invincibility)
		{
			stat.invincibility = true;
		}
		if (B.IgnoreTaunt_EnemySelf)
		{
			stat.IgnoreTaunt_EnemySelf = true;
		}
		if (B.IgnoreTaunt)
		{
			stat.IgnoreTaunt = true;
		}
		if (B.HideHP)
		{
			stat.HideHP = true;
		}
		if (B.CantOverHealing)
		{
			stat.CantOverHealing = true;
		}
		if (B.CantHeal)
		{
			stat.CantHeal = true;
		}
		return stat;
	}

	public static Stat operator -(Stat A, Stat B)
	{
		Stat obj = (Stat)A.Clone(null);
		obj.maxhp -= B.maxhp;
		obj.atk -= B.atk;
		obj.def -= B.def;
		obj.cri -= B.cri;
		obj.dod -= B.dod;
		obj.hit -= B.hit;
		obj.reg -= B.reg;
		obj.spd -= B.spd;
		obj.CRIGetDMG -= B.CRIGetDMG;
		obj.PlusCriDmg -= B.PlusCriDmg;
		obj.PlusCriHeal -= B.PlusCriHeal;
		obj.HEALTaken -= B.HEALTaken;
		obj.AggroPer -= B.AggroPer;
		obj.Penetration -= B.Penetration;
		obj.DMGTaken -= B.DMGTaken;
		obj.RES_CC -= B.RES_CC;
		obj.RES_DEBUFF -= B.RES_DEBUFF;
		obj.RES_DOT -= B.RES_DOT;
		obj.HIT_CC -= B.HIT_CC;
		obj.HIT_DEBUFF -= B.HIT_DEBUFF;
		obj.HIT_DOT -= B.HIT_DOT;
		obj.PlusDraw -= B.PlusDraw;
		obj.PlusDiscard -= B.PlusDiscard;
		obj.DeadImmune -= B.DeadImmune;
		obj.PlusMPUse -= B.PlusMPUse;
		obj.crihit -= B.crihit;
		obj.MPR -= B.MPR;
		return obj;
	}

	public static Stat Statmultiplication(Stat A, float Num)
	{
		Stat obj = (Stat)A.Clone(null);
		obj.maxhp = (int)((float)obj.maxhp * Num);
		obj.atk *= Num;
		obj.def *= Num;
		obj.cri *= Num;
		obj.dod *= Num;
		obj.hit *= Num;
		obj.reg *= Num;
		obj.spd = (int)((float)obj.maxhp * Num);
		obj.CRIGetDMG = (int)((float)obj.CRIGetDMG * Num);
		obj.PlusCriDmg *= Num;
		obj.PlusCriHeal *= Num;
		obj.HEALTaken *= Num;
		obj.AggroPer = (int)((float)obj.AggroPer * Num);
		obj.Penetration *= Num;
		obj.DMGTaken *= Num;
		obj.RES_CC *= Num;
		obj.RES_DEBUFF *= Num;
		obj.RES_DOT *= Num;
		obj.HIT_CC *= Num;
		obj.HIT_DEBUFF *= Num;
		obj.HIT_DOT *= Num;
		obj.PlusDraw = (int)((float)obj.PlusDraw * Num);
		obj.PlusDiscard = (int)((float)obj.PlusDiscard * Num);
		obj.DeadImmune = (int)((float)obj.DeadImmune * Num);
		obj.PlusMPUse = PlusMP.Statmultiplication(obj.PlusMPUse, Num);
		obj.crihit = (int)((float)obj.crihit * Num);
		obj.MPR = (int)((float)obj.MPR * Num);
		return obj;
	}

	public void StatChange(STATS InputStat, int Num)
	{
		switch (InputStat)
		{
		case STATS.ATK:
			atk += Num;
			break;
		case STATS.DEF:
			def += Num;
			break;
		case STATS.CRI:
			cri += Num;
			break;
		case STATS.DOD:
			dod += Num;
			break;
		case STATS.HIT:
			hit += Num;
			break;
		case STATS.REG:
			reg += Num;
			break;
		}
	}

	public object Clone(Stat Destination)
	{
		if (Destination == null)
		{
			Destination = new Stat();
		}
		Destination.maxhp = maxhp;
		Destination.atk = atk;
		Destination.def = def;
		Destination.cri = cri;
		Destination.dod = dod;
		Destination.hit = hit;
		Destination.reg = reg;
		Destination.spd = spd;
		Destination.CRIGetDMG = CRIGetDMG;
		Destination.PlusCriDmg = PlusCriDmg;
		Destination.PlusCriHeal = PlusCriHeal;
		Destination.HEALTaken = HEALTaken;
		Destination.AggroPer = AggroPer;
		Destination.Penetration = Penetration;
		Destination.DMGTaken = DMGTaken;
		Destination.RES_CC = RES_CC;
		Destination.RES_DEBUFF = RES_DEBUFF;
		Destination.RES_DOT = RES_DOT;
		Destination.HIT_CC = HIT_CC;
		Destination.HIT_DEBUFF = HIT_DEBUFF;
		Destination.HIT_DOT = HIT_DOT;
		Destination.PlusDraw = PlusDraw;
		Destination.PlusDiscard = PlusDiscard;
		Destination.DeadImmune = DeadImmune;
		Destination.PlusMPUse = PlusMPUse.Clone();
		Destination.crihit = crihit;
		Destination.MPR = MPR;
		Destination.Stun = Stun;
		Destination.Vanish = Vanish;
		Destination.PerfectDodge = PerfectDodge;
		Destination.Strength = Strength;
		Destination.Weak = Weak;
		Destination.PerfectShield = PerfectShield;
		Destination.HitMaximum = HitMaximum;
		Destination.invincibility = invincibility;
		Destination.IgnoreTaunt_EnemySelf = IgnoreTaunt_EnemySelf;
		Destination.IgnoreTaunt = IgnoreTaunt;
		Destination.HideHP = HideHP;
		Destination.CantOverHealing = CantOverHealing;
		Destination.CantHeal = CantHeal;
		return Destination;
	}

	public void AddInPlace(Stat B)
	{
		maxhp += B.maxhp;
		atk += B.atk;
		def += B.def;
		cri += B.cri;
		dod += B.dod;
		hit += B.hit;
		reg += B.reg;
		spd += B.spd;
		CRIGetDMG += B.CRIGetDMG;
		PlusCriDmg += B.PlusCriDmg;
		PlusCriHeal += B.PlusCriHeal;
		HEALTaken += B.HEALTaken;
		AggroPer += B.AggroPer;
		Penetration += B.Penetration;
		DMGTaken += B.DMGTaken;
		RES_CC += B.RES_CC;
		RES_DEBUFF += B.RES_DEBUFF;
		RES_DOT += B.RES_DOT;
		HIT_CC += B.HIT_CC;
		HIT_DEBUFF += B.HIT_DEBUFF;
		HIT_DOT += B.HIT_DOT;
		PlusDraw += B.PlusDraw;
		PlusDiscard += B.PlusDiscard;
		DeadImmune += B.DeadImmune;
		PlusMPUse += B.PlusMPUse;
		crihit += B.crihit;
		MPR += B.MPR;
		if (B.Stun)
		{
			Stun = true;
		}
		if (B.Vanish)
		{
			Vanish = true;
		}
		if (B.PerfectDodge)
		{
			PerfectDodge = true;
		}
		if (B.Strength)
		{
			Strength = true;
		}
		if (B.Weak)
		{
			Weak = true;
		}
		if (B.PerfectShield)
		{
			PerfectShield = true;
		}
		if (B.HitMaximum)
		{
			HitMaximum = true;
		}
		if (B.invincibility)
		{
			invincibility = true;
		}
		if (B.IgnoreTaunt_EnemySelf)
		{
			IgnoreTaunt_EnemySelf = true;
		}
		if (B.IgnoreTaunt)
		{
			IgnoreTaunt = true;
		}
		if (B.HideHP)
		{
			HideHP = true;
		}
		if (B.CantOverHealing)
		{
			CantOverHealing = true;
		}
		if (B.CantHeal)
		{
			CantHeal = true;
		}
	}

	public void SubtractInPlace(Stat B)
	{
		maxhp -= B.maxhp;
		atk -= B.atk;
		def -= B.def;
		cri -= B.cri;
		dod -= B.dod;
		hit -= B.hit;
		reg -= B.reg;
		spd -= B.spd;
		CRIGetDMG -= B.CRIGetDMG;
		PlusCriDmg -= B.PlusCriDmg;
		PlusCriHeal -= B.PlusCriHeal;
		HEALTaken -= B.HEALTaken;
		AggroPer -= B.AggroPer;
		Penetration -= B.Penetration;
		DMGTaken -= B.DMGTaken;
		RES_CC -= B.RES_CC;
		RES_DEBUFF -= B.RES_DEBUFF;
		RES_DOT -= B.RES_DOT;
		HIT_CC -= B.HIT_CC;
		HIT_DEBUFF -= B.HIT_DEBUFF;
		HIT_DOT -= B.HIT_DOT;
		PlusDraw -= B.PlusDraw;
		PlusDiscard -= B.PlusDiscard;
		DeadImmune -= B.DeadImmune;
		PlusMPUse -= B.PlusMPUse;
		crihit -= B.crihit;
		MPR -= B.MPR;
	}
}
