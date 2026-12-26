using GameDataEditor;

public class SkillEn_Sizz_0 : Skill_Extended, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsDamage)
		{
			return true;
		}
		return false;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		SkillBasePlus.Target_BaseDMG = 0;
		if (BChar.BuffFind(GDEItemKeys.Buff_P_Sizz_0) || BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
		{
			PlusDamage = BattleChar.CalculationResult(Damage, 25, 0);
		}
	}
}
