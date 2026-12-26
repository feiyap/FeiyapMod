using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class AI_ProgramMaster2 : AI
{
	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (SelectedSkill.MySkill.KeyID == GDEItemKeys.Skill_S_ProgramMaster2_Main)
		{
			return new List<BattleChar> { BattleSystem.instance.AllyTeam.LucyChar };
		}
		return base.TargetSelect(SelectedSkill);
	}

	public IEnumerator Del()
	{
		yield return new WaitForSecondsRealtime(2f);
		yield return BattleSystem.instance.ForceAction(BChar.Skills[0], BattleSystem.instance.AllyTeam.LucyChar, UseButton: false, Debuff: false, Quick: true);
		yield return new WaitForSeconds(1f);
	}
}
