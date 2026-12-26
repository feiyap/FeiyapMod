using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_Lucy_CasinoDLC_10 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		int num = 0;
		int num2;
		for (num2 = 0; num2 < BattleSystem.instance.AllyTeam.Skills.Count; num2++)
		{
			BattleSystem.instance.AllyTeam.Skills[num2].Delete();
			num++;
			num2--;
		}
		yield return new WaitForFixedUpdate();
		yield return new WaitForSeconds(0.5f);
		if (num >= 0)
		{
			Skill skill = Skill.TempSkill("S_Lucy_CasinoDLC_10_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
			skill.AutoDelete = MySkill.AutoDelete;
			(skill.ExtendedAdd_Battle("Ex_Lucy_CasinoDLC_10") as Ex_Lucy_CasinoDLC_10).num = num + 2;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}
}
