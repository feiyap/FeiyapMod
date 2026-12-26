using System.Collections.Generic;
using GameDataEditor;

public class Extended_MissChain_T_8 : MissChainPBase
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public override void FireOn()
	{
		SkillBuffAdd(new GDEBuffData(GDEItemKeys.Buff_B_MissChain_T_8));
		SkillBuffAdd(new GDEBuffData(GDEItemKeys.Buff_B_MissChain_T_8));
	}

	public override void FireOff()
	{
		TargetBuff.Clear();
	}
}
