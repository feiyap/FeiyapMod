using System.Collections.Generic;
using GameDataEditor;

public class AI_LBossFirst_Summons_0 : AI
{
	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (!BChar.BuffFind("Taunt") && BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Summons_0))
		{
			return new List<BattleChar> { (BChar.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_Summons_0) as B_LBossFirst_Summons_0).MainTarget };
		}
		return base.TargetSelect(SelectedSkill);
	}
}
