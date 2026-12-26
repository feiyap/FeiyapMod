using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_PopcornGirl_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(Delete());
	}

	public IEnumerator Delete()
	{
		yield return new WaitForFixedUpdate();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (!B_CasinoGame.SpecialCard.Contains(BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID))
			{
				BattleSystem.instance.AllyTeam.Skills[i].Delete();
				num++;
				i--;
			}
		}
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.Draw(num);
	}
}
