public class Extended_SilverStein_1 : Skill_Extended, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 33f)).ToString()).Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.atk, 33f) - (int)Misc.PerToNum(BChar.GetStat.atk, 25f)).ToString());
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		SkillBasePlus.Target_BaseDMG = 0;
		if (Target is BattleEnemy && (Target as BattleEnemy).istaunt)
		{
			PlusDamage = BattleChar.CalculationResult(BChar.Info.get_stat.atk, 33, 0);
		}
	}
}
