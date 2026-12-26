using System.Collections.Generic;
using GameDataEditor;

public class S_MissChain_1 : MissChainPBase
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Fire)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_MissChian_1_0_T, BChar);
		}
	}
}
