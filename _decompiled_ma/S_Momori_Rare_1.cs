using System.Collections;
using System.Collections.Generic;

public class S_Momori_Rare_1 : Skill_Momori, IP_DamageChange_sumoperation
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)GetMomoriPDamage() * 2f)).ToString());
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		PlusDamage = (int)((float)GetMomoriPDamage() * 2f);
	}

	public override bool Terms()
	{
		if (GetMomoriPDamage() >= 1)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Delete());
	}

	public IEnumerator Delete()
	{
		List<S_Momori_P> momoriPskill = GetMomoriPskill();
		int num = 0;
		if (num < momoriPskill.Count)
		{
			momoriPskill[num].SaveDMG = 0;
			momoriPskill[num].MySkill.MyButton.Waste();
		}
		yield return null;
	}
}
