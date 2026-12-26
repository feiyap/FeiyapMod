using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class B_TutorialSandbag_P : Buff, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		Queue_TutorialBattle1 queue_TutorialBattle = BattleSystem.instance.BattleExtended[0] as Queue_TutorialBattle1;
		if (queue_TutorialBattle.Step != 6 || !(SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_PharosMage_0))
		{
			return;
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			skill.ExtendedAdd(GDEItemKeys.SkillExtended_TutorialCantuse_Ex);
		}
		BattleSystem.DelayInput(TutoPlay(13));
		BattleSystem.DelayInputAfter(queue_TutorialBattle.GetfasthealSkill());
	}

	public IEnumerator TutoPlay(int Num)
	{
		yield return new WaitForSecondsRealtime(1.5f);
		BattleSystem.instance.Battledialogue.DialoguePlay(Num);
	}
}
