using System.Collections.Generic;
using GameDataEditor;

public class S_MissChain_12 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
	}
}
