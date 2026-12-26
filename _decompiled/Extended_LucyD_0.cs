using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class Extended_LucyD_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (!MySkill.Master.BuffFind(GDEItemKeys.Buff_B_LucyStory_Witch_Afraid))
		{
			List<Skill> list = new List<Skill>();
			list.AddRange(MySkill.Master.MyTeam.Skills);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == SkillD)
				{
					list.RemoveAt(i);
					break;
				}
			}
			if (list.Count == 0)
			{
				MySkill.Master.MyTeam.Draw(3);
			}
			else
			{
				MySkill.Master.MyTeam.Draw(2);
			}
		}
		else
		{
			BattleSystem.DelayInput(LucyStoryText());
		}
	}

	public IEnumerator LucyStoryText()
	{
		yield return BattleText.InstBattleTextAlly_Co(BattleSystem.instance.LucyFaceTextPosition.transform.position, ScriptLocalization.Story_Lucy1.Witch2);
		yield return new WaitForSecondsRealtime(0.5f);
	}
}
