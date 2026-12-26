using GameDataEditor;

public class P_S4_Golem_0 : Buff
{
	public override void FixedUpdate()
	{
		if (!(BattleSystem.instance != null) || BattleSystem.instance.AllyTeam == null)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("SkillExtended_S4_Golem_Ex_0") == null; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("SkillExtended_S4_Golem_Ex_0") == null && !BattleSystem.instance.AllyTeam.Skills[i].Master.IsLucyNoC && !BattleSystem.instance.AllyTeam.Skills[i].Master.Dummy)
			{
				BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S4_Golem_Ex_0));
				break;
			}
		}
	}
}
