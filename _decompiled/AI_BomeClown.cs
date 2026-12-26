public class AI_BomeClown : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		switch (ActionCount)
		{
		case 0:
			if (BattleSystem.instance.EnemyList.Count <= 2 && (BattleSystem.instance.TurnNum == 1 || BattleSystem.instance.TurnNum == 4 || BattleSystem.instance.TurnNum == 7))
			{
				return BChar.Skills[1];
			}
			return BChar.Skills[2];
		case 1:
		case 2:
			return BChar.Skills[0];
		default:
			return base.SkillSelect(ActionCount);
		}
	}
}
