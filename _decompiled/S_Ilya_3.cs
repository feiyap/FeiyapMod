using System.Collections.Generic;

public class S_Ilya_3 : SkillExtedned_IlyaP
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.AddRange(MySkill.Master.MyTeam.Skills);
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == SkillD)
			{
				list.RemoveAt(i);
				i--;
			}
			else if (list[i].Master == BChar)
			{
				list2.Add(list[i]);
			}
		}
		if (list2.Count == 1)
		{
			list2[0].Delete();
		}
	}

	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BattleSystem.instance.AllyTeam.Draw(Drawinput);
	}

	public void Drawinput(Skill skill)
	{
		skill.ExtendedAdd(new Skill_Extended
		{
			APChange = -3
		});
	}
}
