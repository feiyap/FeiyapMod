using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_Lucy_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < 3; i++)
		{
			BattleSystem.instance.AllyTeam.Draw(Drawinput);
		}
	}

	public void Drawinput(Skill skill)
	{
		int aP = skill.AP;
		skill.ExtendedAdd(new Skill_Extended
		{
			APChange = ((aP > 0) ? (-aP) : 0)
		});
	}

	private IEnumerator Del(Skill skill)
	{
		yield return new WaitForFixedUpdate();
		Skill_Extended skill_Extended = new Skill_Extended();
		if (skill.AP > 0)
		{
			skill_Extended.APChange = -skill.AP;
		}
		skill.ExtendedAdd(skill_Extended);
	}
}
