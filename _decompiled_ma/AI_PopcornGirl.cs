using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_PopcornGirl : AI
{
	private List<Skill> SkillList = new List<Skill>();

	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			return BChar.Skills[4];
		}
		if (SkillList == null || SkillList.Count == 0)
		{
			SkillList = new List<Skill>
			{
				BChar.Skills[1],
				BChar.Skills[2],
				BChar.Skills[3]
			};
		}
		Skill skill = SkillList.Random(BChar.GetRandomClass().SkillSelect);
		SkillList.Remove(skill);
		return skill;
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		return 0;
	}

	public IEnumerator Del()
	{
		yield return new WaitForSecondsRealtime(0.8f);
		yield return Del1();
	}

	private IEnumerator Del1()
	{
		yield return BattleSystem.instance.ForceAction(BChar.Skills[0], BChar, UseButton: false, Debuff: false, Quick: true);
		yield return new WaitForSeconds(1f);
		yield return new WaitForSeconds(0.2f);
	}
}
