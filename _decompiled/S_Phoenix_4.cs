using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 1);
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Remove(GDEItemKeys.Skill_S_Phoenix_4);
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
