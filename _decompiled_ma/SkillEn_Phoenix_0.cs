using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Phoenix_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Phoenix_Ex_0, BChar);
		SelfDestroy();
	}
}
