using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_ProgramMaster_2nd : Skill_Extended
{
	public override void DiscardSingle(bool Click)
	{
		base.DiscardSingle(Click);
		BattleSystem.DelayInput(CardDummy());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(CardDummy());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		int num = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill && skill.AP >= num)
			{
				num = skill.AP;
			}
		}
		APChange = num;
	}

	public IEnumerator CardDummy()
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].AP == MySkill.AP)
			{
				yield return BattleSystem.instance.StartCoroutine(Dummy(BattleSystem.instance.AllyTeam.Skills[i].MyButton, i, MySkill.AP));
			}
		}
		yield return null;
	}

	public IEnumerator Dummy(SkillButton Mybutton, int num, int AP)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		if (Mybutton.Myskill.Master.IsLucyNoC)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_Dummy_Lucy, Mybutton.Myskill.Master, BattleSystem.instance.AllyTeam);
			BattleSystem.instance.AllyTeam.Skills[num] = skill;
			skill._AP = MySkill.AP;
			Mybutton.InputData(skill);
		}
		else
		{
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_Dummy, Mybutton.Myskill.Master, BattleSystem.instance.AllyTeam);
			BattleSystem.instance.AllyTeam.Skills[num] = skill2;
			skill2._AP = MySkill.AP;
			Mybutton.InputData(skill2);
		}
	}
}
