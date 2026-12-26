using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Tutorial_Basic : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			skill.ExtendedDelete_Dataname(GDEItemKeys.SkillExtended_TutorialCantuse_Ex);
		}
		BattleSystem.instance.CantTurnEnd = false;
		BattleSystem.DelayInputAfter(TutoPlay(21));
	}

	public IEnumerator TutoPlay(int Num)
	{
		yield return new WaitForSecondsRealtime(1.5f);
		BattleSystem.instance.Battledialogue.DialoguePlay(Num);
	}
}
