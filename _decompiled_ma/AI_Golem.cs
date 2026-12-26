public class AI_Golem : AI
{
	public override void Update()
	{
		base.Update();
	}

	public override Skill SkillSelect(int ActionCount)
	{
		foreach (Skill skill in BChar.BattleInfo.AllyTeam.Skills)
		{
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				if (allExtended is Extended_Golem_P_0)
				{
					return BChar.Skills[3];
				}
			}
		}
		if (RandomManager.RandomInt(BChar.GetRandomClass().SkillSelect, 0, 2) == 0)
		{
			return BChar.Skills[1];
		}
		return BChar.Skills[2];
	}
}
