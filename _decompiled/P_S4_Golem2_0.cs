using GameDataEditor;

public class P_S4_Golem2_0 : Buff
{
	public override void FixedUpdate()
	{
		bool flag = false;
		if (!(BattleSystem.instance != null) || BattleSystem.instance.AllyTeam == null)
		{
			return;
		}
		for (int num = BattleSystem.instance.AllyTeam.Skills.Count - 1; num >= 0; num--)
		{
			if (flag && BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind("SkillExtended_S4_Golem2_Ex_0") != null)
			{
				BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind("SkillExtended_S4_Golem2_Ex_0").SelfDestroy();
			}
			else if (!flag)
			{
				if (BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind("SkillExtended_S4_Golem2_Ex_0") != null)
				{
					flag = true;
				}
				else if (BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind("SkillExtended_S4_Golem2_Ex_0") == null && !BattleSystem.instance.AllyTeam.Skills[num].Master.IsLucyNoC && !BattleSystem.instance.AllyTeam.Skills[num].Master.Dummy)
				{
					BattleSystem.instance.AllyTeam.Skills[num].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S4_Golem2_Ex_0));
					flag = true;
				}
			}
		}
	}
}
