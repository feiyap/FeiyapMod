using System.Collections.Generic;

public class Extended_LucyD_4 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(MySkill.Master.MyTeam.Skills);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == SkillD)
			{
				list.RemoveAt(i);
				break;
			}
		}
		if (list.Count >= 1)
		{
			list[list.Count - 1].Delete();
		}
		MySkill.Master.MyTeam.Draw(3);
	}
}
