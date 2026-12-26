using System.Collections.Generic;

public class Extended_Priest_3 : PriestPBase
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (PassiveDraw)
		{
			List<BattleChar> list = new List<BattleChar>();
			list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
			list.Remove(Targets[0]);
			if (list.Count >= 1)
			{
				Targets.Add(list.Random(BChar.GetRandomClass().Main));
			}
		}
	}
}
