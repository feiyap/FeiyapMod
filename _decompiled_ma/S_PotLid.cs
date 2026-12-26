using System.Collections.Generic;
using GameDataEditor;

public class S_PotLid : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_PotLid, Targets[0]);
	}
}
