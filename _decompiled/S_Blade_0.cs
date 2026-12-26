using System.Collections.Generic;
using GameDataEditor;

public class S_Blade_0 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Blade_0, BChar);
	}
}
