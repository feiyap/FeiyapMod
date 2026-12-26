public class SkillEn_Joey1 : Skill_Extended, IP_DamageChange_sumoperation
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
		int num = 0;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			num += aliveChar.GetBuffs(BattleChar.GETBUFFTYPE.BUFF, IsDisable: false).Count;
		}
		num *= 4;
		if (num >= 40)
		{
			num = 40;
		}
		PlusDamage = BattleChar.CalculationResult(Damage, num, 0);
	}
}
