using System.Collections.Generic;

namespace PItem;

public class ReapersTiara : PassiveItemBase, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
		List<ItemBase> list = new List<ItemBase>();
		for (int i = 0; i < 12; i++)
		{
			list.Add(PlayData.GetPassiveRandom());
		}
		component.Init(list);
	}
}
