using System.Collections.Generic;

public class UI_IdentifyCamp : UI, ITEM_USE
{
	public ItemBase UseItem;

	public InventoryManager Inven = new InventoryManager();

	public Camp MainCamp;

	private new void Start()
	{
		List<ItemBase> list = new List<ItemBase>();
		list.AddRange(PlayData.TSavedata.Inventory);
		Inven.CreateInven(list);
	}

	private void Update()
	{
	}

	public void ItemUse(ItemObject select)
	{
		if (select.Item is Item_Equip)
		{
			(select.Item as Item_Equip)._Isidentify = true;
		}
		else
		{
			PlayData.TSavedata.IdentifyItems.Add(select.Item.itemkey);
		}
		Delete();
		MainCamp.Identify = true;
	}

	public override void Delete()
	{
		base.Delete();
		PartyInventory.InvenM.ItemUpdateFromInven();
	}

	public override void SelfDestroy()
	{
		base.SelfDestroy();
	}
}
