using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class S_TW_Red_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		List<Skill> skills2 = new List<Skill>();
		for (int i = 0; i < 1 && list.Count > i; i++)
		{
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
		if (num >= 4)
		{
			num = 4;
		}
		BattleSystem.instance.AllyTeam.AP += num;
	}
}
