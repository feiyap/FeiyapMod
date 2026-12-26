using System.Collections.Generic;

public class S_Queen_3 : Skill_Extended
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < Targets.Count; i++)
		{
			if (Targets[i].HP >= Targets[i].GetStat.maxhp)
			{
				Targets.RemoveAt(i);
				i--;
			}
		}
		if (Targets.Count == 0)
		{
			Targets.Add(BattleSystem.instance.AllyTeam.DummyChar);
		}
	}
}
