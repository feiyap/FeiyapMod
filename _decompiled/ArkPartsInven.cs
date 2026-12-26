public class ArkPartsInven : InventoryManager
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public override bool OnDropSlot(ItemBase inputitem)
	{
		return base.OnDropSlot(inputitem);
	}

	public override bool AddNewItem(int ItemNum, ItemBase Item)
	{
		base.AddNewItem(ItemNum, Item);
		PartyInventory.Ins.PassiveLayoutUpdate = true;
		if (Item is Item_Passive && (Item as Item_Passive).ItemScript is PassiveItem_EnableItem passiveItem_EnableItem)
		{
			passiveItem_EnableItem.EnableItem();
		}
		return true;
	}
}
