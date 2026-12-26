public class SkillEn_Joey_0 : Skill_Extended, IP_DamageChange_sumoperation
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
		if (Target.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false).Count >= 1)
		{
			PlusDamage = BattleChar.CalculationResult(Damage, 25, 0);
		}
	}
}
