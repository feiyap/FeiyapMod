using System.Collections.Generic;
using GameDataEditor;

public class S_AssassinsTalisman : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count > 0)
		{
			Targets[0].BuffAdd(GDEItemKeys.Buff_B_AssassinsTalisman, Targets[0]);
		}
	}
}
