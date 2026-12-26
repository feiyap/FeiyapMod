using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_Phoenix_P : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 1);
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).Eat();
		}
	}

	public override bool ButtonSelectTerms()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) == 0)
		{
			return false;
		}
		return true;
	}
}
