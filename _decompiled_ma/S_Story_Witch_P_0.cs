using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Story_Witch_P_0 : Skill_Extended
{
	public IEnumerator LucyStoryText()
	{
		yield return BattleText.InstBattleTextAlly_Co(BattleSystem.instance.LucyFaceTextPosition.transform.position, ScriptLocalization.Story_Lucy1.Witch1);
		yield return new WaitForSecondsRealtime(0.5f);
	}

	public override void Special_TargetSelectEnable()
	{
		if (BattleSystem.instance.TurnNum >= 3)
		{
			BattleSystem.DelayInput(LucyStoryText());
		}
	}

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (BattleSystem.instance.ActWindow.On)
		{
			if (BattleSystem.instance.TurnNum >= 3)
			{
				return true;
			}
			if (ExceptTarget.Info.KeyData != GDEItemKeys.Character_Lian)
			{
				return true;
			}
		}
		return base.TargetSelectExcept(ExceptTarget);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BattleSystem.instance.TurnNum == 1)
		{
			BattleSystem.DelayInputAfter(Turn1());
		}
		if (BattleSystem.instance.TurnNum == 2)
		{
			BattleSystem.DelayInputAfter(Turn2());
		}
	}

	public IEnumerator Turn1()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[1].Activate();
		BattleSystem.instance.CantTurnEnd = false;
	}

	public IEnumerator Turn2()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[3].Activate();
		BattleSystem.instance.CantTurnEnd = false;
	}
}
