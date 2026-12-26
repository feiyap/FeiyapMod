using System.Collections.Generic;

public class S_GuitarList_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy != BChar)
			{
				enemy.Heal(BChar, 20f, Cri: false);
			}
		}
		int count = BattleSystem.instance.AllyTeam.Skills.Count;
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				list.Add(skill);
			}
		}
		foreach (Skill item in list)
		{
			item.Delete();
		}
		for (int i = 0; i < count; i++)
		{
			BattleSystem.instance.AllyTeam.Draw(Drawinput);
		}
	}

	public void Drawinput(Skill skill)
	{
		skill.Disposable = true;
	}
}
