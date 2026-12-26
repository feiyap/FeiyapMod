using System.Collections.Generic;

public class S_Shiranui_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleExtended_Shiranui.ins?.GetBonusCard();
	}
}
