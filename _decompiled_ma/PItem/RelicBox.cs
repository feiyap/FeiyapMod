using System.Collections.Generic;

namespace PItem;

public class RelicBox : PassiveItemBase, IP_BattleStart_UIOnBefore
{
	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		ShinyEffect();
		List<string> list = new List<string>();
		int num = 0;
		for (int i = 0; i < PlayData.TSavedata.Passive_Itembase.Count; i++)
		{
			if (PlayData.TSavedata.Passive_Itembase[i] != null)
			{
				list.Add(PlayData.TSavedata.Passive_Itembase[i].itemkey);
			}
			else
			{
				num++;
			}
		}
		List<ItemBase> list2 = new List<ItemBase>();
		list2.AddRange(PlayData.GetPassive_NoOverlap(num, list, Duplicatepossible: true, combateffectonly: true));
		foreach (ItemBase item in list2)
		{
			item.IsBattleTempItem = true;
		}
		PlayData.TSavedata.Passive_Itembase.AddRange(list2);
		PartyInventory.Ins.PassiveLayoutUpdate = true;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
