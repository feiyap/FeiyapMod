public class SR_Blade : AI
{
	public int PatturnNum;

	public override Skill SkillSelect(int ActionCount)
	{
		if (ActionCount == 0)
		{
			if (PatturnNum == 0)
			{
				PatturnNum = 1;
				return BChar.Skills[0];
			}
			PatturnNum = 0;
			return BChar.Skills[1];
		}
		if (BattleSystem.instance.EnemyList.Count > 1)
		{
			return BChar.Skills[2];
		}
		if (PatturnNum == 0)
		{
			PatturnNum = 1;
			return BChar.Skills[0];
		}
		PatturnNum = 0;
		return BChar.Skills[1];
	}
}
