using GameDataEditor;

public class B_Trisha_8_S : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.4f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!(BattleSystem.instance != null) || BattleSystem.instance.AllyTeam == null)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("Trisha_8_Ex") == null; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("Trisha_8_Ex") == null)
			{
				Trisha_8_Ex trisha_8_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Trisha_8_Ex) as Trisha_8_Ex;
				trisha_8_Ex.User = BChar;
				BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(trisha_8_Ex);
				break;
			}
		}
	}
}
