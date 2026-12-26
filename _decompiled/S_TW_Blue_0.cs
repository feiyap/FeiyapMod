using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class S_TW_Blue_0 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
		List<Skill> skills2 = new List<Skill>();
		int num = 0;
		for (int i = 0; i < 1 && list.Count > i; i++)
		{
			if (list[i].CharinfoSkilldata == MySkill.CharinfoSkilldata)
			{
				i++;
			}
			if (list.Count <= i)
			{
				break;
			}
			int aP = list[i].AP;
			if (num <= aP)
			{
				num = aP;
			}
			skills2.Add(list[i]);
		}
		if (skills2.Count == 0)
		{
			yield return null;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills2, Del, ScriptLocalization.System_SkillSelect.Next1SKillView));
	}

	private void Del(SkillButton Mskill)
	{
		int num = Mskill.Myskill.AP;
		if (num >= 3)
		{
			num = 3;
		}
		BattleSystem.instance.AllyTeam.AP += num;
	}
}
