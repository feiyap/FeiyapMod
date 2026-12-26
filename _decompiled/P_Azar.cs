using GameDataEditor;

public class P_Azar : Passive_Char, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		Azar_Ex_0 azar_Ex_ = Skill_Extended.DataToExtended(new GDESkillExtendedData(GDEItemKeys.SkillExtended_Azar_Ex_0)) as Azar_Ex_0;
		azar_Ex_.MasterChar = BChar;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind(GDEItemKeys.SkillExtended_Azar_Ex_0) == null)
			{
				BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(azar_Ex_);
				break;
			}
		}
	}
}
