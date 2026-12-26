using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class Librariansjournal : PassiveItemBase, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Scroll, out dataKeys);
		PlayData.TSavedata.IdentifyItems.AddRange(dataKeys);
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Scroll_Scroll_Uncurse));
		IncreaseArkPassiveNum();
	}
}
