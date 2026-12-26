using System.Collections.Generic;
using GameDataEditor;

public class S_Control_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Control_P))
		{
			Targets[0].BuffAdd(GDEItemKeys.Buff_B_Control_2_1_T, BChar);
		}
	}
}
