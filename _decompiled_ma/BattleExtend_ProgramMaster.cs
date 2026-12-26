using System.Collections.Generic;
using GameDataEditor;

public class BattleExtend_ProgramMaster : PassiveBase, IP_BattleEndRewardChange
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleEndRewardChange()
	{
		BattleSystem.instance.Reward.Clear();
		int[] array = new int[6] { 0, 2, 1, 2, 3, 4 };
		int[] array2 = new int[6] { 2, 3, 2, 3, 5, 6 };
		int[] array3 = new int[6] { 2, 5, 3, 6, 6, 7 };
		List<ItemBase> list = new List<ItemBase>();
		if (SaveManager.NowData.GameOptions.Difficulty == 0)
		{
			if (array2[PlayData.TSavedata.StageNum] != 0)
			{
				list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array2[PlayData.TSavedata.StageNum]));
			}
		}
		else if (SaveManager.NowData.GameOptions.Difficulty == 1)
		{
			if (array[PlayData.TSavedata.StageNum] != 0)
			{
				list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array[PlayData.TSavedata.StageNum]));
			}
		}
		else if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array3[PlayData.TSavedata.StageNum]));
		}
		BattleSystem.instance.Reward.AddRange(list);
	}
}
