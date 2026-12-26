using System.Collections.Generic;
using GameDataEditor;

public class Extended_Oblivion : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 250);
	}
}
