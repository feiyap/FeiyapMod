using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_10_1 : Skill_Extended
{
	public override bool ButtonSelectTerms()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) == 0 || BattleSystem.instance.AllyTeam.AP <= 0)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 1);
		BattleSystem.instance.AllyTeam.AP--;
		if (BattleSystem.instance.GetBattleValue<BV_Phoenix_10_1>() == null)
		{
			BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Phoenix_10_1", BChar);
		}
		else
		{
			BattleSystem.instance.GetBattleValue<BV_Phoenix_10_1>().num++;
		}
	}
}
