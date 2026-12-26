using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_10_0 : Skill_Extended
{
	public int Per
	{
		get
		{
			if (BattleSystem.instance != null)
			{
				return 10 + 10 * BattleSystem.instance.EnemyList.Count;
			}
			return 10;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Per.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, Per))
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
			if (BChar.Info.Passive is P_Phoenix)
			{
				(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Remove(GDEItemKeys.Skill_S_Phoenix_10_0);
			}
		}
	}
}
