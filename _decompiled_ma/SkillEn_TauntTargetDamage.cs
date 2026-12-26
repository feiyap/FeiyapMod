public class SkillEn_TauntTargetDamage : Skill_Extended, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP <= 2 && MainSkill.IsDamage)
		{
			return true;
		}
		return false;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		SkillBasePlus.Target_BaseDMG = 0;
		if (Target is BattleEnemy && (Target as BattleEnemy).istaunt)
		{
			PlusDamage = BattleChar.CalculationResult(Damage, 20, 0);
		}
	}
}
