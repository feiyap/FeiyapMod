using System.Collections.Generic;
using GameDataEditor;

namespace UseItem;

public class FriendShipPouch : UseitemBase
{
	public override bool Use()
	{
		GetItem();
		return true;
	}

	private void GetItem()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Friendship, out dataKeys);
		List<ItemBase> list = new List<ItemBase>();
		foreach (string item in dataKeys)
		{
			list.Add(ItemBase.GetItem(item));
		}
		ItemBase itemBase = list.Random();
		UIManager.InstantiateActiveAddressable(UIManager.inst.GiftItemUI, AddressableLoadManager.ManageType.EachStage).GetComponent<GiftItemWindow>().Init(itemBase.itemkey);
	}
}
