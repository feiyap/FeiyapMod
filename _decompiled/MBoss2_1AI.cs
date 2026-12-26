using System.Collections.Generic;

public class MBoss2_1AI : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		switch (ActionCount)
		{
		case 0:
		{
			List<Skill> list = new List<Skill>();
			list.Add(BChar.Skills[1]);
			list.Add(BChar.Skills[2]);
			return SkillRandomSelect(list);
		}
		case 1:
			if (BattleSystem.instance.TurnNum % 2 == 0)
			{
				return BChar.Skills[0];
			}
			break;
		}
		return base.SkillSelect(ActionCount);
	}
}
