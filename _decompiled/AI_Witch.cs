public class AI_Witch : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			return BChar.Skills[0];
		}
		if (BattleSystem.instance.EnemyList.Count > 1)
		{
			return BChar.Skills[1];
		}
		return base.SkillSelect(ActionCount);
	}
}
