public class S_Momori_2 : Skill_Momori, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override string DescExtended(string desc)
	{
		int nowDamage = GetNowDamage();
		return base.DescExtended(desc).Replace("&a", nowDamage.ToString()).Replace("&b", ((int)((float)BChar.GetStat.maxhp * 1f)).ToString());
	}

	public int GetNowDamage()
	{
		int num = (int)((float)GetMomoriPDamage() * 1.5f);
		if ((int)((float)BChar.GetStat.maxhp * 1f) <= num)
		{
			num = (int)((float)BChar.GetStat.maxhp * 1f);
		}
		return num;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (Target is BattleEnemy && (Target as BattleEnemy).istaunt)
		{
			PlusDamage = GetNowDamage();
		}
		else
		{
			PlusDamage = 0;
		}
	}
}
