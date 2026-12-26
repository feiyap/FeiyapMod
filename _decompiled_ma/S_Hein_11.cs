public class S_Hein_11 : Skill_Extended, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		SkillBasePlus.Target_BaseDMG += Dmg;
		if (SkillBasePlus.Target_BaseDMG >= BChar.GetStat.maxhp * 2)
		{
			SkillBasePlus.Target_BaseDMG = BChar.GetStat.maxhp * 2;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", SkillBasePlus.Target_BaseDMG.ToString()).Replace("&b", (BChar.GetStat.maxhp * 2).ToString());
	}
}
