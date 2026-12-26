using System.Collections.Generic;

public class S_Shiranui_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		try
		{
			AI_Shiranui aI_Shiranui = (BChar as BattleEnemy).Ai as AI_Shiranui;
			if (aI_Shiranui.Phase2 == 2)
			{
				aI_Shiranui.Phase2 = 3;
			}
			else
			{
				BattleExtended_Shiranui.ins?.GetBonusCard();
			}
		}
		catch
		{
		}
	}
}
