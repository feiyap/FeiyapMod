using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class B_Azar_12_T : Buff, IP_SkillUse_Team_Target
{
	public IEnumerator Effect(BattleChar Target)
	{
		yield return new WaitForSeconds(0.06f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_2_Plus, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		BChar.ParticleOut(skill, Target);
	}

	public void SkillUseTeam_Target(Skill skill, List<BattleChar> Targets)
	{
		if (skill.FreeUse || Targets[0].Info.Ally)
		{
			return;
		}
		foreach (BattleChar Target in Targets)
		{
			BattleSystem.DelayInput(Effect(Target));
		}
	}
}
