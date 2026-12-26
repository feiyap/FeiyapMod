using GameDataEditor;

public class B_HypnosisClown_P : Buff, IP_PlayerTurn
{
	public bool State;

	public void Turn()
	{
		State = !State;
	}

	public override void FixedUpdate()
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (State)
			{
				if (i % 2 == 0 && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_HypnosisClown_Ex) == null)
				{
					((HypnosisClown_Ex)BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_HypnosisClown_Ex))).MainBuff = this;
				}
			}
			else if (i % 2 != 0 && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_HypnosisClown_Ex) == null)
			{
				((HypnosisClown_Ex)BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_HypnosisClown_Ex))).MainBuff = this;
			}
		}
	}
}
