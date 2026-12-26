using GameDataEditor;

public class SkillEn_Control_0 : Skill_Extended, IP_DamageChange_sumoperation
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsDamage)
		{
			return base.CanSkillEnforce(MainSkill);
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		IgnoreTaunt = true;
		OnePassive = true;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		OnePassive = true;
		if (Target.BuffFind(GDEItemKeys.Buff_B_Control_P))
		{
			PlusDamage = BattleChar.CalculationResult(Damage, 30, 0);
		}
	}
}
