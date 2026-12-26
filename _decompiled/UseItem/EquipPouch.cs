using System.Collections.Generic;
using GameDataEditor;

namespace UseItem;

public class EquipPouch : UseitemBase
{
	public override bool Use()
	{
		GetEquip();
		return true;
	}

	private void GetEquip()
	{
		UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
		{
			ItemBase.GetItem(PlayData.GetEquipRandom(4)),
			ItemBase.GetItem(PlayData.GetEquipRandom(4)),
			ItemBase.GetItem(PlayData.GetEquipRandom(3)),
			ItemBase.GetItem(PlayData.GetEquipRandom(3)),
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom(),
			ItemBase.GetItem(GDEItemKeys.Item_Consume_Celestial)
		});
	}
}
